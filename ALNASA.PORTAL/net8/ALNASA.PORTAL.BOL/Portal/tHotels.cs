using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tHotels
    {
        public int HotelId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int HotelTypeId { get; set; }

        public string HotelType { get; set; }

        public string HotelName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelNameEn", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string HotelNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "HotelNameAr", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(200)]
        public string HotelNameAr { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StartContractDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string StartContractDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StartContractDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string EndContractDate { get; set; }


        [Display(Name = "CheckInTime", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public string CheckInTime { get; set; }

        [Display(Name = "CheckOutTime", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public string CheckOutTime { get; set; }

        [Display(Name = "MinimumStay", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Number")]
        public int MinimumStay { get; set; }

        [Display(Name = "MaximumStay", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Number")]
        public int MaximumStay { get; set; }

        [Display(Name = "StarRating", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int StarRating { get; set; }

        [Display(Name = "HotelEmailID", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Email")]
        public string HotelEmailId { get; set; }


        [Display(Name = "HotelInfo", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("TextArea")]
        public string HotelInfo { get; set; }

        [Display(Name = "LocationInfo", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("TextArea")]
        public string LocationInfo { get; set; }

        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Display(Name = "City", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CityId { get; set; }

        public string CountryName { get; set;   }
        public string CityName { get; set; }

        public string HotelAmenities { get; set; }

        [Display(Name = "HotelAddress", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("String")]
        public string HotelAddress { get; set; }

        [Display(Name = "PostalCode", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("String")]
        [MaxLength(20)]
        public string PostalCode { get; set; }

        [Display(Name = "PhoneNo", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("String")]
        [MaxLength(20)]
        public string PhoneNo { get; set; }

        [Display(Name = "ThumbImage", ResourceType = typeof(Resources.Labels_Portal))]
        public string ThumbImage { get; set; }

        [Display(Name = "HotelImage", ResourceType = typeof(Resources.Labels_Portal))]
        public string HotelImage { get; set; }

        public bool ThumbImageChanged { get; set; }
        public bool HotelImageChanged { get; set; }
        public bool IsActive { get; set; }

        public int UserId { get; set;   }

        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }
    }
}
