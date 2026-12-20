using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    // ===============================================
    //           GetChangeRequestStatus MODELS
    // ===============================================

    public class GetChangeRequestStatusRequest
    {
        [JsonProperty("BookingMode")]
        public int BookingMode { get; set; }

        [JsonProperty("ChangeRequestId")]
        public int ChangeRequestId { get; set; }

        [JsonProperty("EndUserIp")]
        public string EndUserIp { get; set; }

        [JsonProperty("TokenId")]
        public string TokenId { get; set; }
    }

    public class GetChangeRequestStatusResponse
    {
        [JsonProperty("HotelChangeRequestStatusResult")]
        public HotelChangeRequestStatusResult HotelChangeRequestStatusResult { get; set; }
    }

    public class HotelChangeRequestStatusResult
    {
        [JsonProperty("ResponseStatus")]
        public int ResponseStatus { get; set; }

        // ✅ RE-USED: Yeh class 'HotelBookResponse' mein bhi thi
        [JsonProperty("Error")]
        public ErrorDetails Error { get; set; }

        [JsonProperty("TraceId")]
        public string TraceId { get; set; }

        [JsonProperty("ChangeRequestId")]
        public int ChangeRequestId { get; set; }

        [JsonProperty("RefundedAmount")]
        public double RefundedAmount { get; set; }

        [JsonProperty("CancellationCharge")]
        public double CancellationCharge { get; set; }

        [JsonProperty("ChangeRequestStatus")]
        public int ChangeRequestStatus { get; set; }
    }
}
