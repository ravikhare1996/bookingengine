using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tJobTitles
    {
        public int JobTitleId { get; set; }

        public int CompanyId { get; set; }
        public string JobTitle { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "JobTitleEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string JobTitleEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "JobTitleAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string JobTitleAR { get; set; }

        [Display(Name = "JobDescription", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string JobDescription { get; set; }

        [Display(Name = "EssentialDuties", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string EssentialDuties { get; set; }

        [Display(Name = "EducationRequirements", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string EducationRequirements { get; set; }

        [Display(Name = "WorkExperience", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string WorkExperience { get; set; }
        
        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
