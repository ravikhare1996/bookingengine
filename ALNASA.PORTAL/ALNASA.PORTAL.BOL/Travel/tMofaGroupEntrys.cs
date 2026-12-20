using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tMofaGroupEntrys
    {
        public tMofaGroupEntrys()
        {
            PDiscountType = 1;
            SDiscountType = 1;
            GroupName = "";
            Remarks = "";
            IsGST = true;
        }
        public int MGEID { get; set; }
        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "InvoiceNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(20)]
        public string InvoiceNo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "InvoiceDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string InvoiceDate { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Supplier", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int SupplierId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int AgentId { get; set; }

        [Display(Name = "SubAgent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int? SubAgentId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MofaDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string MofaDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "GroupCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(30)]
        public string GroupCode { get; set; }

        [Display(Name = "GroupName", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string GroupName { get; set; }


        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "VisaValidity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int VisaValidity { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(100)]
        public string Remarks { get; set; }

        [Display(Name = "GroupLeader", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string GroupLeader { get; set; }

        [Display(Name = "GLPassportNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(20)]
        public string GLPassportNo { get; set; }

        [Display(Name = "GLMofaNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(20)]
        public string GLMofaNo { get; set; }

        [Display(Name = "Location", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int? LocationId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Display(Name = "City", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int? CityId { get; set; }

        [Display(Name = "AdultRate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PAdultRate { get; set; }

        [Display(Name = "AdultQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("number")]
        public int PAdultQuantity { get; set; }

        [Display(Name = "ChildQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int PChildQuantity { get; set; }

        [Display(Name = "InfantRate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PInfantRate { get; set; }

        [Display(Name = "InfantQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int PInfantQuantity { get; set; }

        [Display(Name = "TotalVisa", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public int PTotalVisa { get; set; }

        [Display(Name = "DiscountType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public int PDiscountType { get; set; }

        [Display(Name = "Discount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PDiscount { get; set; }

        [Display(Name = "Total", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PTotal { get; set; }

        [Display(Name = "VatPercent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PVatPercent { get; set; }

        [Display(Name = "VatValue", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PVatValue { get; set; }

        [Display(Name = "NetTotal", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PNetTotal { get; set; }

        [Display(Name = "AdultRate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SAdultRate { get; set; }

        [Display(Name = "AdultQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("number")]
        public int SAdultQuantity { get; set; }

        [Display(Name = "ChildQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int SChildQuantity { get; set; }

        [Display(Name = "InfantRate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SInfantRate { get; set; }

        [Display(Name = "InfantQuantity", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int SInfantQuantity { get; set; }

        [Display(Name = "TotalVisa", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public int STotalVisa { get; set; }

        [Display(Name = "DiscountType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public int SDiscountType { get; set; }

        [Display(Name = "Discount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SDiscount { get; set; }

        [Display(Name = "Total", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal STotal { get; set; }

        [Display(Name = "VatPercent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SVatPercent { get; set; }

        [Display(Name = "VatValue", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SVatValue { get; set; }

        [Display(Name = "NetTotal", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SNetTotal { get; set; }

        [Display(Name = "Profit", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Profit { get; set; }

        [Display(Name = "IsGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("checkbox")]
        public bool IsGST { get; set; }

        [Display(Name = "SupplierFee", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SupplierFee { get; set; }

        [Display(Name = "Commission", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PCommission { get; set; }

        [Display(Name = "TDS", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PTDS { get; set; }

        [Display(Name = "SGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PSGST { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PCGST { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PIGST { get; set; }

        [Display(Name = "Commission", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SCommission { get; set; }

        [Display(Name = "TDS", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal STDS { get; set; }

        [Display(Name = "SGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SSGST { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SCGST { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SIGST { get; set; }

        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal IGST { get; set; }
        public decimal TDS { get; set; }

        public int CreatedBy { get; set; }

        public string Agent { get; set; }
        public string SubAgent { get; set; }
        public string Supplier { get; set; }
        public string Country { get; set; }
        public string City { get; set; }

        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerCRNumber { get; set; }
        public string CustomerVatNo { get; set; }

        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }

        public string PDiscountTypeText { get; set; }

        public string SDiscountTypeText { get; set; }

        public string PQRExpiryDate { get; set; }
        public string PQRText { get; set; }
        public string PQRData { get; set; }
        public string SQRExpiryDate { get; set; }
        public string SQRText { get; set; }
        public string SQRData { get; set; }

        public int IsActive { get; set; }
        public string StatusText { get; set; }

        public decimal AdultSubTotal { get; set; }
        public decimal InfantSubTotal { get; set; }
        public int TotalVisa { get; set; }
    }
}
