using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tVoucherCostCentres
    {
        public int VoucherCCId { get; set; }
        public int VoucherDetailID { get; set; }
        public int LedgerId { get; set; }
        public int CostCentreId { get; set; }
        public decimal VCCDebit { get; set; }
        public decimal VCCCredit { get; set; }
    }
}
