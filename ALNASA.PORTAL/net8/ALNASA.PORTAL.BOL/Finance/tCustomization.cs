using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class tCustomization
    {
        public tCustomization()
        {
            lang.setCulture();
            Id = 0;
            IsVoucherNoMandatory = false;
            SalesCostCenter = 0;
            PurchaseCostCenter = 0;
        }
        public int Id { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int BankGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CashGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int CashGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ChequeGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int ChequeGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ProfitLossLedger", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int ProfitLossLedger { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "EmployeeGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int EmployeeGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CustomerGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int CustomerGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SupplierGroup", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int SupplierGroup { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PostingType", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public int PostingType { get; set; }

        [Display(Name = "IsVoucherNoMandatory", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("checkbox")]
        public Boolean IsVoucherNoMandatory { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CashAccount", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int CashAccount { get; set; }

        [Display(Name = "CashCostCenter", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> CashCostCenter { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SalesAccount", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int SalesAccount { get; set; }

        [Display(Name = "SalesCostCenter", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> SalesCostCenter { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PurchaseAccount", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public int PurchaseAccount { get; set; }

        [Display(Name = "PurchaseCostCenter", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select1")]
        public Nullable<int> PurchaseCostCenter { get; set; }

        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }

    }
}
