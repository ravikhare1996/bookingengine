using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Sales
{
    public class Unit
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Unit()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tUnits", "UnitId"));
        }

        public QueryResult Save(tUnits unit)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, unit.UnitId);
            int userId = 0;
            if (unit.UnitId <= 0) userId = unit.CreatedBy; else userId = unit.ModifiedBy.Value;

            queryResult = new DAL.Sales.Unit().Save(unit);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Sales.Unit().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Sales.Unit().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Sales.Unit().ChangeStatus(id, status);
        }

        public DataSet GetUnits(int companyId, string language)
        {
            return new DAL.Sales.Unit().GetUnits(companyId, language);
        }
    }
}
