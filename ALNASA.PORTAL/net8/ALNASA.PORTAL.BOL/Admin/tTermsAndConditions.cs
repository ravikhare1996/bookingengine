using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tTermsAndConditions
    {
        public tTermsAndConditions()
        {
            this.TextBold = 0;
        }
        public int TACID { get; set; }

        public int CompanyId { get; set; }
        public string TermsAndCondition { get; set; }

        [Display(Name = "For", ResourceType = typeof(Resources.Labels_Admin))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int ForId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TermsAndConditionEn", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("String")]
        [MaxLength(300)]
        public string TermsAndConditionEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TermsAndConditionAr", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("String")]
        [MaxLength(300)]
        public string TermsAndConditionAR { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TextBold", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Select2")]
        public int TextBold { get; set; }
        public string TextBoldText { get; set; }

        [Display(Name = "SequenceNo", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Number")]
        public int SequenceNo { get; set; }

        public bool IsActive { get; set; }

        public int UserId { get; set;   }
    }
}
