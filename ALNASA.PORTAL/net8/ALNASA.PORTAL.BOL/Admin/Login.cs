using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class Login
    {
        public Login()
        {
            UserName = "";
            Password = "";
            ErrorMessage = "";
            IsError = false;
            ShowErrPopUp = false;
            ForceLogin = false;
        }
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [MaxLength(30)]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "UserName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Password")]
        [MaxLength(30)]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public bool IsError { get; set; }

        public bool ShowErrPopUp { get; set; }

        public bool ForceLogin { get; set; }
    }
}
