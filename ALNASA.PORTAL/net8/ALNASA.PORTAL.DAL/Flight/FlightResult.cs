using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.DAL.Flight
{
    public class FlightResult
    {
        public string FlightFrom { get; set; }
        public string FlightTo { get; set; }
        public DateTime ReturnDate { get; set; }
        public DateTime DepartureFrom { get; set; }
        public int TotalInfants { get; set; }
        public int TotalChildren { get; set; }
        public int TotalAdults { get; set; }
        public string Class { get; set; }

        public string FlightType { get; set; }
    }
}
