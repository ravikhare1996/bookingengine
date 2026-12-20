using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeePassportDetails
    {
        public tEmployeePassportDetails() {
            PassportNo = "";
            PlaceOfIssue = "";
            IssuedDate = "";
            ExpiryDate = "";
            PassportNo = "";
        }
        public int EPDID { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PassportNo", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(20)]
        public string PassportNo { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "PlaceOfIssue", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(40)]
        public string PlaceOfIssue { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IssuedDate", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string IssuedDate { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ExpiryDate", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string ExpiryDate { get; set; }

        public int UserId { get; set; }

    }
}
