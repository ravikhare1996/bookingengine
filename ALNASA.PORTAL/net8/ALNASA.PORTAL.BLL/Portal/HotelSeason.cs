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
    public class HotelSeason
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public HotelSeason()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotelSeasons", "HotelSeasonId"));
        }

        public QueryResult Save(tHotelSeasons route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.HotelSeasonId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.HotelSeason().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.HotelSeason().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.HotelSeason().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.HotelSeason().ChangeStatus(id, status);
        }

        public DataSet GetHotelSeasons(int companyId, string language)
        {
            return new DAL.Portal.HotelSeason().GetHotelSeasons(companyId, language);
        }
    }
}
