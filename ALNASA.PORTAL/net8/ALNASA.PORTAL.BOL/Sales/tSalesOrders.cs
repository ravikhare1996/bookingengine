using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tSalesOrders
    {
        public tSalesOrders()
        {
            SalesOrderId = 0;
            JSONSalesOrderDetails = "[]";
            lang.setCulture();
            SalesOrderDetails = new List<tSalesOrderDetails>();
        }

        public int SalesOrderId { get; set; }
        [UIHint("Select1")]

        public int CompanyId { get; set; }

        [Display(Name = "OrderNo", ResourceType = typeof(Resources.Labels_Sales))]
        public string SalesOrderNo { get; set; }

        [Display(Name = "OrderDate", ResourceType = typeof(Resources.Labels_Sales))]
        public string SalesOrderDate { get; set; }

        [Display(Name = "ReferenceNo", ResourceType = typeof(Resources.Labels_Sales))]
        public string ReferenceNo { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CustomerName", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select1")]
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }
        public decimal SubTotal { get; set; }



        public decimal Total { get; set; }

        public decimal ServiceFee { get; set; }

        public decimal Commission { get; set; }

        public decimal TDS { get; set; }
        public decimal TDSValue { get; set; }



        public decimal SGSTValue { get; set; }

        public decimal CGSTValue { get; set; }

        public decimal IGSTValue { get; set; }

        public decimal NetTotal { get; set; }

        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string JSONSalesOrderDetails { get; set; }
        public List<tSalesOrderDetails> SalesOrderDetails { get; set; }
        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }
        public bool Invoiced { get; set; }


        public string Address { get; set; }
        public string CRNumber { get; set; }
        public string VATNumber { get; set; }
    }
}
