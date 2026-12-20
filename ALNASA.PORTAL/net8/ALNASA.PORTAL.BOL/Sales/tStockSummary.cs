using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tStockSummary
    {
        public tStockSummary()
        {
            SLNO = 0;
            lang.setCulture();
        }
        public Int64 SLNO { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int OQuantity { get; set; }
        public decimal OPrice { get; set; }
        public decimal OTotal { get; set; }
        public int PQuantity { get; set; }
        public decimal PPrice { get; set; }
        public decimal PTotal { get; set; }
        public int SQuantity { get; set; }
        public decimal SPrice { get; set; }
        public decimal STotal { get; set; }
        public int CQuantity { get; set; }
        public decimal CPrice { get; set; }
        public decimal CTotal { get; set; }
    }
}
