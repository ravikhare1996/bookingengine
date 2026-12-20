using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tVoucherTemplates
    {
        public tVoucherTemplates()
        {
            lang.setCulture();
            FromToLedgerDetails = "[]";
            VTID = 0;
            Post = false;
        }

        public int VTID { get; set; }

        public int CompanyId { get; set; }

        public string CMPCompanyName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "TemplateName", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("String")]
        [StringLength(35, MinimumLength = 3, ErrorMessageResourceName = "MinLengthChar3", ErrorMessageResourceType = typeof(Resources.Messages))]
        public string TemplateName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("TextArea")]
        [MaxLength(200)]
        public string Description { get; set; }

        public int CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public string ModifiedDate { get; set; }

        public string FromToLedgerDetails { get; set; }

        public List<tVoucherTemplateDetails> VoucherDetails { get; set; }

        public bool Post { get; set; }

        public string VoucherDate { get; set; }
    }
}
