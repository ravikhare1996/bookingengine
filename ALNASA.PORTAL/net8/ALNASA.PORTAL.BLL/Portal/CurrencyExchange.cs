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
    public class CurrencyExchange
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public CurrencyExchange()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tCurrencyExchanges", "CEID"));
        }

        public QueryResult Save(tCurrencyExchanges currencyExchange)
        {
            QueryResult queryResult = new DAL.Portal.CurrencyExchange().Save(currencyExchange);
            
            return queryResult;
        }

        public QueryResult Update(int ceid, decimal exchangeRate, int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, ceid);

            queryResult = new DAL.Portal.CurrencyExchange().Update(ceid, exchangeRate, userId);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, ceid);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }
        
    }
}
