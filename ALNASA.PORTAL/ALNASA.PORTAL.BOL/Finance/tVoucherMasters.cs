using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tVoucherMasters
    {
        public tVoucherMasters()
        {
            lang.setCulture();
            VOMVoucherDate = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            //VOMBankTransferDate = DateTime.Today.ToString(settings.dateFormat);
            VOMPayRepType = 1;
            VOMBankType = 1;
            IsSigleEntryVoucher = 0;
            VOMManualVoucherNo = "";
            LedgerId = 0;
            FromToLedgerDetails = "[]";
            Posted = false;
            JSONPaymentDetails = "[]";
            BranchId = 0;
            BranchIdTo = 0;
            DivisionId = 0;
            DivisionIdTo = 0;

            EmployeeId = 0;
            VehicleId = 0;
            VOMPayedReceivedBy = "-";
            BankCharges = 0;

        }
        public int VoucherID { get; set; }
        public int CompanyID { get; set; }
        public int FinYearID { get; set; }

        public int LedgerId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PayFrom", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int LedgerIdFrom { get; set; }

        [Display(Name = "ReceivedBy", ResourceType = typeof(Resources.Labels_Finance))]
        public int LedgerIdReceived { get; set; }

        [Display(Name = "BranchName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> BranchId { get; set; }

        [Display(Name = "CostCenter", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> DivisionId { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "VoucherNo", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(20)]
        public string VOMManualVoucherNo { get; set; }
        
        public string VOMVoucherNo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "VoucherDate", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("date")]
        [MaxLength(20)]
        public string VOMVoucherDate { get; set; }

        public string VOMVoucherType { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PayerName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(50)]
        public string VOMPayedReceivedBy { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PaymentType", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> VOMPayRepType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankType", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> VOMBankType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Banks", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> VOMBankId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ChequeNo", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(20)]
        public string VOMChequeNo { get; set; }

        [Display(Name = "ChequePayeeName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(20)]
        public string VOMChequePayeeName { get; set; }

        [Display(Name = "ChequeDate", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("date")]
        [MaxLength(50)]
        public string VOMChequeDate { get; set; }

        [Display(Name = "BankTransferDate", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("date")]
        [MaxLength(50)]
        public string VOMBankTransferDate { get; set; }

        [Display(Name = "PlaceOfIssue", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(20)]
        public string VOMPlaceOfIssue { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("TextArea")]
        [MaxLength(250)]
        public string VOMDescription { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public Nullable<int> VOMStatus { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PayTo", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int LedgerIdTo { get; set; }

        [Display(Name = "BranchName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> BranchIdTo { get; set; }

        [Display(Name = "CostCenter", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public Nullable<int> DivisionIdTo { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("TextArea")]
        [MaxLength(250)]
        public string VOMDescriptionTo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Amount", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("DecimalWC")]
        public string Amount { get; set; }

        public Boolean Posted { get; set; }
        public int IsSigleEntryVoucher { get; set; }

        public string FromToLedgerDetails { get; set; }

        public List<tVoucherDetails> VoucherDetails { get; set; }

        public string JSONPaymentDetails { get; set; }

        public List<tPaymentDetails> PaymentDetails { get; set; }

        public Boolean Deleted { get; set; }
        public string DeletedText { get; set; }

        public string Type { get; set; }

        public int PaymentReceiptStatus { get; set; }

        public string PaymentReceiptStatusCSS { get; set; }

        [Display(Name = "BankCharges", ResourceType = typeof(Resources.Labels_Finance))]
        public decimal BankCharges { get; set; }
        [Display(Name = "VAT", ResourceType = typeof(Resources.Labels_Finance))]
        public decimal BankChargesVAT { get; set; }
        
        [Display(Name = "EmployeeName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> EmployeeId { get; set; }

        [Display(Name = "VehicleName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> VehicleId { get; set; }

        public int voucherDetailId { get; set; }

        public int voucherDetailIdTo { get; set; }
        public string PostedText { get; set; }

        public bool EInvoice { get; set; }

        public string PaymentType { get; set; }

        public string PayFrom { get; set; }

        public string PayTo { get; set; }

        public string Branch { get; set; }

        public string CostCentre { get; set; }
    }
}
