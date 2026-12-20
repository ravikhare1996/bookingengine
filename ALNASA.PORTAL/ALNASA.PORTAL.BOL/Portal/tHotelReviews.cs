using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tHotelReviews
    {
        public int HotelReviewId { get; set; }

        public int CompanyId { get; set; }
        public string HotelName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int HotelId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PostedDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string PostedDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReviewTitle", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("string")]
        [MaxLength(100)]
        public string ReviewTitle { get; set; }

        [Display(Name = "ReviewRating", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int ReviewRating { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReviewPosition", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(100)]
        public string ReviewPosition { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReviewDescription", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        public string ReviewDescription { get; set; }

        public string ReviewImage { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
