using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.HR
{
    public class tEmployeeTitleInfo
    {
        public tEmployeeTitleInfo()
        {
            lang.setCulture();
        }
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public string TitleInfo1 { get; set; }
        public string TitleInfo2 { get; set; }
        public string TitleInfo3 { get; set; }
        public string TitleInfo4 { get; set; }
        public string TitleInfo5 { get; set; }
        public string EmployeeImage { get; set; }
    }
}
