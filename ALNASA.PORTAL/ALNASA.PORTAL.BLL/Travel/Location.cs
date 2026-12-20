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
    public class Location
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Location()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tLocations", "LocationId"));
        }

        public QueryResult Save(tLocations route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.LocationId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Travel.Location().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.Location().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Travel.Location().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Travel.Location().ChangeStatus(id, status);
        }

        public DataSet GetLocations(int companyId, string language)
        {
            return new DAL.Travel.Location().GetLocations(companyId, language);
        }
    }
}
