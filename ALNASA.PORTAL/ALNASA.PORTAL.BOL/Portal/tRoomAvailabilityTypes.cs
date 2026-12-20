using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRoomAvailabilityTypes
    {
        public int RoomAvailabilityTypeId { get; set; }

        public int CompanyId { get; set; }
        public string RoomAvailabilityType { get; set; }
        public string RoomView { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomAvailabilityTypeEn", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomAvailabilityTypeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomAvailabilityTypeAr", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomAvailabilityTypeAR { get; set; }


        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
