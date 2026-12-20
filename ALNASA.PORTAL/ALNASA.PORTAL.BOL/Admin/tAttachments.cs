using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tAttachments
    {
        public tAttachments()
        {
            lang.setCulture();
            New = false;
            Deleted = false;
        }

        public int AID { get; set; }
        public string Name { get; set; }
        public string FilePath { get; set; }
        public Boolean Deleted { get; set; }
        public Boolean New { get; set; }
    }
}
