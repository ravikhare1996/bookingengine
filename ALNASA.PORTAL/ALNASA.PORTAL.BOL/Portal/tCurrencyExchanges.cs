using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tCurrencyExchanges
    {
        public Int64 SLNO { get; set; }

        public int CEID { get; set; }

        public int CompanyId { get; set; }

        [Display(Name = "BaseCurrency", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int BaseCurrencyId { get; set; }

        [Display(Name = "ToCurrency", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int ToCurrencyId { get; set; }

        public string BaseCurrency { get; set; }

        public string ToCurrency { get; set; }

        [Display(Name = "ExchangeRate", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("decimal")]
        public decimal ExchangeRate { get; set; }

        public int CreatedBy { get; set; }

        public string CreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public string ModifiedDate { get; set; }
    }
}
