using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tHotelTypes
    {
        public int HotelTypeId { get; set; }

        public int CompanyId { get; set; }
        public string HotelType { get; set; }
        public string RoomView { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelTypeEn", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string HotelTypeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelTypeAr", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string HotelTypeAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
