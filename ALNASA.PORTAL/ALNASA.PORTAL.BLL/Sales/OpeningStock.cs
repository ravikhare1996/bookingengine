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
    public class OpeningStock
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public OpeningStock()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tItemsOpeningStock", "IOSID"));
        }

        public QueryResult GetItemOpeningStock(int companyId,string language)
        {
            return new DAL.Sales.OpeningStock().GetItemOpeningStock(companyId, language);
        }
        public QueryResult SaveItemOpeningStock(List<tItemsOpeningStock> openingStocks)
        {
            QueryResult queryResult = new QueryResult();
            String sqlQuery = "Select A.* from Sales.tItemsOpeningStock as A with(nolock) where CompanyId = " + (openingStocks.Count > 0 ? openingStocks[0].CompanyId : 0);
            DataSet oDsOld = new DAL.Admin.Account().ExecuteSql(sqlQuery);
            int userId = openingStocks.Count > 0 ? openingStocks[0].UserId : 0;

            queryResult = new DAL.Sales.OpeningStock().SaveItemOpeningStock(openingStocks);

            DataSet oDsNew = new DAL.Admin.Account().ExecuteSql(sqlQuery);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }
    }
}
