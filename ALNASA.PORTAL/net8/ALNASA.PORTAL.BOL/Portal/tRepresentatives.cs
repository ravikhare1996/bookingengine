using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tRepresentatives
    {
        public int RPID { get; set; }

        public int CompanyId { get; set; }
        public string AgentName { get; set; }
        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int AgentId{ get; set; }

        [Display(Name = "Title", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int TitleId { get; set; }


        [Display(Name = "Name", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("String")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Email")]
        [MaxLength(100)]
        public string Email { get; set; }

        [Display(Name = "PhoneNo", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Number")]
        public string PhoneNo { get; set; }
        public string TitleText { get; set; }
        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }
}
