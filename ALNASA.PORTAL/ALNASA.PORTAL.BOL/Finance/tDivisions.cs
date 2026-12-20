using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tDivisions
    {
        public tDivisions()
        {
            lang.setCulture();
            DivisionId = 0;
        }

        public int DivisionId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CompanyName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public int CompanyId { get; set; }

        public string CMPCompanyName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DivisionName", ResourceType = typeof(Resources.Labels_Finance))]
        [DisplayName("Division Name")]
        [UIHint("String")]
        [StringLength(35, MinimumLength = 3, ErrorMessageResourceName = "MinLengthChar3", ErrorMessageResourceType = typeof(Resources.Messages))]
        public string DIVDivisionName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string DIVDescription { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsActive { get; set; }

        public int CCGroupId { get; set; }
    }
}
