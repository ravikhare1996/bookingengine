using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCompanyBanks
    {
        public int CompanyId { get; set; }

        public int CBId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string BankName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(100)]
        public string AccountName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountNo", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        public string AccountNo { get; set; }

        [Display(Name = "IBAN", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        public string IBAN { get; set; }

        [Display(Name = "SwiftCode", ResourceType = typeof(Resources.Labels))]
        [UIHint("Number")]
        public string SwiftCode { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
