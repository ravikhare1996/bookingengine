using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tAgentFlightMarkUps
    {
        public int AFMID { get; set; }

        public int CompanyId { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int UserTypeId { get; set; }

        public int AgentId { get; set; }

        [Display(Name = "Airline", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int AirlineId { get; set; }

        [Display(Name = "MarkUpType", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select2")]
        public int MarkUpType { get; set; }

        [Display(Name = "MarkUpValue", ResourceType = typeof(Resources.Labels_Portal))]
        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Decimal")]
        public decimal MarkUpValue { get; set; }

        public int CreatedBy { get; set; }

        public string CreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public string ModifiedDate { get; set; }
        public string AgentName { get; set; }
        public string Airline { get; set; }
        public string MarkUpTypeText { get; set; }
    }
}
