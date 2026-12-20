using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class VoucherPosting
    {
        public VoucherPosting()
        {
            lang.setCulture();
        }

        [Required(ErrorMessageResourceName = "PleaseSelectOption", ErrorMessageResourceType = typeof(Resources.Messages))]
        [Display(Name = "VoucherType", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("Select2")]
        public string VoucherType { get; set; }

        [Display(Name = "VoucherFromDate", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("date")]
        [MaxLength(20)]
        public string VoucherFromDate { get; set; }

        [Display(Name = "VoucherToDate", ResourceType = typeof(Resources.Labels_Finance))]
        [UIHint("date")]
        [MaxLength(20)]
        public string VoucherToDate { get; set; }


        public string JSONVouchers { get; set; }

        public List<tVoucherMasters> Vouchers { get; set; }
    }
}
