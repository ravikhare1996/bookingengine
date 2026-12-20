using Newtonsoft.Json;
using static CommonTbo.generaltbo;

namespace WebApi.Models.HotelAPi
{
    public class GenerateVoucherResponse
    {
        public bool VoucherStatus { get; set; }

        public BookingStatus Status { get; set; }
        public string HotelBookingStatus { get; set; }

        public int BookingId { get; set; }
        public string BookingRefNo { get; set; }
        public string ConfirmationNo { get; set; }

        public string InvoiceNumber { get; set; }

        public ResponseStatus ResponseStatus { get; set; }

        public string TraceId { get; set; }

        public Error Error { get; set; }
    }
    public enum BookingStatus
    {
        BookFailed = 0,
        Confirmed = 1,
        VerifyPrice = 3,
        Cancelled = 6
    }
    public enum ResponseStatus
    {
        NotSet = 0,
        Successfull = 1,
        Failed = 2,
        InValidRequest = 3,
        InValidSession = 4,
        InValidCredentials = 5
    }
    public class Error
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

}
