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
    public class Hotel
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Hotel()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotels", "HotelId"));
        }

        public QueryResult Save(tHotels route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.HotelId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.Hotel().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Update(int hotelId, string thumbImage, string hotelImage)
        {
            return new DAL.Portal.Hotel().Update(hotelId, thumbImage, hotelImage);
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.Hotel().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.Hotel().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.Hotel().ChangeStatus(id, status);
        }

        public DataSet GetHotels(int companyId, string language)
        {
            return new DAL.Portal.Hotel().GetHotels(companyId, language);
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int hotelId, int userId)
        {
            return new DAL.Portal.Hotel().SaveAttachments(attachments, hotelId, userId);
        }

    }
}
