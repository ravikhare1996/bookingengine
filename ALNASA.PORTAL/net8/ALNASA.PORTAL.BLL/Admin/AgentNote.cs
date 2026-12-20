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
    public class TermsAndCondition
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public TermsAndCondition()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tTermsAndConditions", "TACID"));
        }

        public QueryResult Save(tTermsAndConditions route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.TACID);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Admin.TermsAndCondition().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.TermsAndCondition().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.TermsAndCondition().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.TermsAndCondition().ChangeStatus(id, status);
        }

        public DataSet GetTermsAndConditions(int companyId, string language)
        {
            return new DAL.Admin.TermsAndCondition().GetTermsAndConditions(companyId, language);
        }
    }
}
