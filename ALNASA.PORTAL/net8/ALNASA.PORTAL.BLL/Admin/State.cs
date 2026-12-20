using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class State
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public State()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tStates", "StateId"));
        }

        public QueryResult Save(tStates State)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, State.StateId);
            int userId = 0;
            userId = State.UserId;

            queryResult = new DAL.Admin.State().Save(State);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.State().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.State().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.State().ChangeStatus(id, status);
        }

        public DataSet GetStates(int companyId, string language)
        {
            return new DAL.Admin.State().GetStates(companyId, language);
        }
    }
}
