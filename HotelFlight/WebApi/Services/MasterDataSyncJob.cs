namespace WebApi.Services
{
    using Microsoft.Extensions.Hosting;

    public class MasterDataSyncService
    {
        private readonly CountrySyncService _countrySync;
        private readonly CitySyncService _citySync;
        private readonly HotelSyncService _hotelSync;
        private readonly HotelDetailSyncService _hotelDetailSync;

        public MasterDataSyncService(CountrySyncService countrySync, CitySyncService citySync, HotelSyncService hotelSync, HotelDetailSyncService hotelDetailSyncService )
        {
            _countrySync = countrySync;
            _citySync = citySync;
            _hotelSync = hotelSync;
            _hotelDetailSync = hotelDetailSyncService;
        }
        //SyncAllAsync
        public async Task SyncAllAsync()
        {
            //1.Country
            await _countrySync.SyncCountriesAsync();
            //2. City
            await _citySync.SyncAllCitiesAsync();
        }
        public async Task SyncCountriesAsync()
        {
            await _countrySync.SyncCountriesAsync();
        }
        public async Task SyncCitiesAsync()
        {
            await _citySync.SyncAllCitiesAsync();
        }
        public async Task SyncCitiesAsync(string CountryCode)
        {
            await _citySync.SyncCitiesForCountryAsync(CountryCode);
        }

        public async Task SyncHotelsAsync()
        {
            await _hotelSync.SyncAllHotelsAsync();
        }
        public async Task SyncHotelsAsync(int CityCode)
        {
            await _hotelSync.SyncHotelsForCityAsync(CityCode);
        }
        public async Task SyncHotelsDetailsAsync(long HotelCode)
        {
            await _hotelDetailSync.SyncHotelAsync(HotelCode);
        }

        public async Task SyncAllHotelsDetailsAsync()
        {
            await _hotelDetailSync.SyncAllHotelDetailAsync();
        }

        public Task<HotelDetailSyncBatchResult> SyncHotelDetailsForCityAsync(int cityId, int take, CancellationToken cancellationToken = default) =>
            _hotelDetailSync.SyncHotelDetailsForCityAsync(cityId, take, cancellationToken);
    }
}
