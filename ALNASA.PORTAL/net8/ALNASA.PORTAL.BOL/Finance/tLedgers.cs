using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tLedgers
    {
        public tLedgers()
        {
            LedgerId = 0;
        }
        public int LedgerId { get; set; }
        public string LedgerCode { get; set; }
        public string LEDLedgerName { get; set; }
        public string LEDLedgerAlias { get; set; }
        public int ChartId { get; set; }
        public int CompanyID { get; set; }
        public int FinYearID { get; set; }
        public decimal LEDOpeningBalance { get; set; }
        public string LEDOpeningBalanceType { get; set; }
        public decimal LEDClosingBalance { get; set; }
        public string LEDClosingBalanceType { get; set; }
        public Nullable<System.DateTime> LEDLedgerDate { get; set; }
        public bool LEDCostCentreApplied { get; set; }
        public bool LEDAccountSide { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
    
        public virtual tChartOfAccounts tChartOfAccount { get; set; }
        //public virtual tCompanys tCompany { get; set; }

        public Boolean IsSystem { get; set; }
    }
}
