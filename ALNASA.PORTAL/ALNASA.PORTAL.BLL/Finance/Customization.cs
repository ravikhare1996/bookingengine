using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Finance
{
    public class Customization
    {
        public QueryResult GetCustomization(int companyId)
        {
            return new DAL.Finance.Customization().GetCustomization(companyId);
        }
        public QueryResult Save(tCustomization cust)
        {
            return new DAL.Finance.Customization().Save(cust);
        }

        public QueryResult GetNextFinancialYearDetails(int companyId)
        {
            return new DAL.Finance.Customization().GetNextFinancialYearDetails(companyId);
        }
        public QueryResult CreateNextFinacialYear(int companyId, int userId)
        {
            return new DAL.Finance.Customization().CreateNextFinacialYear(companyId, userId);
        }

    }
}
