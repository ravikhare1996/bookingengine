using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tSuppliers
    {
        public int SupplierId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SupplierName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(100)]
        public string SupplierName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "LicenseNo", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string LicenseNo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PhoneNo", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string PhoneNo { get; set; }

        [Display(Name = "OwnerFirstName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string OwnerFirstName { get; set; }

        [Display(Name = "OwnerLastName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string OwnerLastName { get; set; }

        [Display(Name = "MobileNo", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string MobileNo { get; set; }

        [Display(Name = "Designation", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string Designation { get; set; }

        [Display(Name = "TotalRooms", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Number")]
        public int TotalRooms { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReservationEmail", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Email")]
        [MaxLength(100)]
        public string ReservationEmail { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Address { get; set; }

        [Display(Name = "Website", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(100)]
        public string Website { get; set; }

        [Display(Name = "ZipCode", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string ZipCode { get; set; }

        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CountryId { get; set; }

        [Display(Name = "State", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int StateId { get; set; }

        [Display(Name = "City", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string City { get; set; }

        [Display(Name = "MBV", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Number")]
        public int MBV { get; set; }


        [Display(Name = "PanNumber", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string PanNumber { get; set; }


        [Display(Name = "NameAsPerPan", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string NameAsPerPan { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string SupplierUserName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Password", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string SupplierPassword { get; set; }

        [Compare("SupplierPassword", ErrorMessageResourceName = "PasswordMessage", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string ConfirmPassword { get; set; }

        public bool IsActive { get; set; }
        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }
        public int UserId { get; set; }
        public string OwnerName { get; set; }
        public string CountryName { get; set; }
        public string CreatedDate { get; set; }
    }
}
