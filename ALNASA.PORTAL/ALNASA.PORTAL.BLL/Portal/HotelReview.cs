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
    public class HotelReview
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public HotelReview()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotelReviews", "HotelReviewId"));
        }

        public QueryResult Save(tHotelReviews route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.HotelReviewId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Portal.HotelReview().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.HotelReview().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.HotelReview().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.HotelReview().ChangeStatus(id, status);
        }

        public DataSet GetHotelReviews(int companyId, string language)
        {
            return new DAL.Portal.HotelReview().GetHotelReviews(companyId, language);
        }
    }
}
