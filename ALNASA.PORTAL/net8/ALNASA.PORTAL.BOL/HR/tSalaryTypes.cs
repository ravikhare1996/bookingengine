using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tSalaryTypes
    {
        public int SalaryTypeId { get; set; }

        public int CompanyId { get; set; }
        public string SalaryType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SalaryTypeEn", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string SalaryTypeEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SalaryTypeAr", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("String")]
        [MaxLength(50)]
        public string SalaryTypeAR { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
