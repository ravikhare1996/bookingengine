using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tMenuPrivileges
    {
        public int ID { get; set; }
        public int MenuId { get; set; }
        public string Privilege { get; set; }
        public string PrivilegeEn { get; set; }
        public string PrivliegeAr { get; set; }
        public int Index { get; set; }
    }
}
