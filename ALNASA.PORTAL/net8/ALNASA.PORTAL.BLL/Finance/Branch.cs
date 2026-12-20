using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Finance
{
    public class Branch
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Branch()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tBranches", "BranchId"));
        }

        public QueryResult Save(tBranches branch)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, branch.BranchId);
            int userId = 0;
            if (branch.BranchId <= 0) userId = branch.CreatedBy; else userId = branch.ModifiedBy.Value;

            queryResult = new DAL.Finance.Branch().Save(branch);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Finance.Branch().GetDataById(Id);
        }
        public QueryResult Delete(int Id)
        {
            return new DAL.Finance.Branch().Delete(Id);
        }

        public DataSet GetBranchs(int companyId, string language)
        {
            return new DAL.Finance.Branch().GetBranchs(companyId, language);
        }
    }
}
