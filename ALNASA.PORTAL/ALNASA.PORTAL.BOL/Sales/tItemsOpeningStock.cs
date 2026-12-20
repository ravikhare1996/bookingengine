using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tItemsOpeningStock
    {
        public int IOSID { get; set; }
        public int CompanyId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public int Flag { get; set; }
        public int UserId { get; set; }
    }
}
