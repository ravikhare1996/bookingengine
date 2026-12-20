using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeBankDetails
    {
        public tEmployeeBankDetails()
        {
            BankName = "";
            IFSCCode = "";
            Branch = "";
            AccountHolderName = "";
            AccountNo = "";
        }
        public int EBDID { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "BankName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string BankName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "IFSCCode", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string IFSCCode { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "Branch", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(40)]
        public string Branch { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountHolderName", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("string")]
        [MaxLength(50)]
        public string AccountHolderName { get; set; }

        [Required(ErrorMessageResourceName = "PleaseEnterValue", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "AccountNo", ResourceType = typeof(Resources.Labels_HR))]
        [UIHint("Number")]
        public string AccountNo { get; set; }

        public int UserId { get; set; }

        

    }
}
