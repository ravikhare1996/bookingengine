using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tMenus
    {
        public int MenuId { get; set; }
        public int ApplicationId { get; set; }
        public int MenuIndex { get; set; }
        public string MenuNameEn { get; set; }
        public string MenuNameAr { get; set; }
        public int ParentId { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Icon { get; set; }

        public int MenuGroup { get; set; }
    }
}
