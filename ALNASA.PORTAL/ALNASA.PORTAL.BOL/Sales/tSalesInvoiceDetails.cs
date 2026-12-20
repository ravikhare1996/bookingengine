using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tSalesInvoiceDetails
    {
        public tSalesInvoiceDetails()
        {
            SIDID = 0;
            lang.setCulture();
        }
        public DateTime? InvDate { get; set; }
        public int SIDID { get; set; }
        public int SalesInvoiceId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsPercentage { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }

        public decimal SGSTValue { get; set; }

        public decimal CGSTValue { get; set; }

        public decimal IGSTValue { get; set; }

        public decimal NetTotal { get; set; }
        public Int64 SLNO { get; set; }

        public decimal SGST { get; set; }

        public decimal CGST { get; set; }

        public decimal IGST { get; set; }

        public string HSNSACNo { get; set; }
    }
}
