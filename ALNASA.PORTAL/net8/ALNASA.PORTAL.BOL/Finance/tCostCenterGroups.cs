using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;



namespace ALNASA.PORTAL.BOL.Finance
{
    public partial class tCostCenterGroups
    {
        public tCostCenterGroups()
        {
            lang.setCulture();
        }
        public int CCGroupId { get; set; }
        public int CompanyID { get; set; }
        public string CCGroupName { get; set; }
        public int ParentID { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public Boolean IsSystem { get; set; }
    }
}
