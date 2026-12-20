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
    public class tDayBook
    {
        public Int64 SLNO { get; set; }
        public string LedgerName { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherType { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string VoucherDate { get; set; }
    }
}
