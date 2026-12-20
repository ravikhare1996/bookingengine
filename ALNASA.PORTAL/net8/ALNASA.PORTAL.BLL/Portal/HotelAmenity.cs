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
    public class HotelAmenity
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public HotelAmenity()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotelAmenitys", "HotelAmenityId"));
        }

        public QueryResult Save(tHotelAmenitys route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.HotelAmenityId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.HotelAmenity().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.HotelAmenity().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.HotelAmenity().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.HotelAmenity().ChangeStatus(id, status);
        }

        public DataSet GetHotelAmenitys(int companyId, string language)
        {
            return new DAL.Portal.HotelAmenity().GetHotelAmenitys(companyId, language);
        }
    }
}
