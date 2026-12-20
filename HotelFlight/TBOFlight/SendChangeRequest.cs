using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBOFlight
{
    
    // --- Request Models ---
    public class SendChangeRequest
    {
        public string? EndUserIp { get; set; }
        public string TokenId { get; set; } = string.Empty;
        public int BookingId { get; set; }

        // 1=FullCancellation, 2=PartialCancellation, 3=Reissuance
        public int RequestType { get; set; }

        // 1=NoShow, 2=FlightCancelled, 3=Others
        public int CancellationType { get; set; }

        public string? Remarks { get; set; }

        // Mandatory only for Partial Cancellation
        public List<ChangeRequestSector>? Sectors { get; set; }
        public List<int>? TicketId { get; set; }
    }

    public class ChangeRequestSector
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;

        // Kept for backward compatibility with older clients that placed
        // ticket ids inside each sector. New requests should use the root
        // TicketId array defined on SendChangeRequest.
        public string? TicketId { get; set; }
    }

    // --- Response Models ---
    public class SendChangeResponseRoot : TBOFlight.TboResponseBase
    {
        public SendChangeResponseObj? Response { get; set; }
    }

    public class SendChangeResponseObj
    {
        public int ResponseStatus { get; set; } // 1 = Success
        public string? TraceId { get; set; }
        public List<TicketCRInfo> TicketCRInfo { get; set; } = new();
        public ErrorObj? Error { get; set; }
    }

    public class TicketCRInfo
    {
        public long ChangeRequestId { get; set; } // Unique ID for tracking refund
        public int Status { get; set; }
        public string? Remarks { get; set; }
        public int ChangeRequestStatus { get; set; }
        public int TicketId { get; set; }
        public decimal CancellationCharge { get; set; }
        public decimal RefundedAmount { get; set; }
        public decimal ServiceTaxOnRAF { get; set; }
        public decimal SwachhBharatCess { get; set; }
        public decimal KrishiKalyanCess { get; set; }
        public string? CreditNoteNo { get; set; }
        public DateTime? CreditNoteCreatedOn { get; set; }
    }
}
