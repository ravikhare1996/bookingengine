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
    public class FlightMarkUp
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public FlightMarkUp()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tFlightMarkUps", "FMID"));
        }

        public QueryResult Save(tFlightMarkUps flightMarkup)
        {
            QueryResult queryResult = new DAL.Portal.FlightMarkUp().Save(flightMarkup);

            
            return queryResult;
        }

        public QueryResult Update(int fmid, decimal markUpValue, int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, fmid);

            queryResult = new DAL.Portal.FlightMarkUp().Update(fmid, markUpValue, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, fmid);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Portal.FlightMarkUp().Delete(Id);
        }
        
    }
}
