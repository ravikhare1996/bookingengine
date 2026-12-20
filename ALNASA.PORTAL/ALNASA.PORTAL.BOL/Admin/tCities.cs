using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tCities
    {
        public int CityId { get; set; }

        public int CompanyId { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CountryName", ResourceType = typeof(Resources.Labels))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CityNameEn", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CityNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CityNameAr", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(200)]
        public string CityNameAR { get; set; }

        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
