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
namespace WebApi.Services
{
    public class CitySyncService
    {
        private readonly ApiClient _client;
        private readonly CountrySyncService _countryService;
        private readonly string _connectionString;
        private readonly ApiConfig _config;
        private const int MaxParallelCountries = 5;

        public CitySyncService(
            ApiClient client,
            CountrySyncService countryService,
            IOptions<ApiConfig> config,
            IConfiguration configuration)
        {
            _client = client;
            _countryService = countryService;
            _config = config.Value;
            _connectionString = configuration.GetConnectionString("ConnStr")!;
        }

        // Sync all countries in parallel
        public async Task SyncAllCitiesAsync()
        {
            var countries = await _countryService.GetCountriesAsync();
            if (countries?.CountryList == null || countries.CountryList.Count == 0) return;

            var throttler = new SemaphoreSlim(MaxParallelCountries);
            var tasks = countries.CountryList.Select(async country =>
            {
                await throttler.WaitAsync();
                try
                {
                    await SyncCitiesByCountryAsync(country.Code); // CountryId is string
                }
                finally
                {
                    throttler.Release();
                }
            });
            await Task.WhenAll(tasks);
        }

        // Sync single country
        public async Task SyncCitiesForCountryAsync(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
                throw new ArgumentException("Country code cannot be empty", nameof(countryId));

            await SyncCitiesByCountryAsync(countryId);
        }

        private async Task SyncCitiesByCountryAsync(string countryId)
        {
            try
            {
                var apiResponse = await GetCitiesAsync(countryId);
                if (apiResponse?.CityList == null || apiResponse.CityList.Count == 0) return;

                var dt = CreateCityDataTable(apiResponse.CityList, countryId);

                await TruncateStagingForCountryAsync(countryId);
                await SqlBulkHelper.BulkInsertAsync(_connectionString, "HMS.Staging_Cities", dt);
                await MergeCitiesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"City sync failed for CountryId={countryId}: {ex.Message}");
                throw;
            }
        }

        public async Task<CityListResponse> GetCitiesAsync(string countryCode)
        {
            // 1️⃣ Basic Auth
            var credentials = $"{_config.StaticCredentials.UserName}:{_config.StaticCredentials.Password}";
            var authHeader = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));

            // 2️⃣ Create request
            var request = new HttpRequestMessage(HttpMethod.Post, _config.CityListUrl);

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authHeader);

            // 3️⃣ Request body
            var payload = new
            {
                CountryCode = countryCode
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            request.Content = new StringContent(
                jsonPayload,
                Encoding.UTF8,
                "application/json"
            );

            // 4️⃣ Send request
            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // 5️⃣ Deserialize response
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<CityListResponse>(json)!;
        }

        private static DataTable CreateCityDataTable(IEnumerable<CityItem> cities,string Country_Id)
        {
            var table = new DataTable();
            table.Columns.Add("City_Id", typeof(int));
            table.Columns.Add("CountryId", typeof(string));
            table.Columns.Add("CityName", typeof(string));

            foreach (var c in cities)
            {
                c.CountryCode= Country_Id;
                table.Rows.Add(c.Code, c.CountryCode, c.Name?.Trim());
            }
                

            return table;
        }

        private async Task TruncateStagingForCountryAsync(string countryId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM HMS.Staging_Cities WHERE CountryId = @CountryId", conn);
            cmd.Parameters.AddWithValue("@CountryId", countryId);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task MergeCitiesAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("EXEC HMS.MergeCities", conn);
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }

}
