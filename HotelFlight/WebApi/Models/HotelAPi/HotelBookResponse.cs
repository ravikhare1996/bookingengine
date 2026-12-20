using Newtonsoft.Json;
using WebApi.Models.HotelSearch;

namespace WebApi.Models.HotelAPi
{
    // ===============================================
    //           RESPONSE MODELS
    // ===============================================

    public class HotelBookResponse
    {
        public string? Currency { get; set; }
        public string? TraceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public bool VoucherStatus { get; set; }
        public BookingStatus Status { get; set; }
        public string HotelBookingStatus { get; set; }

        public int? BookingId { get; set; }
        public string BookingRefNo { get; set; }
        public string ConfirmationNo { get; set; }

        public bool IsPriceChanged { get; set; }
        public bool IsCancellationPolicyChanged { get; set; }

        public decimal? NetAmount { get; set; }
        public decimal? TotalFare { get; set; }
        public decimal? TotalTax { get; set; }

        // Optional on ordinary successful Book replies; populated by TBO when
        // it reports replacement cancellation terms.
        public List<TboCancelPolicy>? CancelPolicies { get; set; }
        public string? LastCancellationDate { get; set; }
        public string? LastCancellationDeadline { get; set; }
        public string? LastVoucherDate { get; set; }

        public ResponseStatus ResponseStatus { get; set; }
        public Error Error { get; set; }
    }
    
   
    

}
