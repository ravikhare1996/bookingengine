using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Flightobject
{ 
    public class SearchRequest
    {
        public string EndUserIp { get; set; } = string.Empty;
        public string TokenId { get; set; } = string.Empty;
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public int InfantCount { get; set; }
        public bool DirectFlight { get; set; } = false;
        public bool OneStopFlight { get; set; } = false;
        public JourneyType JourneyType { get; set; }
        [JsonConverter(typeof(CsvStringOrArrayConverter))]
        public string? PreferredAirlines { get; set; }
        public List<FSegment> Segments { get; set; } = new();
        [JsonConverter(typeof(CsvStringOrArrayConverter))]
        public string? Sources { get; set; }
        public bool IsSpecialReturn { get; set; }
        public int PageSize { get; set; } = 1000;
        public int PageNumber { get; set; } = 1;
    }

    public enum CabinType
    {
        All = 1,
        Economy = 2,
        PremiumEconomy = 3,
        Business = 4,
        PremiumBusiness = 5,
        First = 6
    }

    public enum JourneyType
    {
        OneWay = 1,
        Return = 2,
        MultiCity = 3,
        AdvanceSearch = 4,
        SpecialReturn = 5
    }

    public enum FareType
    {
        Regular = 1,
        Student = 2,
        SeniorCitizen = 3,
        ITFare = 4
    }

    public class FSegment
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;

        [DefaultValue(1)]
        public int FlightCabinClass { get; set; } = 1;

        [JsonConverter(typeof(ExactTboDateTimeConverter))]
        public DateTime? PreferredDepartureTime { get; set; }

        [JsonConverter(typeof(ExactTboDateTimeConverter))]
        public DateTime? PreferredArrivalTime { get; set; }
    }

    /// <summary>
    /// TBO search accepts only yyyy-MM-ddTHH:mm:ss. Keeping the converter on
    /// the inbound model prevents DateTime's permissive parser from accepting
    /// a value which TBO will later reject.
    /// </summary>
    public sealed class ExactTboDateTimeConverter : JsonConverter<DateTime?>
    {
        private const string Format = "yyyy-MM-ddTHH:mm:ss";

        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType != JsonTokenType.String ||
                !DateTime.TryParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var value))
            {
                throw new JsonException($"Date must use {Format} format.");
            }

            return value;
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteStringValue(value.Value.ToString(Format, CultureInfo.InvariantCulture));
            else
                writer.WriteNullValue();
        }
    }

    /// <summary>
    /// TBO documents these filters as String[]. Existing clients commonly
    /// send a comma-separated string, so accept both forms at the API edge
    /// and normalize them to one internal representation.
    /// </summary>
    public sealed class CsvStringOrArrayConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.String)
                return reader.GetString();

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                using var document = JsonDocument.ParseValue(ref reader);
                var values = document.RootElement
                    .EnumerateArray()
                    .Where(item => item.ValueKind == JsonValueKind.String)
                    .Select(item => item.GetString())
                    .Where(value => !string.IsNullOrWhiteSpace(value));

                return string.Join(",", values);
            }

            throw new JsonException("Expected a string or an array of strings.");
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteNullValue();
            else
                writer.WriteStringValue(value);
        }
    }

}
