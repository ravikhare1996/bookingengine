using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tStaffs
    {
        public int StaffId { get; set; }

        public int CompanyId { get; set; }
        public string StaffName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StaffNameEn", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string StaffNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "StaffNameAr", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(50)]
        public string StaffNameAR { get; set; }

        [Display(Name = "StaffCode", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(20)]
        public string StaffCode { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
