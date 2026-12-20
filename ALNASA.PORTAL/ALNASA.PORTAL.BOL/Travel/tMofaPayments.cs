using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class tMofaPayments
    {
        public tMofaPayments()
        {
            lang.setCulture();
        }
        public int MPID { get; set; }
        public int MGEID { get; set; }
        public int TypeId { get; set; }
        public int MethodId { get; set; }
        public string PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
    }
}
