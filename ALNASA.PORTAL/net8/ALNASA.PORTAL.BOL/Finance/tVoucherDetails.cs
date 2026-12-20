using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tVoucherDetails
    {
        public int voucherDetailId { get; set; }
        public int ledgerId { get; set; }
        public int branchId { get; set; }
        public int divisionId { get; set; }
        public string description { get; set; }
        public decimal amount { get; set; }
        public string TransactionType { get; set; }
        public string accountSide { get; set; }

        public int EmployeeId { get; set; }

        public int VehicleId { get; set; }

    }
}
