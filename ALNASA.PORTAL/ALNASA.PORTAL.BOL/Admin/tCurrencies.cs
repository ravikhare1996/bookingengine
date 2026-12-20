using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCurrencies
    {
        public int CurrencyId { get; set; }

        public int CompanyId { get; set; }
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("Select1")]
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CurrencyName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CurrencyNameEn", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CurrencyNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CurrencyNameAr", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CurrencyNameAR { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CurrencyCode", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(10)]
        public string CurrencyCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CurrencySymbol", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(10)]
        public string CurrencySymbol { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MinorUnit", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(20)]
        public string MinorUnit { get; set; }
        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
