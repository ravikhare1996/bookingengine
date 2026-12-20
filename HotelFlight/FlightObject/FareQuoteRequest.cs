using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightObject
{
    public class FareQuoteRequest
    {
        public string? EndUserIp { get; set; }

        [Required(ErrorMessage = "TokenId is mandatory.")]
        public string? TokenId { get; set; }

        [Required(ErrorMessage = "TraceId is mandatory.")]
        public string? TraceId { get; set; }

        [Required(ErrorMessage = "ResultIndex is mandatory.")]
        public string? ResultIndex { get; set; }
    }

}
