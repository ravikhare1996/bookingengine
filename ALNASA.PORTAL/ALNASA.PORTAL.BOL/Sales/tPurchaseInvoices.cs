using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Sales
{
    public class tPurchaseInvoices
    {
        public tPurchaseInvoices()
        {
            PurchaseInvoiceId = 0;
            JSONPurchaseInvoiceDetails = "[]";
            lang.setCulture();
            PurchaseInvoiceDetails = new List<tPurchaseInvoiceDetails>();
        }

        public int PurchaseInvoiceId { get; set; }
        [UIHint("Select1")]

        public int CompanyId { get; set; }

        [Display(Name = "InvoiceNo", ResourceType = typeof(Resources.Labels_Sales))]
        public string PurchaseInvoiceNo { get; set; }

        [Display(Name = "InvoiceDate", ResourceType = typeof(Resources.Labels_Sales))]
        public string PurchaseInvoiceDate { get; set; }

        [Display(Name = "ReferenceNo", ResourceType = typeof(Resources.Labels_Sales))]
        public string ReferenceNo { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SupplierName", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Select1")]
        public int SupplierId { get; set; }

        public string SupplierName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }
        public decimal SubTotal { get; set; }



        public decimal Total { get; set; }

        public decimal SupplierFee { get; set; }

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
        public string JSONPurchaseInvoiceDetails { get; set; }
        public List<tPurchaseInvoiceDetails> PurchaseInvoiceDetails { get; set; }
        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }
        public int PurchaseOrderId { get; set; }


        public string Address { get; set; }
        public string CRNumber { get; set; }
        public string VATNumber { get; set; }

        public string QRExpiryDate { get; set; }
        public string QRText { get; set; }
        public string QRData { get; set; }
        public int IsActive { get; set; }
        public string StatusText { get; set; }
    }
}
