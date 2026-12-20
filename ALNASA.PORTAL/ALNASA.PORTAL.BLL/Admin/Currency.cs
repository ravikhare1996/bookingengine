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
    public class Currency
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Currency()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tCurrencies", "CurrencyId"));
        }

        public QueryResult Save(tCurrencies Currency)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, Currency.CurrencyId);
            int userId = 0;
            userId = Currency.UserId;

            queryResult = new DAL.Admin.Currency().Save(Currency);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.Currency().GetDataById(id);
        }

        public QueryResult Delete(int id)
        {
            return new DAL.Admin.Currency().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.Currency().ChangeStatus(id, status);
        }

        public DataSet GetCurrencies(int companyId, string language)
        {
            return new DAL.Admin.Currency().GetCurrencies(companyId, language);
        }
    }
}
