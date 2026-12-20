using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tSubAgents
    {
        public int SubAgentId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Agent", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("Select1")]
        public int CustomerId { get; set; }
        public string Agent { get; set; }
        public string SubAgentName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SubAgentNameEn", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string SubAgentNameEn { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "SubAgentNameAr", ResourceType = typeof(Resources.Labels_Travel))]
        [UIHint("String")]
        [MaxLength(200)]
        public string SubAgentNameAR { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CRNumber", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(15)]
        public string CRNumber { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "CRExpiryDate", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Date")]
        [MaxLength(15)]
        public string CRExpiryDate { get; set; }

        [Display(Name = "Address", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(1000)]
        public string Address { get; set; }

        [Display(Name = "OverSeasAddress", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("TextArea")]
        [MaxLength(1000)]
        public string OverseasAddress { get; set; }

        [Display(Name = "ContactPerson", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(50)]
        public string ContactPerson { get; set; }

        [EmailAddress(ErrorMessageResourceName = "PleaseEnterValidEmail", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Email", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Email")]
        [MaxLength(80)]
        public string Email { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Mobile", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Number")]
        [MaxLength(12)]
        //[RegularExpression(@"^(009665|9665|\+9665|05|5)(5|0|3|6|4|9|1|8|7)([0-9]{7})$", ErrorMessageResourceName = "InvalidSaudiMobileNumber", ErrorMessageResourceType = typeof(Resources.Messages))]
        public string Mobile { get; set; }

        [Display(Name = "Phone", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("String")]
        [MaxLength(10)]
        public string Phone { get; set; }

        public int LedgerId { get; set; }

        [Display(Name = "VATNumber", ResourceType = typeof(Resources.Labels_Sales))]
        [MaxLength(15)]
        public string VATNumber { get; set; }

        [Display(Name = "SponsorName", ResourceType = typeof(Resources.Labels_Sales))]
        [MaxLength(15)]
        public string SponsorName { get; set; }

        [Display(Name = "Ledger", ResourceType = typeof(Resources.Labels_Sales))]
        [MaxLength(15)]
        public string LedgerName { get; set; }

        public decimal CreditLimit { get; set; }

        [Display(Name = "Discount", ResourceType = typeof(Resources.Labels_Sales))]
        [UIHint("Decimal")]
        public decimal Discount { get; set; }

        public int CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; }

        public string CRExpiryDateF { get; set; }

        public List<BOL.Admin.tAttachments> Attachments { get; set; }
        public string JSONAttachments { get; set; }

        [Display(Name = "State", ResourceType = typeof(Resources.Labels))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int StateId { get; set; }

        [Display(Name = "Country", ResourceType = typeof(Resources.Labels_Sales))]
        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [UIHint("Select1")]
        public int CountryId { get; set; }


        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string BankName { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IFSCCode", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string IFSCCode { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Branch", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(40)]
        public string Branch { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountHolderName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string AccountHolderName { get; set; }

        //[Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountNo", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public string AccountNo { get; set; }
    }

}
