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
    public class Supplier
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Supplier()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tSuppliers", "SupplierId"));
        }

        public QueryResult Save(tSuppliers Supplier)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, Supplier.SupplierId);
            int userId = 0;
            if (Supplier.SupplierId <= 0) userId = Supplier.CreatedBy; else userId = Supplier.ModifiedBy.Value;

            queryResult = new DAL.Sales.Supplier().Save(Supplier);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int customerId, int userId)
        {
            return new DAL.Sales.Supplier().SaveAttachments(attachments, customerId, userId);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.Supplier().GetDataById(Id);
        }

        public tSuppliers GetDataByLedgerId(int Id)
        {
            return new DAL.Sales.Supplier().GetDataByLedgerId(Id);
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Sales.Supplier().Delete(Id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Sales.Supplier().ChangeStatus(id, status);
        }

        public DataSet GetSuppliers(int companyId, string language)
        {
            return new DAL.Sales.Supplier().GetSuppliers(companyId, language);
        }
    }
}
