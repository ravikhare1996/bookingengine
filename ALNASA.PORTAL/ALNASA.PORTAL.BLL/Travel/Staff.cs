using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Travel
{
    public class Staff
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Staff()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tStaffs", "StaffId"));
        }

        public QueryResult Save(tStaffs route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.StaffId);
            int userId = 0;
            userId = route.UserId;

            queryResult = new DAL.Travel.Staff().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.Staff().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Travel.Staff().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Travel.Staff().ChangeStatus(id, status);
        }

        public DataSet GetStaffs(int companyId, string language)
        {
            return new DAL.Travel.Staff().GetStaffs(companyId, language);
        }
    }
}
