using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class UserPrivileges
    {
        public int MenuId { get; set; }
        public string Action { get; set; }
        public string Permissions { get; set; }
        public int MenuGroup { get; set; }
    }
}
