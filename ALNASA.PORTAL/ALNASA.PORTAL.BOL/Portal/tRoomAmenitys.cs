using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRoomAmenitys
    {
        public int RoomAmenityId { get; set; }

        public int CompanyId { get; set; }
        public string RoomAmenity { get; set; }
        public string RoomView { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomAmenityEn", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomAmenityEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomAmenityAr", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomAmenityAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
