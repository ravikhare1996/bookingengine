using WebApi.Models.HotelSearch;

namespace WebApi.PriceHint
{
    public class PriceHintUpdateService
    {
        private readonly HotelPriceHintRepository _repo;
        private readonly TboHotelSearchClient _tboClient;
        private readonly ICurrencyConverter _currencyConverter;
        private readonly ILogger<PriceHintUpdateService> _logger;

        public PriceHintUpdateService(
            HotelPriceHintRepository repo,
            TboHotelSearchClient tboClient,
            ICurrencyConverter currencyConverter,
            ILogger<PriceHintUpdateService> logger)
        {
            _repo = repo;
            _tboClient = tboClient;
            _currencyConverter = currencyConverter;
            _logger = logger;
        }

        public async Task<int> UpdateOnceAsync()
        {
            // 1️⃣ Load hotels needing price hint update
            var hotels = await _repo.GetHotelsNeedingUpdateAsync(50);
            if (!hotels.Any())
                return 0;

            var checkIn = DateTime.UtcNow.Date.AddDays(7);
            var checkOut = checkIn.AddDays(1);

            var request = new TboSearchRequest
            {
                CheckIn = checkIn.ToString("yyyy-MM-dd"),
                CheckOut = checkOut.ToString("yyyy-MM-dd"),
                HotelCodes = string.Join(",", hotels.Select(h => h.HotelCode)),
                GuestNationality = "IN",
                PaxRooms = new List<TboPaxRoom>
            {
                new TboPaxRoom { Adults = 2, Children = 0 }
            },
                IsDetailedResponse = false
            };

            TboSearchResponse response;

            // 2️⃣ Call TBO once per batch (safe retry boundary)
            try
            {
                response = await _tboClient.SearchAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TBO HotelSearch failed for batch");
                return 0; // do not block background service
            }

            var returnedHotels = response.HotelResult
                ?? new List<TboSearchedHotel>();

            var returnedCodes = returnedHotels
                .Select(h => h.HotelCode)
                .ToHashSet();

            // 3️⃣ Process returned hotels (isolated per hotel)
            foreach (var hotel in returnedHotels)
            {
                try
                {
                    var minRoom = hotel.Rooms?
                        .Where(r => r.TotalFare > 0)
                        .OrderBy(r => r.TotalFare)
                        .FirstOrDefault();

                    if (minRoom == null)
                    {
                        // Sold out but valid hotel
                        await _repo.MarkSoldOutAsync(hotel.HotelCode);
                        continue;
                    }

                    decimal price = minRoom.TotalFare;
                    string currency = hotel.Currency;
                    decimal normalized = _currencyConverter.ToINR(currency, price);

                    await _repo.UpsertPriceHintAsync(
                        hotel.HotelCode,
                        currency,
                        price,
                        normalized,
                        checkIn,
                        checkOut,
                        DateTime.UtcNow.AddHours(6) // TTL
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Price hint update failed for HotelCode {HotelCode}",
                        hotel.HotelCode);

                    await _repo.MarkFailedAsync(hotel.HotelCode, ex.Message);
                }
            }

            // 4️⃣ Handle hotels missing from TBO response
            foreach (var requested in hotels)
            {
                if (!returnedCodes.Contains(requested.HotelCode))
                {
                    try
                    {
                        await _repo.MarkSoldOutAsync(requested.HotelCode);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "Failed to mark sold-out HotelCode {HotelCode}",
                            requested.HotelCode);
                    }
                }
            }

            return hotels.Count;
        }
    }

    //public class PriceHintUpdateService
    //{
    //    private readonly HotelPriceHintRepository _repo;
    //    private readonly TboHotelSearchClient _tboClient;
    //    private readonly ICurrencyConverter _currencyConverter;
    //    private readonly ILogger<PriceHintUpdateService> _logger;


    //    public PriceHintUpdateService(
    //        HotelPriceHintRepository repo,
    //        TboHotelSearchClient tboClient,
    //        ICurrencyConverter currencyConverter,
    //        ILogger<PriceHintUpdateService> logger)
    //    {
    //        _repo = repo;
    //        _tboClient = tboClient;
    //        _currencyConverter = currencyConverter;
    //        _logger = logger;
    //    }

    //    public async Task<int> UpdateOnceAsync()
    //    {
    //        var hotels = await _repo.GetHotelsNeedingUpdateAsync(50);
    //        if (!hotels.Any())
    //            return 0;

    //        var checkIn = DateTime.UtcNow.Date.AddDays(7);
    //        var checkOut = checkIn.AddDays(1);

    //        var request = new TboSearchRequest
    //        {
    //            CheckIn = checkIn.ToString("yyyy-MM-dd"),
    //            CheckOut = checkOut.ToString("yyyy-MM-dd"),
    //            HotelCodes = string.Join(",", hotels.Select(h => h.HotelCode)),
    //            PaxRooms = new List<TboPaxRoom> { new TboPaxRoom { Adults = 2, Children = 0 } },
    //            NoOfRooms = 1,
    //            IsDetailedResponse = false
    //        };

    //        //var response = await _tboClient.SearchAsync(request);
    //        TboSearchResponse response;

    //        try
    //        {
    //            response = await _tboClient.SearchAsync(request);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, "TBO HotelSearch failed for batch");
    //            return 0; // do not block background service
    //        }
    //        foreach (var hotel in response.HotelSearchResult.Hotels)
    //        {
    //            var minRoom = hotel.Rooms?
    //                .Where(r => r.Price?.TotalPrice > 0)
    //                .OrderBy(r => r.Price.TotalPrice)
    //                .FirstOrDefault();

    //            if (minRoom == null)
    //                continue;

    //            decimal price = minRoom.Price.TotalPrice;
    //            string currency = minRoom.Price.Currency;
    //            decimal normalized = _currencyConverter.ToINR(currency, price);

    //            await _repo.UpsertPriceHintAsync(
    //                hotel.HotelCode,
    //                currency,
    //                price,
    //                normalized,
    //                checkIn,
    //                checkOut,
    //                DateTime.UtcNow.AddHours(6)
    //            );
    //        }

    //        return hotels.Count;
    //    }
    //}

}
