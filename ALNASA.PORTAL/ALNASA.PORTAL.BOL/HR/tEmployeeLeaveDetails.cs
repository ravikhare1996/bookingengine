using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeLeaveDetails
    {
        public tEmployeeLeaveDetails() {
            this.New = false;
            this.Deleted = false;
            this.LeaveType = "";
        }
        public Int64 SLNO { get; set; }

        public int ESDID { get; set; }

        public int LeaveTypeId { get; set; }

        public string LeaveType { get; set; }

        public int Days { get; set; }

        public bool New { get; set; }

        public bool Deleted { get; set; }
    }
}
