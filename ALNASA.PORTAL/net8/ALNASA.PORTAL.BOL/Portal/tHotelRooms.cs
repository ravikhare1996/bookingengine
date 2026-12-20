using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tHotelRooms
    {
        public int HotelRoomId { get; set; }

        public int CompanyId { get; set; }
        public string RoomType { get; set; }
        public string HotelName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int HotelId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomAvailabilityType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int RoomAvailabilityTypeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "FromDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string FromDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ToDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string ToDate { get; set; }

        [Display(Name = "NoOfRooms", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Number")]
        public int NoOfRooms { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
