using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tAgentDebitCredits
    {
        public tAgentDebitCredits()
        {
            CashBalance = "0.00";
            CreditBalance = "0.00";
        }
        public int ACID { get; set; }
        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int AgentId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CashBalance", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string CashBalance { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CreditBalance", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(20)]
        public string CreditBalance { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CreditTowards", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int CreditTowardsId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CreditType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int CreditTypeId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DebitTowards", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int DebitTowardsId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "DebitType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int DebitTypeId { get; set; }

        public int TransactionType { get; set; }

        [Display(Name = "DebitAmount", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("decimal")]
        public decimal Debit { get; set; }

        [Display(Name = "CreditAmount", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("decimal")]
        public decimal Credit { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Description { get; set; }

        public int UserId { get; set; }
        public string AgentName { get; set; }
        public string CreditTowardsText { get; set; }
        public string CreditTypeText { get; set; }
        public string CreatedDate { get; set; }
    }

}
