using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBOFlight
{
    // --- Request Model ---
    public class GetCancellationChargesRequest
    {
        public string? EndUserIp { get; set; }
        public string TokenId { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public int RequestType { get; set; } // 1 = FullCancellation
        public int BookingMode { get; set; } = 5; // Default 5 for API
    }

    // --- Response Model ---
    public class CancellationChargesResponseRoot : TBOFlight.TboResponseBase
    {
        public CancellationChargesResponseObj? Response { get; set; }
    }

    public class CancellationChargesResponseObj
    {
        public int ResponseStatus { get; set; } // 1 = Success
        public ErrorObj? Error { get; set; }
        public string? TraceId { get; set; }

        public decimal RefundAmount { get; set; }
        public decimal CancellationCharge { get; set; }
        public decimal ServiceTaxOnRAF { get; set; } // Kabhi kabhi aata hai
        public string? Remarks { get; set; }
        public string? Currency { get; set; }
    }
}
