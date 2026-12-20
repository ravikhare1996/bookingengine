using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;


namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCompanySettings
    {

        public tCompanySettings()
        {
            lang.setCulture();
            VatPercent = 0;
            AutoLogOutMins = 15;
        }
        public int CSID { get; set; }
        public int CompanyId { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CurrencyId { get; set; }

        [Display(Name = "CompanyBank", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CompanyBankId { get; set; }

        [Display(Name = "VatPercent", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Decimal")]
        public decimal VatPercent { get; set; }
        [Display(Name = "VatDescription", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(40)]
        public string VatDescription { get; set; }

        [Display(Name = "AutoLogOutMins", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        public int AutoLogOutMins { get; set; }

        [Display(Name = "SupplierGroup", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int SupplierGroupId { get; set; }

        [Display(Name = "CustomerGroup", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CustomerGroupId { get; set; }

        [Display(Name = "IndirectExpensesGroup", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int IndirectExpensesGroupId { get; set; }

        [Display(Name = "PurchaseAccount", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int PurchaseAccount { get; set; }

        [Display(Name = "SalesAccount", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int SalesAccount { get; set; }

        [Display(Name = "VATAccount", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int VATAccount { get; set; }

        [Display(Name = "CashBackAccount", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CashBackAccount { get; set; }

        [Display(Name = "FinYear", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int CurFinYearId { get; set; }

        [Display(Name = "PortalAccount", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int PortalAccount { get; set; }

    }
}
