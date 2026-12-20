using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRoomTypes
    {
        public int RoomTypeId { get; set; }

        public int CompanyId { get; set; }
        public string RoomType { get; set; }
        public string RoomView { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomTypeEn", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomTypeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomTypeAr", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("String")]
        [MaxLength(200)]
        public string RoomTypeAR { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "NoOfBeds", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("Number")]
        public int NoOfBeds { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomView", ResourceType = typeof(Resources.Labels_Hotel))]
        [UIHint("Select1")]
        public int RoomViewId { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Umrah))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
