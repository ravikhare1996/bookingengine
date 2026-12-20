using Newtonsoft.Json;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
    {
        return await _httpClient.SendAsync(request);
    }
    public async Task<T> GetAsync<T>(string url)
    {
        var resp = await _httpClient.GetAsync(url);
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(json)!;
    }
    public async Task<T> PostAsync<T>(string url, object payload)
    {
        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var resp = await _httpClient.PostAsync(url, content);
        resp.EnsureSuccessStatusCode();
        var respJson = await resp.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(respJson)!;
    }
}
