using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tFinancialYear
    {
        public int FinYearID { get; set; }
        public int CompanyID { get; set; }
        public String StartDate { get; set; }
        public String EndDate { get; set; }
        public String icon { get; set; }
        public bool IsClosed { get; set; }
        public String IsCloseTxt { get; set; }

        public string CurrentFinDisabled { get; set; }
        public Nullable<bool> Status { get; set; }
        public Nullable<bool> Archived { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }

        public virtual tCompanys tCompany { get; set; }
    }
}
