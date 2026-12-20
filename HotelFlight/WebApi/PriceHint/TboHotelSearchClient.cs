using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;

namespace WebApi.PriceHint;

public interface ITboHotelSearchClient
{
    Task<TboSearchResponse> SearchAsync(TboSearchRequest request, CancellationToken cancellationToken = default);
}

public class TboHotelSearchException : Exception
{
    public TboHotelSearchException(string message) : base(message) { }
}

public class TboHotelSearchClient : ITboHotelSearchClient
{
    private readonly HttpClient _client;
    private readonly ApiConfig _config;
    public TboHotelSearchClient(HttpClient client, IOptions<ApiConfig> config, IConfiguration configuration)
    { _client = client; _config = config.Value; }

    public async Task<TboSearchResponse> SearchAsync(TboSearchRequest payload, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_config.AgencyCredentials.UserName) || string.IsNullOrWhiteSpace(_config.AgencyCredentials.Password))
            throw new TboHotelSearchException("Hotel search credentials are not configured.");
        if (!Uri.TryCreate(_config.HotelSearchUrl, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new TboHotelSearchException("Configure an HTTPS hotel search URL.");
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_config.AgencyCredentials.UserName}:{_config.AgencyCredentials.Password}")));
        var requestJson = JsonConvert.SerializeObject(payload);
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        // TBO CERTIFICATION - SEARCH REQUEST: Breakpoint below; hover requestJson -> JSON Visualizer -> Copy.
        using var response = await _client.SendAsync(request, cancellationToken);
        // TBO CERTIFICATION - HTTP ERROR: Breakpoint BELOW, before an HTTP failure throws.
        // Watch response.Content.ReadAsStringAsync().GetAwaiter().GetResult() for the raw error body.
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        // TBO CERTIFICATION - SEARCH RESPONSE: Breakpoint below; hover requestJson / responseJson -> JSON Visualizer -> Copy.
        var result = JsonConvert.DeserializeObject<TboSearchResponse>(responseJson,
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        if (result?.Status == null) throw new TboHotelSearchException("Supplier returned no search status.");
        if (result.Status.Code != 200 && result.Status.Code != 201)
            throw new TboHotelSearchException($"Supplier search status {result.Status.Code}: {result.Status.Description}");
        result.HotelResult ??= new();
        return result;
    }
}
