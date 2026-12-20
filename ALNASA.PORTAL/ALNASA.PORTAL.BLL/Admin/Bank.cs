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
    public class Bank
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Bank()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tBanks", "BankId"));
        }

        public QueryResult Save(tBanks country)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, country.BankId);
            int userId = 0;
            userId = country.UserId;

            queryResult = new DAL.Admin.Bank().Save(country);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.Bank().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.Bank().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.Bank().ChangeStatus(id, status);
        }

        public DataSet GetBanks(int companyId, string language)
        {
            return new DAL.Admin.Bank().GetBanks(companyId, language);
        }
    }
}
