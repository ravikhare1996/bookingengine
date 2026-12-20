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
    public class Ledger
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Ledger()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tLedgers", "LedgerId"));
        }

        public QueryResult SaveLedger(tLedgers ledger)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, ledger.LedgerId);
            int userId = 0;
            if (ledger.LedgerId <= 0) userId = ledger.CreatedBy.Value; else userId = ledger.ModifiedBy.Value;

            queryResult = new DAL.Finance.Ledger().SaveLedger(ledger);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            Id = Id - ALNASA.PORTAL.Common.Settings.contantNumber;
            return new DAL.Finance.Ledger().Delete(Id);
        }
    }
}
