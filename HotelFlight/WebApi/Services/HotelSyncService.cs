using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Data;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Utilities;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Diagnostics.Metrics;
using HotelAPI.Models;
using System.Data.Common;
using WebApi.Models.HotelDetail;
namespace WebApi.Services
{
    public sealed class HotelStaticApiException(string failureCode)
        : Exception("Static hotel API did not return a successful status.")
    {
        public string FailureCode { get; } = failureCode;
    }

    public class HotelSyncService
    {
        private readonly ApiClient _client;
        private readonly CountrySyncService _countryService;
        private readonly CitySyncService _cityService;
        private readonly string _connectionString;
        private readonly ApiConfig _config;
        private readonly ILogger<HotelSyncService> _logger;
        private const int MaxParallelCountries = 5;

        public HotelSyncService(
            ApiClient client,
            CountrySyncService countryService,
            CitySyncService cityService,
            IOptions<ApiConfig> config,
            IConfiguration configuration,
            ILogger<HotelSyncService> logger)
        {
            _client = client;
            _countryService = countryService;
            _cityService = cityService;
            _config = config.Value;
            _connectionString = configuration.GetConnectionString("ConnStr")!;
            _logger = logger;
        }

        // Sync all countries in parallel
        public async Task SyncAllHotelsAsync()
        {
            var countries = await _countryService.GetCountriesAsync();
            if (countries?.CountryList == null || countries.CountryList.Count == 0)
                return;

            using var countryThrottler = new SemaphoreSlim(MaxParallelCountries);

            var countryTasks = countries.CountryList.Select(async country =>
            {
                await countryThrottler.WaitAsync();
                try
                {
                    var cities = await _cityService.GetCitiesAsync(country.Code);
                    if (cities?.CityList == null || cities.CityList.Count == 0)
                        return;

                    using var cityThrottler = new SemaphoreSlim(MaxParallelCountries);

                    var cityTasks = cities.CityList.Select(async city =>
                    {
                        await cityThrottler.WaitAsync();
                        try
                        {
                            Console.WriteLine(
                                $"Starting hotel sync | Country={country.Code}, City={city.Code}");

                            await SyncHotelsByCityAsync(city.Code);

                            Console.WriteLine(
                                $"Completed hotel sync | Country={country.Code}, City={city.Code}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(
                                $"ERROR syncing hotels | Country={country.Code}, City={city.Code} | {ex}");
                        }
                        finally
                        {
                            cityThrottler.Release();
                        }
                    });

                    await Task.WhenAll(cityTasks);
                }
                finally
                {
                    countryThrottler.Release();
                }
            });

            await Task.WhenAll(countryTasks);
        }

        // Sync single country
        public async Task SyncHotelsForCityAsync(int CityId)
        {
            if (CityId<=0)
                throw new ArgumentException("City ID should be greater than zero!", nameof(CityId));

            await SyncHotelsByCityAsync(CityId);
        }

        private async Task SyncHotelsByCityAsync(int CityId)
        {
            try
            {
                var apiResponse = await GetHotelCodesAsync(CityId);
                var supplierHotels = apiResponse?.Hotels ?? new List<HotelItem>();
                if (supplierHotels.Count == 0)
                    throw new HotelStaticApiException("SUPPLIER_EMPTY_HOTEL_LIST");

                var validHotels = supplierHotels
                    .Where(IsValidHotelRecord)
                    .DistinctBy(h => h.HotelCode)
                    .ToList();
                var invalidCount = supplierHotels.Count(h => !IsValidHotelRecord(h));
                if (invalidCount > 0)
                    _logger.LogWarning(
                        "Skipped {InvalidHotelCount} invalid static hotel records for city {CityId}.",
                        invalidCount, CityId);
                if (validHotels.Count == 0)
                    throw new HotelStaticApiException("SUPPLIER_NO_VALID_HOTELS");

                var dt = CreateHotelDataTable(validHotels, CityId);

                await SaveCityHotelsAsync(dt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hotel master sync failed while processing city {CityId}.", CityId);
                throw;
            }
        }

        private static bool IsValidHotelRecord(HotelItem? hotel) =>
            hotel is not null &&
            hotel.HotelCode > 0 &&
            !string.IsNullOrWhiteSpace(hotel.HotelName) &&
            !string.IsNullOrWhiteSpace(hotel.CountryName) &&
            !string.IsNullOrWhiteSpace(hotel.CountryCode);
        public async Task<TboHotelCodesResponse> GetHotelCodesAsync(int cityCode)
        {
            var credentials = $"{_config.StaticCredentials.UserName}:{_config.StaticCredentials.Password}";
            var byteArray = Encoding.UTF8.GetBytes(credentials);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                _config.TboHotelCodeListUrl);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            // ? CityCode must be in BODY
            var body = new
            {
                CityCode = cityCode.ToString(System.Globalization.CultureInfo.InvariantCulture)
            };

            request.Content = new StringContent(
                JsonConvert.SerializeObject(body),
                Encoding.UTF8,
                "application/json");

            var response = await _client.SendAsync(request);
            var respString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"TBO HotelCodeList failed with HTTP {(int)response.StatusCode}.",
                    null,
                    response.StatusCode);
            }

            var hotelCodes =
                JsonConvert.DeserializeObject<TboHotelCodesResponse>(respString);

