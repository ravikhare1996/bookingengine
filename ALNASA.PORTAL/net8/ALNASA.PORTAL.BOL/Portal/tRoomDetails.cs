using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRoomDetails
    {
        public tRoomDetails() {
            SmokingPreference = false;
            RoomImageChanged = false;
        }
        public int RoomDetailId { get; set; }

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

        [Display(Name = "RoomDescription", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("TextArea")]
        public string RoomDescription { get; set; }

        [Display(Name = "RoomCancellationPolicy", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("TextArea")]
        public string RoomCancellationPolicy { get; set; }

        [Display(Name = "RoomImage", ResourceType = typeof(Resources.Labels_Portal))]
        public string RoomImage { get; set; }
        public bool RoomImageChanged { get; set; }

        [Display(Name = "RoomAmenity", ResourceType = typeof(Resources.Labels_Portal))]
        public string RoomAmenity { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomPrice", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Decimal")]
        public Decimal RoomPrice { get; set; }

        [Display(Name = "RoomTax", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("RoomTax")]
        public Decimal RoomTax { get; set; }

        [Display(Name = "SmokingPreference", ResourceType = typeof(Resources.Labels_Portal))]
        public bool SmokingPreference { get; set; }

        public string SmokingPreferenceText { get; set;   }

        public int UserId { get; set;   }
        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }
    }
}
