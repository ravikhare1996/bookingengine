using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeSalaryDetails
    {
        public tEmployeeSalaryDetails() {
            this.New = false;
            this.Deleted = false;
            SalaryType = "";
        }
        public Int64 SLNO { get; set; }

        public int ESDID { get; set; }

        public int SalaryTypeId { get; set; }

        public string SalaryType { get; set; }

        public decimal Amount { get; set; }

        public bool New { get; set; }

        public bool Deleted { get; set; }
    }
}
