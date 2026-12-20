using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Portal
{
    public class tAgentCashRequests
    {
        public tAgentCashRequests()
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
        [Display(Name = "RequestType", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select2")]
        public int RequestTypeId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Bank", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select1")]
        public int BankId { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Branch", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string Branch{ get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountNo", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string AccountNo { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TransactionNo", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("String")]
        [MaxLength(50)]
        public string TransactionNo { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TransactionDate", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("DateG")]
        public string TransactionDate { get; set; }

        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CreditTowards", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("Select2")]
        public int CreditTowardsId { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("decimal")]
        public decimal Amount { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(Resources.Labels_Portal))]
        [UIHint("TextArea")]
        [MaxLength(500)]
        public string Remarks { get; set; }

        public string RejectionRemarks { get; set; }

        public int UserId { get; set; }
        public string AgentName { get; set; }
        public string CreditTowardsText { get; set; }
        public string RequestTypeText { get; set; }
        public string BankName { get; set; }
        public string CreatedDate { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string BtnDisabled { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
    }

}
