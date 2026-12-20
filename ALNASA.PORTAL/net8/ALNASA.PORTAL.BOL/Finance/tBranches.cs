using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tBranches
    {
        public tBranches()
        {
            lang.setCulture();
            this.BranchId = 0;
            this.CompanyId = 0;
        }
        public int BranchId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CompanyName", ResourceType = typeof(Resources.Labels_Admin))]
        [UIHint("Select2")]
        public int CompanyId { get; set; }

        public string CMPCompanyName { get; set; }
        public string BranchName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BranchNameEn", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [StringLength(35, MinimumLength = 3, ErrorMessageResourceName = "MinLengthChar3", ErrorMessageResourceType = typeof(Resources.Messages))]
        public string BranchNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BranchNameAr", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [StringLength(35, MinimumLength = 3, ErrorMessageResourceName = "MinLengthChar3", ErrorMessageResourceType = typeof(Resources.Messages))]
        public string BranchNameAr { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("TextArea")]
        [MaxLength(250)]
        public string BranchAddress { get; set; }

        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Finance))]
        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("String")]
        [MaxLength(50)]
        [DisplayName("Email")]
        public string Email { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Number")]
        [MaxLength(14)]
        public string Phone { get; set; }

        [Display(Name = "Fax", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Number")]
        [MaxLength(14)]
        public string Fax { get; set; }



        public string BranchCode { get; set; }
        public string Supervisor { get; set; }


        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }
}
