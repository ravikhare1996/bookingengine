using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tLocations
    {
        public int LocationId { get; set; }

        public int CompanyId { get; set; }
        public string Location { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "LocationEn", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string LocationEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "LocationAr", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string LocationAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
