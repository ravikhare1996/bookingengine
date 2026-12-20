using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Travel
{
    public class AirLine
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public AirLine()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tAirLines", "AirLineId"));
        }

        public QueryResult Save(tAirLines route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.AirLineId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Travel.AirLine().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.AirLine().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Travel.AirLine().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Travel.AirLine().ChangeStatus(id, status);
        }

        public DataSet GetAirLines(int companyId, string language)
        {
            return new DAL.Travel.AirLine().GetAirLines(companyId, language);
        }
    }
}
