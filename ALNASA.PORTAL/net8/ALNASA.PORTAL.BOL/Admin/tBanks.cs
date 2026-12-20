using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tBanks
    {
        public int BankId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string BankName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
