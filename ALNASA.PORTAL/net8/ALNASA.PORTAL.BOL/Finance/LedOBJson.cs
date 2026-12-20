using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class LedOBJson
    {
        public string LedgerOBId { get; set; }

        public string ledgerId { get; set; }

        public string ledgerName { get; set; }
        public string groupName { get; set; }

        public string accountTypeCode { get; set; }

        public string accountTypeText { get; set; }

        public string amount { get; set; }

        public  List<LedBranchesJSON> branches { get; set; }

    }

    public class LedBranchesJSON
    {
        public string branchId { get; set; }
        public string branchName { get; set; }
        public string amount { get; set; }
    }
}
