using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRoomMarkUps
    {
        public int RoomMarkUpId { get; set; }

        public int CompanyId { get; set; }
        public string RoomType { get; set; }
        public string HotelName { get; set; }
        public string MarkUpType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int HotelId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MarkUpType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int MarkUpTypeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "RoomPrice", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Decimal")]
        public decimal RoomPrice { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
