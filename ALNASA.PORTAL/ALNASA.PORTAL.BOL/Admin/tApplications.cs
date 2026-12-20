using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Admin
{
    public class tApplications
    {
        public int ApplicationId { get; set; }
        public string ApplicationNameEn { get; set; }
        public string ApplicationNameAr { get; set; }
        public int CompanyId { get; set; }
        public string Icon { get; set; }
    }
}
