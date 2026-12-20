using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tTicketBookings
    {

        public tTicketBookings() {
            ReIssue = "1";
            Amex = "1";
            AutoInv = "1";
            ROE =1;
            IsGST = true;
        }
        public int TBID { get; set; }

        public int CompanyId { get; set; }

        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }

        [Display(Name = "JourneyType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public int JourneyType { get; set; }

        [Display(Name = "BookingDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        public string BookingDate { get; set; }

        [Display(Name = "SupplierType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public int SupplierType { get; set; }

        [Display(Name = "Supplier", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int SupplierId { get; set; }

        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int AgentId { get; set; }

        [Display(Name = "Location", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int LocationId { get; set; }

        [Display(Name = "BookingType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public int BookingTypeId { get; set; }

        [Display(Name = "AirLine", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int AirLineId { get; set; }

        [Display(Name = "AirLineCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [Editable(false)]
        public string AirLineCode { get; set; }

        [Display(Name = "Designator", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [Editable(false)]
        public string Designator { get; set; }

        [Display(Name = "TicketNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(20)]
        public string TicketNo { get; set; }

        [Display(Name = "PaxType", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int PaxType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PaxName", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string PaxName { get; set; }

        [Display(Name = "BSign", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string BSign { get; set; }

        [Display(Name = "StaffSign", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int? StaffSign { get; set; }

        [Display(Name = "TourCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string TourCode { get; set; }

        [Display(Name = "FareBasis", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string FareBasis { get; set; }

        [Display(Name = "Trip", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string Trip { get; set; }

        [Display(Name = "FlightClass", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public string FlightClass { get; set; }

        [Display(Name = "ReIssue", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public string ReIssue { get; set; }

        [Display(Name = "Amex", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public string Amex { get; set; }

        [Display(Name = "EmployeeNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string EmployeeNo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TravelDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string TravelDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReturnDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string ReturnDate { get; set; }

        [Display(Name = "AirPNR", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(20)]
        public string AirPNR { get; set; }

        [Display(Name = "FlightNo", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(20)]
        public string FlightNo { get; set; }

        [Display(Name = "CRS", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(20)]
        public string CRS { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Sector", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(50)]
        public string Sector { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(100)]
        public string Remarks { get; set; }

        [Display(Name = "TaxDetails", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(100)]
        public string TaxDetails { get; set; }

        [Display(Name = "FileName", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(100)]
        public string FileName { get; set; }

        [Display(Name = "AutoInv", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select2")]
        public string AutoInv { get; set; }

        [Display(Name = "LPONO", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(50)]
        public string LPONO { get; set; }

        [Display(Name = "PCC", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(50)]
        public string PCC { get; set; }

        [Display(Name = "GPNRNO", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(50)]
        public string GPNRNO { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IATANO", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(50)]
        public string IATANO { get; set; }

        [Display(Name = "NoOfSegment", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Number")]
        public int NoOfSegment { get; set; }

        [Display(Name = "CostCenter", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int? CostCenterId { get; set; }

        [Display(Name = "DueDate", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string DueDate { get; set; }

        [Display(Name = "ROE", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal ROE { get; set; }

        [Display(Name = "PublishedFare", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PublishedFareAdult { get; set; }

        [UIHint("decimal")]
        public decimal PublishedFareChild { get; set; }

        [UIHint("decimal")]
        public decimal PublishedFareInfant { get; set; }

        [Display(Name = "MarketFare", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal MarketFareAdult { get; set; }

        [UIHint("decimal")]
        public decimal MarketFareChild { get; set; }

        [UIHint("decimal")]
        public decimal MarketFareInfant { get; set; }

        [Display(Name = "TaxDetails", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("string")]
        [MaxLength(100)]
        public string TaxDetails1 { get; set; }

        [Display(Name = "Tax", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Tax { get; set; }

        [Display(Name = "STDCommission", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal STDCommission { get; set; }

        [Display(Name = "SupplierFee", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SupplierFee { get; set; }

        [Display(Name = "Total", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SupplierTotalAdult { get; set; }

        [UIHint("decimal")]
        public decimal SupplierTotalChild { get; set; }

        [UIHint("decimal")]
        public decimal SupplierTotalInfant { get; set; }

        [Display(Name = "SupplierAmount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        [Editable(false)]
        public decimal SupplierAmountAdult { get; set; }

        [UIHint("decimal")]
        public decimal SupplierAmountChild { get; set; }

        [UIHint("decimal")]
        public decimal SupplierAmountInfant { get; set; }

        [Display(Name = "InputVat", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal InputVatAdult { get; set; }

        [UIHint("decimal")]
        public decimal InputVatChild { get; set; }

        [UIHint("decimal")]
        public decimal InputVatInfant { get; set; }

        [Display(Name = "ServiceFee", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal ServiceFee { get; set; }

        [Display(Name = "ExtraEarning", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal ExtraEarning { get; set; }

        [Display(Name = "PaybackAmount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal PaybackAmount { get; set; }

        [Display(Name = "CCCharges", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal CCCharges { get; set; }

        [Display(Name = "Discount", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Discount { get; set; }

        [Display(Name = "OutputVat", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal OutputVatAdult { get; set; }

        [UIHint("decimal")]
        public decimal OutputVatChild { get; set; }

        [UIHint("decimal")]
        public decimal OutputVatInfant { get; set; }

        [Display(Name = "Total", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SellingTotalAdult { get; set; }

        [UIHint("decimal")]
        public decimal SellingTotalChild { get; set; }

        [UIHint("decimal")]
        public decimal SellingTotalInfant { get; set; }

        [Display(Name = "SellingPrice", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal SellingPriceAdult { get; set; }

        [UIHint("decimal")]
        public decimal SellingPriceChild { get; set; }

        [UIHint("decimal")]
        public decimal SellingPriceInfant { get; set; }

        [Display(Name = "Profit", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal ProfitAdult { get; set; }
        [UIHint("decimal")]
        public decimal ProfitChild { get; set; }
        [UIHint("decimal")]
        public decimal ProfitInfant { get; set; }

        [Display(Name = "IsGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("checkbox")]
        public bool IsGST { get; set; }

        [Display(Name = "TDS", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Input_TDS { get; set; }

        [Display(Name = "STDCommission", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Output_STDCommission { get; set; }

        [Display(Name = "TDS", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Output_TDS { get; set; }

        [Display(Name = "SGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Input_SGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Input_SGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Input_SGSTInfant { get; set; }

        [Display(Name = "SGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Output_SGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Output_SGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Output_SGSTInfant { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Input_CGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Input_CGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Input_CGSTInfant { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Output_CGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Output_CGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Output_CGSTInfant { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Input_IGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Input_IGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Input_IGSTInfant { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("decimal")]
        public decimal Output_IGSTAdult { get; set; }

        [UIHint("decimal")]
        public decimal Output_IGSTChild { get; set; }

        [UIHint("decimal")]
        public decimal Output_IGSTInfant { get; set; }

        public decimal SGST { get; set; }

        public decimal CGST { get; set; }
        public decimal IGST { get; set; }
        public decimal TDS { get; set; }

        public string CreatedDate { get; set; }
        
        public int CreatedBy { get; set; }

        public string BookingTypeText { get; set; }
        public string PaxTypeText { get; set; }

        public string PQRExpiryDate { get; set; }
        public string PQRText { get; set; }
        public string PQRData { get; set; }
        public string SQRExpiryDate { get; set; }
        public string SQRText { get; set; }
        public string SQRData { get; set; }
        public List<tTicketBookingDetails> TicketBookingDetails { get; set; }
        public string JSONTicketBookingDetails { get; set; }
        public decimal NetSupplierAmount     { get; set; }
        public decimal NetSellingPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal SupplierAmount { get; set; }
        public decimal InputVat { get; set; }
        public decimal OutputVat { get; set; }

        public string SupplierName { get; set; }
        public string CustomerName { get; set; }


    }
}
