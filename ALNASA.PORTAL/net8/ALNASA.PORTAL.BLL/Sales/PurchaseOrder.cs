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
    public class PurchaseOrder
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public PurchaseOrder()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tPurchaseOrders", "PurchaseOrderId"));
            tables.Add(new BOL.Admin.Table("Sales", "tPurchaseOrderDetails", "PODID"));
        }

        public QueryResult Save(tPurchaseOrders purchaseOrder)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, purchaseOrder.PurchaseOrderId);
            int userId = 0;
            if (purchaseOrder.PurchaseOrderId <= 0) userId = purchaseOrder.CreatedBy; else userId = purchaseOrder.ModifiedBy.Value;

            queryResult = new DAL.Sales.PurchaseOrder().Save(purchaseOrder);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int purchaseOrderId, int userId)
        {
            return new DAL.Sales.PurchaseOrder().SaveAttachments(attachments, purchaseOrderId, userId);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.PurchaseOrder().GetDataById(Id);
        }

        public DataSet GetPurchaseOrders(int companyId, string language)
        {
            return new DAL.Sales.PurchaseOrder().GetPurchaseOrders(companyId, language);
        }

    }
}
