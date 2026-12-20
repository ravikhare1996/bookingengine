using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCountries
    {
        public int CountryId { get; set; }

        public int CompanyId { get; set; }
        public string CountryName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CountryNameEn", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CountryNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CountryNameAr", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CountryNameAR { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
