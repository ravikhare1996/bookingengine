using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Finance
{
    public class CostCenterTree
    {
        public int Type { get; set; }

        public int Level { get; set; }

        public int Id { get; set; }

        public string Name { get; set; }

        public int ParentId { get; set; }

        public Boolean IsSystem { get; set; }
    }
}
