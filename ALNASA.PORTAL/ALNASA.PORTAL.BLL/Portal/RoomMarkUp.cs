using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Portal
{
    public class RoomMarkUp
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public RoomMarkUp()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tRoomMarkUps", "RoomMarkUpId"));
        }

        public QueryResult Save(tRoomMarkUps route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.RoomMarkUpId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.RoomMarkUp().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.RoomMarkUp().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.RoomMarkUp().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.RoomMarkUp().ChangeStatus(id, status);
        }

        public DataSet GetRoomMarkUps(int companyId, string language)
        {
            return new DAL.Portal.RoomMarkUp().GetRoomMarkUps(companyId, language);
        }
    }
}
