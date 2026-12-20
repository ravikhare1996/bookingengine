using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBOFlight
{
   // Request Model
    public class ReleasePnrRequest
    {
        public string EndUserIp { get; set; } = string.Empty;
        public string TokenId { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public string Source { get; set; } = string.Empty; // Airline Source (e.g., "GDS", "6E", etc.)
    }

    // Response Model
    public class ReleasePnrResponseRoot : TBOFlight.TboResponseBase
    {
        public ReleasePnrResponseObj? Response { get; set; }
    }

    public class ReleasePnrResponseObj
    {
        public string? TraceId { get; set; }
        public int ResponseStatus { get; set; } // 1 = Successful
        public ErrorObj? Error { get; set; }
    }
    public class ErrorObj
    {
        public int ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }   
}
