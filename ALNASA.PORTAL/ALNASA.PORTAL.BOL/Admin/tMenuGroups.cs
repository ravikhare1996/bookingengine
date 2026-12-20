using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tMenuGroups
    {
        public int ID { get; set; }
        public string MenuGroupNameEn { get; set; }
        public string MenuGroupNameAr { get; set; }
        public string Icon { get; set; }
        public int ParentGroup { get; set; }
        public string HasSubMenu { get; set; }
    }
}
