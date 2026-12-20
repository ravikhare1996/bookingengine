using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.PriceHint;

namespace WebApi.Services
{
    public class HotelAvailabilityService
    {
        private readonly TboHotelSearchClient _tboClient;
        private readonly ILogger<HotelAvailabilityService> _logger;
        private readonly IMemoryCache _cache;
                        
        public HotelAvailabilityService(TboHotelSearchClient tboClient, ILogger<HotelAvailabilityService> logger, IMemoryCache cache)
        {
            _tboClient = tboClient;
            _logger = logger;
            _cache = cache;
        }

        public async Task<HotelAvailabilityDto> GetAvailabilityAsync(
            long hotelCode,
            HotelDetailsRequest request)
        {
            try
            {
                var tboRequest = new TboSearchRequest
                {
                    CheckIn = request.CheckIn.ToString("yyyy-MM-dd"),
                    CheckOut = request.CheckOut.ToString("yyyy-MM-dd"),
                    HotelCodes = hotelCode.ToString(),
                    GuestNationality = request.GuestNationality.ToUpperInvariant(),
                    PaxRooms = request.Rooms,
                    IsDetailedResponse = true,
                    ResponseTime = TboSearchRequest.ResponseTimeFor(1),
                    Filters = new TboSearchFilters { NoOfRooms = 0, MealType = "All" }
                };

                _logger.LogInformation(
                    "Fetching availability for HotelCode={HotelCode}, CheckIn={CheckIn}, CheckOut={CheckOut}",
                    hotelCode, tboRequest.CheckIn, tboRequest.CheckOut);

                var startedUtc = DateTime.UtcNow;
                var response = await _tboClient.SearchAsync(tboRequest);

                // Validate response
                if (response?.HotelResult == null || response.HotelResult.Count == 0)
                {
                    _logger.LogWarning("No hotel results returned from TBO for HotelCode={HotelCode}", hotelCode);
                    return new HotelAvailabilityDto
                    {
                        IsAvailable = false,
                        AvailabilityCheckFailed = true
                    };
                }

                var hotel = response.HotelResult.FirstOrDefault(h => h.HotelCode == hotelCode);

                if (hotel == null)
                {
                    _logger.LogWarning("Hotel {HotelCode} not found in TBO response", hotelCode);
                    return new HotelAvailabilityDto
                    {
                        IsAvailable = false,
                        AvailabilityCheckFailed = true
                    };
                }

                if (hotel.Rooms == null || hotel.Rooms.Count == 0)
                {
                    _logger.LogWarning("No rooms available for Hotel {HotelCode}", hotelCode);
                    return new HotelAvailabilityDto
                    {
                        IsAvailable = false,
                        AvailabilityCheckFailed = false
                    };
                }

                // Details performs a fresh supplier Search and receives new booking codes.
                // Keep their original occupancy/nationality for the same Book checks as results offers.
                var search = new HotelSearchRequest
                {
                    CheckIn = request.CheckIn, CheckOut = request.CheckOut,
                    NoOfRooms = request.NoOfRooms, GuestNationality = request.GuestNationality,
                    Rooms = request.Rooms.Select(r => new PaxRoomRequest
                    { Adults = r.Adults, Children = r.Children, ChildrenAges = r.ChildrenAges }).ToList()
                };
                foreach (var room in hotel.Rooms.Where(r => !string.IsNullOrWhiteSpace(r.BookingCode)))
                {
                    HotelOfferContext.Remember(_cache, room.BookingCode, search, startedUtc);
                    var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(room.BookingCode)));
                    _cache.Set("hotel-offer-stay:" + key, new[] { request.CheckIn.Date, request.CheckOut.Date }, startedUtc.AddMinutes(40));
                }
                _logger.LogInformation("Found {RoomCount} room(s) for Hotel {HotelCode}", hotel.Rooms.Count, hotelCode);

                return new HotelAvailabilityDto
                {
                    IsAvailable = true,
                    Currency = hotel.Currency,
                    Rooms = hotel.Rooms.Select(r => new AvailableRoomDto
                    {
                        RoomName = string.Join(" | ", r.Name ?? new()),
                        RoomNames = r.Name ?? new(),
                        BookingCode = r.BookingCode,
                        RatePlanCode = r.BookingCode,
                        Price = HotelSearchService.SellingPrice(r),
                        TotalTax = r.TotalTax,
                        CancelPolicies = r.CancelPolicies,
                        Supplements = r.Supplements,
                        Currency = hotel.Currency,
                        IsRefundable = r.IsRefundable,
                        MealPlan = r.MealType,
                        TaxIncluded = r.TaxIncluded,
                        CancellationType = HotelSearchFiltering.Cancellation(r),
                        FreeCancellationUntil = r.FreeCancellationUntil,
                        RoomPromotion = r.RoomPromotion,
                        Inclusion = r.Inclusion,
                        Allocations = request.Rooms.Select((p, index) =>
                            new RoomAllocation(
                                index,
                                r.Name?.ElementAtOrDefault(index),
                                p.Adults,
                                p.Children,
                                p.ChildrenAges ?? new())).ToList()
                    }).ToList()
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error (502?) while fetching availability for HotelCode={HotelCode}", hotelCode);
                return new HotelAvailabilityDto
                {
                    IsAvailable = false,
                    AvailabilityCheckFailed = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching availability for HotelCode={HotelCode}", hotelCode);
                return new HotelAvailabilityDto
                {
                    IsAvailable = false,
                    AvailabilityCheckFailed = true
                };
            }
        }
    }
}
