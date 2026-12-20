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
    public class RoomDetail
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public RoomDetail()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tRoomDetails", "RoomDetailId"));
        }

        public QueryResult Save(tRoomDetails route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.RoomDetailId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.RoomDetail().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Update(int roomDetailId,string imagePath)
        {
            return new DAL.Portal.RoomDetail().Update(roomDetailId,imagePath);
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.RoomDetail().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.RoomDetail().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.RoomDetail().ChangeStatus(id, status);
        }

        public DataSet GetRoomDetails(int companyId, string language)
        {
            return new DAL.Portal.RoomDetail().GetRoomDetails(companyId, language);
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int roomDetailId, int userId)
        {
            return new DAL.Portal.RoomDetail().SaveAttachments(attachments, roomDetailId, userId);
        }
    }
}
