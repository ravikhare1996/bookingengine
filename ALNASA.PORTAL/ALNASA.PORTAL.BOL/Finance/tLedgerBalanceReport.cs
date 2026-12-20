using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;


namespace ALNASA.PORTAL.BOL.Finance
{
    public class tLedgerBalanceReport
    {
        public int SLNO { get; set; }
        public string LedgerName { get; set; }
        public int LedgerId { get; set; }
        public decimal OBDebit { get; set; }
        public decimal OBCredit { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal CBDebit { get; set; }
        public decimal CBCredit { get; set; }
        public int UserId { get; set; }
    }
}
