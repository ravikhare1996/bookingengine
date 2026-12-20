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
    public class Representative
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Representative()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tRepresentatives", "RPID"));
        }

        public QueryResult Save(tRepresentatives country)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, country.RPID);
            int userId = 0;
            userId = country.UserId;

            queryResult = new DAL.Portal.Representative().Save(country);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Portal.Representative().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Portal.Representative().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.Representative().ChangeStatus(id, status);
        }

        public DataSet GetRepresentatives(int companyId, string language)
        {
            return new DAL.Portal.Representative().GetRepresentatives(companyId, language);
        }

        public DataSet GetRepresentativesByAgent(int agentId)
        {
            return new DAL.Portal.Representative().GetRepresentativesByAgent(agentId);
        }
    }
}
