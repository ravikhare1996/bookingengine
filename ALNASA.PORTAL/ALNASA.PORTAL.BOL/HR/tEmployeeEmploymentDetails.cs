using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeEmploymentDetails
    {
        public tEmployeeEmploymentDetails() {
            JoiningDate = "";
            ConfirmationDate = "";
            JobTitle = "";
            Grade = "";
            ReportingTo = "";
            ManagementLevel = "";
        }
        public int EEDID { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "JoiningDate", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string JoiningDate { get; set; }

        [Display(Name = "ConfirmationDate", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("DateG")]
        [MaxLength(20)]
        public string ConfirmationDate { get; set; }


        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ProbationMonths", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public int ProbationMonths { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "NoticeDays", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public int NoticeDays { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "JobTitle", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int JobTitleId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ReportingTo", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int ReportingToId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Grade", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select1")]
        public int GradeId { get; set; }


        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ManagementLevel", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Select2")]
        public int ManagementLevelId { get; set; }

        public int UserId { get; set; }

        public string Grade { get; set; }

        public string JobTitle { get; set; }

        public string ReportingTo { get; set; }

        public string ManagementLevel { get; set; }

    }
}
