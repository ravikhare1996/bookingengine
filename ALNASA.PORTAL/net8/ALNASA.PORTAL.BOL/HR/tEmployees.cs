using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployees
    {
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }

        public string EmployeeName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "EmployeeCode", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        public string EmployeeCode { get; set; }

        [Display(Name = "CardNumber", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(10)]
        public string CardNumber { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "FirstNameEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string FirstNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "FirstNameAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string FirstNameAr { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "LastNameEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string LastNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "LastNameAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string LastNameAr { get; set; }

        [Display(Name = "FatherName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string FatherName { get; set; }

        [Display(Name = "MotherName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string MotherName { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MaritalStatus", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int MaritalStatus { get; set; }

        [Display(Name = "SpouseName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string SpouseName { get; set; }

        [Display(Name = "Religion", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string Religion { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectDate", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DateOfBirth", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string DateOfBirth { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "GenderId", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select2")]
        public int GenderId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BloodGroupId", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select2")]
        public int BloodGroupId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "NationalityId", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int NationalityId { get; set; }
        public int UserId { get; set; }

        public string EmployeeImage { get; set; }
        public string UploadedImage { get; set; }


        public string Nationality { get; set; }

        public string BloodGroup { get; set; }

        public string Gender { get; set; }
        public string MaritalStatusText { get; set; }
    }
}
