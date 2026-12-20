using WebApi.Models.HotelDetail;
using WebApi.Repositories;

namespace WebApi.Services
{
    public class HotelDetailsFacadeService
    {
        private readonly HotelStaticRepository _staticRepo;
        private readonly HotelAvailabilityService _availabilityService;
        private readonly ILogger<HotelDetailsFacadeService> _logger;

        public HotelDetailsFacadeService(
            HotelStaticRepository staticRepo,
            HotelAvailabilityService availabilityService,
            ILogger<HotelDetailsFacadeService> logger)
        {
            _staticRepo = staticRepo;
            _availabilityService = availabilityService;
            _logger = logger;
        }

        public async Task<HotelDetailsResponse> GetHotelDetailsAsync(
            long hotelCode,
            HotelDetailsRequest request)
        {
            // 1️⃣ Static data (FAST)
            var hotel = await _staticRepo.GetHotelAsync(hotelCode);

            if (hotel == null)
                throw new KeyNotFoundException("Hotel not found");
            if (!WebApi.Models.HotelSearch.HotelSearchValidation.IsNationalityAllowed(request.GuestNationality, hotel.CountryCode))
                throw new ArgumentException("Only Indian guest nationality is supported for international destinations; destination country must be known.");

            // 2️⃣ Availability (SLOW, external)
            HotelAvailabilityDto availability;

            try
            {
                availability = await _availabilityService.GetAvailabilityAsync(
                    hotelCode,
                    request);
            }
            catch (Exception ex)
            {
                // IMPORTANT: static page must still load
                _logger.LogError(
                    ex,
                    "Availability failed for HotelCode {HotelCode}",
                    hotelCode);

                availability = new HotelAvailabilityDto
                {
                    AvailabilityCheckFailed = true,
                    IsAvailable = false
                };
            }

            return new HotelDetailsResponse
            {
                Hotel = hotel,
                Availability = availability
            };
        }
    }

}
