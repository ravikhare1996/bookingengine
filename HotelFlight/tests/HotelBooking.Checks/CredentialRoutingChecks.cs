using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class CredentialRoutingChecks
{
    public static async Task RunAsync()
    {
        foreach (var mode in new[] { "Test", "Live" })
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tbo:Credentials:UserName"] = "legacy-agency",
                ["Tbo:Credentials:Password"] = "legacy-password",
                ["Tbo:Hotel:CredentialMode"] = mode,
                ["Tbo:Hotel:AgencyCredentials:UserName"] = "agency-user",
                ["Tbo:Hotel:AgencyCredentials:Password"] = "agency-password",
                ["Tbo:Hotel:StaticCredentials:UserName"] = "static-user",
                ["Tbo:Hotel:StaticCredentials:Password"] = "static-password"
            }).Build();
            var config = new ApiConfig();
            configuration.GetSection("Tbo:Credentials").Bind(config);
            configuration.GetSection("Tbo:Hotel").Bind(config);
            config.ApplyCredentialMode();
            config.CountryListUrl = "https://supplier.invalid/countries";
            config.HotelSearchUrl = "https://supplier.invalid/search";
            config.AuthenticateUrl = "https://supplier.invalid/auth";
            using var http = new HttpClient(new CredentialHandler());
            var api = new ApiClient(http);
            var options = Options.Create(config);
            var tokens = new TokenManager(api, options);
            var hotels = new HotelsClient(api, tokens, options);
            await hotels.GetCountriesAsync();
            await hotels.SearchHotelsAsync(new GetHotelResultRequest());
            await tokens.AuthenticateAsync();
        }
        Console.WriteLine("Configuration binding and static/Search/Authenticate credential routing passed in Test and Live modes.");
    }

    sealed class CredentialHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path == "/auth")
            {
                var body = Newtonsoft.Json.Linq.JObject.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
                if ((string?)body["UserName"] != "agency-user" || (string?)body["Password"] != "agency-password")
                    throw new Exception("Authenticate used incorrect credentials");
                return new(HttpStatusCode.OK) { Content = new StringContent("""{"TokenId":"token","Member":{"AgencyId":1,"MemberId":1}}""") };
            }
            var credentials = path == "/countries" ? "static-user:static-password" : "agency-user:agency-password";
            if (request.Headers.Authorization?.ToString() != "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials)))
                throw new Exception("Wrong credentials for " + path);
            return new(HttpStatusCode.OK) { Content = new StringContent("""{"Status":{"Code":200},"CountryList":[],"HotelResult":[]}""") };
        }
    }
}
