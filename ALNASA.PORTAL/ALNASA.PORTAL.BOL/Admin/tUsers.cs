using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tUsers
    {
        public tUsers()
        {
            lang.setCulture();
            UserType = "General";
        }
        public int UserId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int UserRoleId { get; set; }
        public string UserRole { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "FullName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Email")]
        [MaxLength(80)]
        public string Email { get; set; }

        public int Theme { get; set; }

        [Display(Name = "Password", ResourceType = typeof(Resources.Labels))]
        [UIHint("Password")]
        [MaxLength(50)]
        public string Password { get; set; }

        public Boolean IsActive { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public string UserType { get; set; }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int ReferenceId { get; set; }

        public string Module { get; set; }
    }
}
