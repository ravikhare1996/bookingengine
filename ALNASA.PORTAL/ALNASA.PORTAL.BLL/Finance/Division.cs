using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.BLL.Finance
{
    public class Division
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Division()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tDivisions", "DivisionId"));
        }

        public QueryResult Save(tDivisions branch)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, branch.DivisionId);
            int userId = 0;
            if (branch.DivisionId <= 0) userId = branch.CreatedBy; else userId = branch.ModifiedBy.Value;

            queryResult = new DAL.Finance.Division().Save(branch);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            return new DAL.Finance.Division().GetDataForGrid(gridParram);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Finance.Division().GetDataById(Id);
        }
        public QueryResult Delete(int Id)
        {
            Id = Id - ALNASA.PORTAL.Common.Settings.contantNumber;
            return new DAL.Finance.Division().Delete(Id);
        }
    }
}
