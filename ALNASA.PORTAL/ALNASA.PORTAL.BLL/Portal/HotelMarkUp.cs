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
    public class HotelMarkUp
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public HotelMarkUp()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tHotelMarkUps", "HMID"));
        }

        public QueryResult Save(tHotelMarkUps HotelMarkup)
        {
            QueryResult queryResult = new DAL.Portal.HotelMarkUp().Save(HotelMarkup);

            
            return queryResult;
        }

        public QueryResult Update(int hmid, decimal markUpValue, int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, hmid);

            queryResult = new DAL.Portal.HotelMarkUp().Update(hmid, markUpValue, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, hmid);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Portal.HotelMarkUp().Delete(Id);
        }
        
    }
}
