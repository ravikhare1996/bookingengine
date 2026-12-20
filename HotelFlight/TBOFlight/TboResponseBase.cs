using Newtonsoft.Json;

namespace TBOFlight;

/// <summary>
/// Transport diagnostics are kept with the typed TBO response so an API
/// caller can receive the original supplier payload when deserialization or
/// transport fails.
/// </summary>
public abstract class TboResponseBase
{
    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? RawResponseJson { get; set; }

    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public int? HttpStatusCode { get; set; }

    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? TransportError { get; set; }

    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public bool TimedOut { get; set; }
}
