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
    public class Country
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Country()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tCountries", "CountryId"));
        }

        public QueryResult Save(tCountries country)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, country.CountryId);
            int userId = 0;
            userId = country.UserId;

            queryResult = new DAL.Admin.Country().Save(country);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.Country().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.Country().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.Country().ChangeStatus(id, status);
        }

        public DataSet GetCountries(int companyId, string language)
        {
            return new DAL.Admin.Country().GetCountries(companyId, language);
        }
    }
}
