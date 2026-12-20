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
    public class AgentMarkUp
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public AgentMarkUp()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tAgentFlightMarkUps", "AFMID"));
        }

        public QueryResult SaveFlightMarKUp(tAgentFlightMarkUps flightMarkup)
        {
            QueryResult queryResult = new DAL.Portal.AgentMarkUp().SaveFlightMarKUp(flightMarkup);

            
            return queryResult;
        }

        public QueryResult UpdateFlightMarKUp(int afmid, decimal markUpValue, int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, afmid);

            queryResult = new DAL.Portal.AgentMarkUp().UpdateFlightMarKUp(afmid, markUpValue, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, afmid);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Portal.AgentMarkUp().Delete(Id);
        }

        public QueryResult GetHotelMarkUpById(int id)
        {
            return new DAL.Portal.AgentMarkUp().GetHotelMarkUpById(id);
        }

        public QueryResult SaveHotelMarkUp(tAgentHotelMarkUps markup)
        {
            QueryResult queryResult = new DAL.Portal.AgentMarkUp().SaveHotelMarkUp(markup);


            return queryResult;
        }
    }
}
