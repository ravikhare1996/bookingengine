using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tTicketBookingDetails
    {

        public tTicketBookingDetails() {
            
        }
        public int TBID { get; set; }

        public int TBDID { get; set; }

        public int PaxTypeId { get; set; }
        public string PaxType { get; set; }
        public string PaxName { get; set; }
        public string TicketNo { get; set; }
        public decimal SupplierAmount { get; set; }
        public decimal SellingPrice { get; set; }
    }
}
