using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tCostCentres
    {
        public tCostCentres()
        {
            lang.setCulture();
        }
        public int CostCentreId { get; set; }
        public int CompanyId { get; set; }
        public string COCCostCentreName { get; set; }
        public string COCDescription { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsActive { get; set; }
    }
}
