using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class tPaymentDetails
    {
        public int ID { get; set; }
        public int VoucherId { get; set; }
        public int TripRequestId { get; set; }
        public int DataId { get; set; }
        public string RequestNo { get; set; }
        public string RequestDate { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Profit { get; set; }
        public Boolean Flag { get; set; }
    }
}
