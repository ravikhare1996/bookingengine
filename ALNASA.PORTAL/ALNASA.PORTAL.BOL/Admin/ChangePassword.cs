using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class ChangePassword
    {
        public ChangePassword()
        {
        }
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels))]
        public string UserName { get; set; }
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "OldPassword", ResourceType = typeof(Resources.Labels))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string OldPassword { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "NewPassword", ResourceType = typeof(Resources.Labels))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string NewPassword { get; set; }

        [Compare("NewPassword", ErrorMessageResourceName = "PasswordMessage", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(Resources.Labels))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string ConfirmPassword { get; set; }
        public int UserId { get; set; }
    }
}
