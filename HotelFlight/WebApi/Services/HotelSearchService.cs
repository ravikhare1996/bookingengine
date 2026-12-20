using System.Collections.Concurrent;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.PriceHint;
using WebApi.Repositories;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace WebApi.Services;

public class HotelSearchService
{
    private readonly IHotelSearchRepository _repo;
    private readonly ITboHotelSearchClient _client;
    private readonly ILogger<HotelSearchService> _logger;
    private readonly IMemoryCache _cache;
    private sealed record Snapshot(string Identity, HotelSearchPage Page, List<HotelSearchResultDto> Hotels);
    public HotelSearchService(IHotelSearchRepository repo, ITboHotelSearchClient client, ILogger<HotelSearchService> logger, IMemoryCache? cache = null)
    { _repo = repo; _client = client; _logger = logger; _cache = cache ?? new MemoryCache(new MemoryCacheOptions()); }

    public async Task<HotelSearchPage> SearchAsync(HotelSearchRequest request, CancellationToken cancellationToken = default)
    {
        var startedUtc = DateTime.UtcNow;
        var errors = HotelSearchValidation.Errors(request).ToArray();
        if (errors.Length > 0) throw new ArgumentException(string.Join(" ", errors));
        var identity = JsonSerializer.Serialize(new { request.CityId, CheckIn = request.CheckIn.Date, CheckOut = request.CheckOut.Date,
            Nationality = request.GuestNationality.ToUpperInvariant(), request.NoOfRooms, request.Rooms, HotelCodes = request.HotelCodes.Order().ToArray() });
        var available = new List<HotelSearchResultDto>();
        if (request.SearchId.HasValue)
        {
            if (!_cache.TryGetValue("hotel-search:" + request.SearchId, out Snapshot? existing) || existing == null)
                throw new KeyNotFoundException("Search expired. Start a new search without searchId.");
            if (existing.Identity != identity) throw new ArgumentException("searchId belongs to different dates, destination, hotels or occupancy.");
            return FilterPage(existing, request);
        }
        var candidates = (await _repo.GetCandidatesAsync(request, cancellationToken))
            .Where(h => request.HotelCodes.Count == 0 || request.HotelCodes.Contains(h.HotelCode))
            .DistinctBy(h => h.HotelCode).ToDictionary(h => h.HotelCode);
        if (candidates.Values.Any(h => !HotelSearchValidation.IsNationalityAllowed(request.GuestNationality, h.CountryCode)))
            throw new ArgumentException("Only Indian guest nationality is supported for international destinations; destination country must be known.");
        var page = new HotelSearchPage
        {
            CityId = request.CityId, CheckIn = request.CheckIn.Date, CheckOut = request.CheckOut.Date,
            GuestNationality = request.GuestNationality.ToUpperInvariant(), Page = request.Page,
            PageSize = request.PageSize, SearchedHotelCount = candidates.Count, ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        };
        if (candidates.Count == 0)
        {
            page.Message = "No static hotels match the selected city and hotel codes. Check hotel master sync for this city before retrying; supplier availability was not searched.";
            return SaveAndFilter();
        }
        var results = new ConcurrentDictionary<int, List<TboSearchedHotel>>();
        var failures = 0;
        var batches = candidates.Keys.Chunk(100).ToArray();
        await Parallel.ForEachAsync(Enumerable.Range(0, batches.Length), new ParallelOptions
        { MaxDegreeOfParallelism = 4, CancellationToken = cancellationToken }, async (batchIndex, ct) =>
        {
            var codes = batches[batchIndex];
            try
            {
                var response = await _client.SearchAsync(new TboSearchRequest
                {
                    CheckIn = request.CheckIn.ToString("yyyy-MM-dd"), CheckOut = request.CheckOut.ToString("yyyy-MM-dd"),
                    HotelCodes = string.Join(",", codes), GuestNationality = page.GuestNationality,
                    IsDetailedResponse = true,
                    ResponseTime = TboSearchRequest.ResponseTimeFor(codes.Length),
                    PaxRooms = request.Rooms.Select(r => new TboPaxRoom
                    { Adults = r.Adults, Children = r.Children, ChildrenAges = r.ChildrenAges ?? new() }).ToList(),
                    Filters = new TboSearchFilters { NoOfRooms = 0, MealType = "All" }
                }, ct);
                results[batchIndex] = (response.HotelResult ?? new()).Where(h => h != null && codes.Contains(h.HotelCode)).ToList();
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                Interlocked.Increment(ref failures);
                _logger.LogWarning(ex, "Hotel search batch failed. City {CityId}, search {SearchId}, error type {Type}",
                    request.CityId, page.SearchId, ex.GetType().Name);
            }
        });
        if (failures == batches.Length)
            throw new TboHotelSearchException("All supplier search batches failed. Please retry or check hotel API credentials/access.");
        page.FailedBatchCount = failures;
        foreach (var group in results.OrderBy(p => p.Key).SelectMany(p => p.Value).GroupBy(h => h.HotelCode))
        {
            if (!candidates.TryGetValue(group.Key, out var hotel))
                continue;
            var currencies = group.Select(h => h.Currency).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToArray();
            if (currencies.Length != 1 || string.IsNullOrWhiteSpace(currencies[0]))
                throw new TboHotelSearchException("Supplier returned missing or inconsistent currencies.");
            hotel.Currency = currencies[0];
            hotel.Rooms = group.SelectMany(h => h.Rooms ?? new List<TboRoom>())
                .Where(r => r != null && r.TotalFare > 0 && !string.IsNullOrWhiteSpace(r.BookingCode))
                .DistinctBy(r => r.BookingCode).OrderBy(SellingPrice).ToList();
            if (hotel.Rooms.Count == 0) continue;
            hotel.MinPrice = SellingPrice(hotel.Rooms[0]);
            hotel.IsSoldOut = false;
            // No invented supplier expiry: rates are verified again through PreBook.
            hotel.PriceValidTill = null;
            foreach (var room in hotel.Rooms)
            {
                room.Currency = hotel.Currency;
                HotelOfferContext.Remember(_cache, room.BookingCode, request, startedUtc);
                var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(room.BookingCode)));
                _cache.Set("hotel-offer-stay:"+key,new DateTime[]{request.CheckIn.Date,request.CheckOut.Date},startedUtc.AddMinutes(40));
            }
            available.Add(hotel);
        }
        if (available.Select(h => h.Currency).Distinct().Count() > 1)
            throw new TboHotelSearchException("Cannot compare hotel prices in different currencies.");
        return SaveAndFilter();

        HotelSearchPage SaveAndFilter()
        {
            var snapshot = new Snapshot(identity, page, available);
            _cache.Set("hotel-search:" + page.SearchId, snapshot, page.ExpiresAt);
            return FilterPage(snapshot, request);
        }
    }

    private static HotelSearchPage FilterPage(Snapshot snapshot, HotelSearchRequest request)
    {
        var available = HotelSearchFiltering.Apply(snapshot.Hotels, request);
        IEnumerable<HotelSearchResultDto> sorted = request.SortBy.ToLowerInvariant() switch
        {
            "rating" => available.OrderByDescending(h => h.HotelRating).ThenBy(h => h.MinPrice).ThenBy(h => h.HotelCode),
            "pricedesc" => available.OrderByDescending(h => h.MinPrice).ThenBy(h => h.HotelCode),
            "name" => available.OrderBy(h => h.HotelName, StringComparer.OrdinalIgnoreCase).ThenBy(h => h.HotelCode),
            "recommended" => available,
            _ => available.OrderBy(h => h.MinPrice).ThenBy(h => h.HotelCode)
        };
        var original = snapshot.Page;
        var page = new HotelSearchPage
        {
            SearchId = original.SearchId, ExpiresAt = original.ExpiresAt, SearchedAtUtc = original.SearchedAtUtc,
            CityId = original.CityId, CheckIn = original.CheckIn, CheckOut = original.CheckOut, GuestNationality = original.GuestNationality,
            Page = request.Page, PageSize = request.PageSize, TotalCount = snapshot.Hotels.Count, FilteredCount = available.Count,
            FailedBatchCount = original.FailedBatchCount, SearchedHotelCount = original.SearchedHotelCount,
            Hotels = sorted.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList(),
            Facets = HotelSearchFiltering.Facets(snapshot.Hotels, request),
            RankingBasis = request.SortBy.Equals("Recommended", StringComparison.OrdinalIgnoreCase) ? "SupplierOrderWithinBatches" : request.SortBy,
            Message = original.Message ?? (original.IsPartial ? "Some supplier batches failed; results and counts are incomplete." : available.Count == 0 ? "No available hotels match the selected stay and filters." : null)
        };
        return page;
    }

    public static decimal SellingPrice(TboRoom room) => Math.Max(room.TotalFare, room.RecommendedSellingRate ?? 0);
    public Task<List<LocationSearchResultDto>> SearchAsync(LocationSearchRequest request) => _repo.SearchAsync(request);
}

