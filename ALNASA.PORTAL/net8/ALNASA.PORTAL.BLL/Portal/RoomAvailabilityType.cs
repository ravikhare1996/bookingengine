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
    public class RoomAvailabilityType
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public RoomAvailabilityType()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tRoomAvailabilityTypes", "RoomAvailabilityTypeId"));
        }

        public QueryResult Save(tRoomAvailabilityTypes route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.RoomAvailabilityTypeId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.RoomAvailabilityType().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.RoomAvailabilityType().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.RoomAvailabilityType().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.RoomAvailabilityType().ChangeStatus(id, status);
        }

        public DataSet GetRoomAvailabilityTypes(int companyId, string language)
        {
            return new DAL.Portal.RoomAvailabilityType().GetRoomAvailabilityTypes(companyId, language);
        }
    }
}
