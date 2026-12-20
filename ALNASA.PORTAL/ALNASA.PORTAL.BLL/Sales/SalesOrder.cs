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
    public class SalesOrder
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public SalesOrder()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tSalesOrders", "SalesOrderId"));
            tables.Add(new BOL.Admin.Table("Sales", "tSalesOrderDetails", "SODID"));
        }

        public QueryResult Save(tSalesOrders salesOrder)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, salesOrder.SalesOrderId);
            int userId = 0;
            if (salesOrder.SalesOrderId <= 0) userId = salesOrder.CreatedBy; else userId = salesOrder.ModifiedBy.Value;

            queryResult = new DAL.Sales.SalesOrder().Save(salesOrder);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int salesOrderId, int userId)
        {
            return new DAL.Sales.SalesOrder().SaveAttachments(attachments, salesOrderId, userId);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.SalesOrder().GetDataById(Id);
        }
        public DataSet GetSalesOrders(int companyId, string language)
        {
            return new DAL.Sales.SalesOrder().GetSalesOrders(companyId, language);
        }
    }
}
