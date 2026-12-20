using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tStates
    {
        public int StateId { get; set; }

        public int CompanyId { get; set; }
        public string StateName { get; set; }
        public string CountryName { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CountryName", ResourceType = typeof(Resources.Labels))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StateNameEn", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string StateNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StateNameAr", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string StateNameAR { get; set; }

        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
