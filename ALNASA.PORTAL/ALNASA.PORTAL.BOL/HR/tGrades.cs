using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tGrades
    {
        public int GradeId { get; set; }

        public int CompanyId { get; set; }
        public string Grade { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "GradeEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string GradeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "GradeAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string GradeAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MinimumSalary", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Decimal")]
        public decimal MinimumSalary { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "MaximumSalary", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Decimal")]
        public decimal MaximumSalary { get; set; }

        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
