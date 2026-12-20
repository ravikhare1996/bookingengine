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
    public class City
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public City()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tCities", "CityId"));
        }

        public QueryResult Save(tCities city)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, city.CityId);
            int userId = 0;
            userId = city.UserId;

            queryResult = new DAL.Admin.City().Save(city);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.City().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.City().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.City().ChangeStatus(id, status);
        }

        public DataSet GetCities(int companyId, string language)
        {
            return new DAL.Admin.City().GetCities(companyId, language);
        }
    }
}
