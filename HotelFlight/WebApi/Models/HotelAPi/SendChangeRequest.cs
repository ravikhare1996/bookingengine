using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    // ===============================================
    //           SendChangeRequest MODELS
    // ===============================================

    public class SendChangeRequest
    {
        [JsonProperty("BookingMode")]
        public int BookingMode { get; set; }

        [JsonProperty("RequestType")]
        public int RequestType { get; set; }

        [JsonProperty("Remarks")]
        public string Remarks { get; set; }

        [JsonProperty("BookingId")]
        public int BookingId { get; set; } // Assuming XXXXX is an integer

        [JsonProperty("EndUserIp")]
        public string EndUserIp { get; set; }

        [JsonProperty("TokenId")]
        public string TokenId { get; set; }
    }

    public class SendChangeRequestResponse
    {
        public GetBookingDetailResponse? ReconciledBooking { get; set; }
        [JsonProperty("HotelChangeRequestResult")]
        public HotelChangeRequestResult HotelChangeRequestResult { get; set; }
    }

    public class HotelChangeRequestResult
    {
        [JsonProperty("ChangeRequestStatus")]
        public int ChangeRequestStatus { get; set; }

        [JsonProperty("ResponseStatus")]
        public int ResponseStatus { get; set; }

        // ✅ RE-USED: Yeh class 'HotelBookResponse' mein bhi thi
        [JsonProperty("Error")]
        public ErrorDetails Error { get; set; }

        [JsonProperty("TraceId")]
        public string TraceId { get; set; }

        [JsonProperty("ChangeRequestId")]
        public int ChangeRequestId { get; set; }
    }
}
