using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeEmergencyDetails
    {

        public tEmployeeEmergencyDetails() {
            Name = "";
            Phone = "";
            Relation = "";
            Email = "";
            MobileNo = "";
        }
        public int EEDID { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Name", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string Name { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public string Phone { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Relation", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(20)]
        public string Relation { get; set; }

        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Email")]
        [MaxLength(80)]
        public string Email { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MobileNo", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public string MobileNo { get; set; }

        public int UserId { get; set; }

    }
}
