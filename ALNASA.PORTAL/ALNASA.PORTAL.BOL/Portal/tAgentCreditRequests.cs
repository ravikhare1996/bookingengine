using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tAgentCreditRequests
    {
        public tAgentCreditRequests()
        {
        }
        public Int64 SLNO { get; set; }
        public int CRID { get; set; }
        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int AgentId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CreditTowards", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int CreditTowardsId { get; set; }

        [Display(Name = "CreditAmount", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("decimal")]
        public decimal CreditAmount { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }
        public string RejectionRemarks { get; set; }
        public int UserId { get; set; }
        public string AgentName { get; set; }
        public string CreditTowardsText { get; set; }
        public string CreatedDate { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string BtnDisabled { get; set; }

        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
    }

}
