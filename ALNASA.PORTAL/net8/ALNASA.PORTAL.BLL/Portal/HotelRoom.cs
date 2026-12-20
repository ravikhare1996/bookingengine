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
    public class HotelRoom
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public HotelRoom()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotelRooms", "HotelRoomId"));
        }

        public QueryResult Save(tHotelRooms route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.HotelRoomId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.HotelRoom().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.HotelRoom().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.HotelRoom().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.HotelRoom().ChangeStatus(id, status);
        }

        public DataSet GetHotelRooms(int companyId, string language)
        {
            return new DAL.Portal.HotelRoom().GetHotelRooms(companyId, language);
        }
    }
}
