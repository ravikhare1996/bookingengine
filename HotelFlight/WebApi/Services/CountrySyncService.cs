namespace WebApi.Services
{
    using System.Data;
    using Microsoft.Data.SqlClient;
    using System.Net.Http.Json;
    using WebApi.Utilities;
    using WebApi.Models.HotelAPi;
    using Newtonsoft.Json;
    using System.Text;
    using Microsoft.Extensions.Options;

    public class CountrySyncService
    {
        //private readonly HttpClient _httpClient;
        private readonly string _connectionString;
        private readonly ApiClient _client;
        private readonly ApiConfig _config;
        private readonly TokenManager _tokenManager;
        //public string? TokenId { get; private set; }
        //public string? TokenAgencyId { get; private set; }
        //public string? TokenMemberId { get; private set; }
        public CountrySyncService(
        ApiClient client,
        IOptions<ApiConfig> config,
        IConfiguration configuration)
        {
            _client = client;
            _config = config.Value;
            _connectionString = configuration.GetConnectionString("ConnStr")!;
        }


        public async Task SyncCountriesAsync()
        {
            try
            {
                var apiResponse = await GetCountriesAsync();

                if (apiResponse?.CountryList == null || apiResponse.CountryList.Count == 0)
                    return;

                var dataTable = CreateCountryDataTable(apiResponse.CountryList);

                await TruncateStagingAsync();
                await SqlBulkHelper.BulkInsertAsync(
                    _connectionString,
                    "HMS.Staging_Countries",
                    dataTable);

                await MergeCountriesAsync();
            }
            catch (Exception ex)
            {
                // TODO: log error
                throw;
            }
        }

        public async Task<CountryListResponse> GetCountriesAsync()
        {
            var credentials = $"{_config.StaticCredentials.UserName}:{_config.StaticCredentials.Password}";
            var authHeader = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));

            var request = new HttpRequestMessage(HttpMethod.Get, _config.CountryListUrl);
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authHeader);

            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<CountryListResponse>(json)!;
        }

        private static DataTable CreateCountryDataTable(IEnumerable<CountryItem> countries)
        {
            var table = new DataTable();
            table.Columns.Add("CountryCode", typeof(string));
            table.Columns.Add("CountryName", typeof(string));

            foreach (var c in countries)
            {
                table.Rows.Add(
                    c.Code?.Trim(),
                    c.Name?.Trim());
            }

            return table;
        }

        private async Task TruncateStagingAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("TRUNCATE TABLE HMS.Staging_Countries", conn);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task MergeCountriesAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("EXEC HMS.MergeCountries", conn);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
