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
    public class tLedgerReport
    {
        public int SLNO { get; set; }
        public string VoucherNo { get; set; }
        public string LedgerName { get; set; }
        public int LedgerId { get; set; }
        public string VoucherDate { get; set; }
        public decimal OB { get; set; }
        public string OBType { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal CB { get; set; }
        public string CBType { get; set; }
        public int VoucherId { get; set; }
        public string Description { get; set; }
        public int UserId { get; set; }
    }
}
