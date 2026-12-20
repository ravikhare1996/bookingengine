using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class tChartBalances
    {
        public tChartBalances()
        {
            lang.setCulture();
            isLedger = false;
        }
        public int OrderId { get; set; }
        public int CompanyId { get; set; }
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int ParentId { get; set; }
        public decimal OBDebit { get; set; }
        public decimal OBCredit { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal CBDebit { get; set; }
        public decimal CBCredit { get; set; }
        public int ChartLevel { get; set; }
        public bool isLedger { get; set; }

    }
}
