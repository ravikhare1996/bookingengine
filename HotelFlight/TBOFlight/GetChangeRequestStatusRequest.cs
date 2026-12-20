using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBOFlight
{
  
    // --- Request Model ---
    public class GetChangeRequestStatusRequest
    {
        public string? EndUserIp { get; set; }
        public string TokenId { get; set; } = string.Empty;
        public long ChangeRequestId { get; set; } // Long is safer for IDs
        public int? BookingId { get; set; }
    }

    // --- Response Model ---
    public class ChangeRequestStatusResponseRoot : TBOFlight.TboResponseBase
    {
        public ChangeRequestStatusResponseObj? Response { get; set; }
        public int ResponseStatus { get; set; }
        public ErrorObj? Error { get; set; }
        public string? TraceId { get; set; }
        public long ChangeRequestId { get; set; }
        public decimal RefundedAmount { get; set; }
        public decimal CancellationCharge { get; set; }
        public decimal ServiceTaxOnRAF { get; set; }
        public int ChangeRequestStatus { get; set; }
    }

    public class ChangeRequestStatusResponseObj
    {
        public int ResponseStatus { get; set; } // 1 = Success
        public ErrorObj? Error { get; set; }
        public string? TraceId { get; set; }

        public long ChangeRequestId { get; set; }
        public decimal RefundedAmount { get; set; }
        public decimal CancellationCharge { get; set; }
        public decimal ServiceTaxOnRAF { get; set; }

        // 1=Unassigned, 2=Assigned, 3=Acknowledged, 4=Completed, 5=Rejected, 6=Closed, 7=Pending
        public int ChangeRequestStatus { get; set; }
    }
}