            if (hotelCodes?.Status?.Code != 200)
                throw new HotelStaticApiException(hotelCodes?.Status == null
                    ? "SUPPLIER_INVALID_STATUS"
                    : $"SUPPLIER_STATUS_{hotelCodes.Status.Code}");
            return hotelCodes ?? new TboHotelCodesResponse
            {
                Hotels = new List<HotelItem>()
            };
        }

        private static DataTable CreateHotelDataTable(IEnumerable<HotelItem> hotels,int CityId)
        {
            var table = new DataTable();
            table.Columns.Add("City_ID", typeof(int));
            table.Columns.Add("HotelCode", typeof(string));
            table.Columns.Add("HotelName", typeof(string));
            table.Columns.Add("HotelRating", typeof(int));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("Latitude", typeof(string));
            table.Columns.Add("Longitude", typeof(string));
            table.Columns.Add("CountryName", typeof(string));
            table.Columns.Add("CountryCode", typeof(string));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("FaxNumber", typeof(string));
            table.Columns.Add("HotelFacilities", typeof(string));
            

            foreach (var c in hotels.DistinctBy(h => h.HotelCode))
            {
                c.City_ID= CityId;
                table.Rows.Add(c.City_ID,c.HotelCode, c.HotelName, c.HotelRating,c.Address,c.Latitude,c.Longitude,c.CountryName,c.CountryCode,c.Description,c.FaxNumber,c.HotelFacilities);
            }
                

            return table;
        }

        // Connection-local staging prevents one city sync from merging another city's stale rows.
        private async Task SaveCityHotelsAsync(DataTable hotels)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();
            using var create = new SqlCommand(@"
SELECT TOP (0) City_ID, HotelCode, HotelName, HotelRating, Address, Latitude, Longitude,
 CountryName, CountryCode, Description, FaxNumber, HotelFacilities
INTO #CityHotels FROM HMS.Hotels;", conn, tx);
            await create.ExecuteNonQueryAsync();
            using (var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, tx))
            {
                bulk.DestinationTableName = "#CityHotels";
                foreach (DataColumn column in hotels.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                await bulk.WriteToServerAsync(hotels);
            }
            using var merge = new SqlCommand(@"
MERGE HMS.Hotels WITH (HOLDLOCK) AS t
USING #CityHotels AS s ON t.HotelCode = s.HotelCode
WHEN MATCHED THEN UPDATE SET
 City_ID=s.City_ID, HotelName=s.HotelName, HotelRating=s.HotelRating, Address=s.Address,
 Latitude=s.Latitude, Longitude=s.Longitude, CountryName=s.CountryName, CountryCode=s.CountryCode,
 UpdatedOn=SYSUTCDATETIME()
WHEN NOT MATCHED THEN INSERT
 (City_ID,HotelCode,HotelName,HotelRating,Address,Latitude,Longitude,CountryName,CountryCode,
 Description,FaxNumber,HotelFacilities,CreatedOn,UpdatedOn,Detail_Updated)
 VALUES(s.City_ID,s.HotelCode,s.HotelName,s.HotelRating,s.Address,s.Latitude,s.Longitude,
 s.CountryName,s.CountryCode,s.Description,s.FaxNumber,s.HotelFacilities,SYSUTCDATETIME(),SYSUTCDATETIME(),0);", conn, tx);
            await merge.ExecuteNonQueryAsync();
            tx.Commit();
        }
        private async Task TruncateStagingForCityAsync(int city_Id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM HMS.Staging_Hotels WHERE City_Id = @city_Id", conn);
            cmd.Parameters.AddWithValue("@City_Id", city_Id);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task MergeHotelsAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("EXEC HMS.MergeHotels", conn);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<List<HotelItem>> GetAllHotels()
        {
            var hotels = new List<HotelItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT * FROM HMS.Hotels;", conn);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                hotels.Add(new HotelItem
                {
                    HotelCode = reader.GetInt64(reader.GetOrdinal("HotelCode")),
                    HotelName = reader.GetString(reader.GetOrdinal("HotelName")),
                    City_ID = reader.GetInt32(reader.GetOrdinal("CityCode")),
                    CountryCode = reader.GetString(reader.GetOrdinal("CountryCode")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    HotelRating =(HotelRating) reader.GetInt16(reader.GetOrdinal("Rating")),
                    Latitude= reader.GetString(reader.GetOrdinal("Latitude")),
                    Longitude = reader.GetString(reader.GetOrdinal("Longitude")),
                    CountryName= reader.GetString(reader.GetOrdinal("CountryName")),
                    FaxNumber= reader.GetString(reader.GetOrdinal("FaxNumber")),
                    Description= reader.GetString(reader.GetOrdinal("Description")),
                    // add remaining columns as needed
                });
            }

            return hotels;
        }

        private async Task<List<HotelItem>> GetPendingHotels()
        {
            var hotels = new List<HotelItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT * FROM HMS.Hotels where Detail_Updated=0;", conn);

            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                hotels.Add(new HotelItem
                {
                    HotelCode = reader.GetInt64(reader.GetOrdinal("HotelCode")),
                    HotelName = reader.GetString(reader.GetOrdinal("HotelName")),
                    City_ID = reader.GetInt32(reader.GetOrdinal("CityCode")),
                    CountryCode = reader.GetString(reader.GetOrdinal("CountryCode")),
                    Address = reader.GetString(reader.GetOrdinal("Address")),
                    HotelRating = (HotelRating)reader.GetInt16(reader.GetOrdinal("Rating")),
                    Latitude = reader.GetString(reader.GetOrdinal("Latitude")),
                    Longitude = reader.GetString(reader.GetOrdinal("Longitude")),
                    CountryName = reader.GetString(reader.GetOrdinal("CountryName")),
                    FaxNumber = reader.GetString(reader.GetOrdinal("FaxNumber")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    // add remaining columns as needed
                });
            }

            return hotels;
        }

    }

}
