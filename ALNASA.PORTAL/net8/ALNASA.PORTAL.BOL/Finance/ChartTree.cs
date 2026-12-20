using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class ChartTree
    {

        public int Id { get; set; }

        public string  Code { get; set; }

        public string Name { get; set; }

        public int ParentId { get; set; }

        public int Level { get; set; }

        public int Type { get; set; }

        public string AliasName { get; set; }
        
        public Boolean IsCostCenter { get; set; }

        public Boolean AccountSide { get; set; }

        public Boolean IsSystem { get; set; }
    }
}
