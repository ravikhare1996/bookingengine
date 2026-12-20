using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tLedgerOpeningBalances
    {
        public int LedgerOBId { get; set; }
        public int CompanyId { get; set; }
        public int YearProcessId { get; set; }
        public string LedgerCode { get; set; }
        public decimal LOBOpeningBalance { get; set; }
        public string LOBOpeningBalanceType { get; set; }
    }
}
