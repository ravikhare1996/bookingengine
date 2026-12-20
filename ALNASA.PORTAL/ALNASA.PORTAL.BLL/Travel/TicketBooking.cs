using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Travel
{
    public class TicketBooking
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public TicketBooking()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tTicketBookings", "TBID"));

        }

        public QueryResult Save(tTicketBookings route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.TBID);
            int userId = 0;
            userId = route.CreatedBy;

            queryResult = new DAL.Travel.TicketBooking().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.TicketBooking().GetDataById(id);
        }

        public DataSet GetTicketBookings(int companyId, string language)
        {
            return new DAL.Travel.TicketBooking().GetTicketBookings(companyId, language);
        }

    }
}
