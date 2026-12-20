using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tUserRoles
    {
        public tUserRoles()
        {
            lang.setCulture();
            UserRoleId = 0;
            Dashboard = "Empty";
        }

        public int UserRoleId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserRoleName", ResourceType = typeof(Resources.Labels))]
        [UIHint("String")]
        [MaxLength(50)]
        public string UserRoleName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public List<tUserRoleDetails> UserRoleDetails { get; set; }

        [Display(Name = "Dashboard", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public string Dashboard { get; set; }

        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsActive { get; set; }

        public string overAllPermissions { get; set; }
        public string Module { get; set; }
    }

    public class tUserRoleDetails
    {
        public int MenuId { get; set; }
        public string Permissions { get; set; }
    }
}
