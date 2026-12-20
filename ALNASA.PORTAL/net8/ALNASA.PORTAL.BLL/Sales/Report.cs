using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Sales
{
    public class Report
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Report()
        {
        }

        public DataSet GetStockSummary(int companyId, string language)
        {
            return new DAL.Sales.Report().GetStockSummary(companyId, language);
        }
    }
}
