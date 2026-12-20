using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tAirLines
    {
        public int AirLineId { get; set; }

        public int CompanyId { get; set; }
        public string AirLine { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AirLineEn", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string AirLineEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AirLineAr", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string AirLineAR { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AirLineCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(2)]
        public string AirLineCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Designator", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(3)]
        public string Designator { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
