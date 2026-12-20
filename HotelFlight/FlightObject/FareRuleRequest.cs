using System;
using System.Collections.Generic;

namespace FlightObject
{
    // ==========================================
    // 1. REQUEST MODEL
    // ==========================================
    public class FareRuleRequest
    {
        public string? EndUserIp { get; set; }
        public string? TokenId { get; set; }
        public string? TraceId { get; set; }
        public string? ResultIndex { get; set; }
    }

    // ==========================================
    // 2. RESPONSE ROOT (Wrapper for JSON)
    // ==========================================
    public class FareRuleRoot
    {
        // JSON me "Response" key hoti hai, isliye ye wrapper zaroori hai
        public FareRuleResponse? Response { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string? RawResponseJson { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public int? HttpStatusCode { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string? TransportError { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool TimedOut { get; set; }
    }

    // ==========================================
    // 3. MAIN RESPONSE DATA
    // ==========================================
    public class FareRuleResponse
    {
        public Error? Error { get; set; }
        public int ResponseStatus { get; set; } // 1 = Success
        public string? TraceId { get; set; }
        public List<FareRule>? FareRules { get; set; }
    }

    // ==========================================
    // 4. FARE RULE ITEM
    // ==========================================
    public class FareRule
    {
        public string? Airline { get; set; }
        public string? Origin { get; set; }
        public string? Destination { get; set; }
        public string? FareBasisCode { get; set; }
        public string? FareRestriction { get; set; }

        // ⚠️ FIXED: Ye string hona chahiye (HTML Data ke liye)
        public string? FareRuleDetail { get; set; }

        public DateTime DepartureTime { get; set; }
        public DateTime ReturnDate { get; set; }
    }

    // ==========================================
    // 5. ERROR OBJECT
    // ==========================================
    public class Error
    {
        public int ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
