using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    
    public partial class tBranchOpeningBalances
    {
        public int BranchOBId { get; set; }
        public int BranchId { get; set; }
        public int CompanyId { get; set; }
        public int YearProcessId { get; set; }
        public string LedgerCode { get; set; }
        public decimal BOBOpeningBalance { get; set; }
        public string BOBOpeningBalanceType { get; set; }
    }
}
