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
    public class PurchaseInvoice
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public PurchaseInvoice()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tPurchaseInvoices", "PurchaseInvoiceId"));
            tables.Add(new BOL.Admin.Table("Sales", "tPurchaseInvoiceDetails", "PIDID"));
        }

        public QueryResult Save(tPurchaseInvoices purchaseInvoice)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, purchaseInvoice.PurchaseInvoiceId);
            int userId = 0;
            if (purchaseInvoice.PurchaseInvoiceId <= 0) userId = purchaseInvoice.CreatedBy; else userId = purchaseInvoice.ModifiedBy.Value;

            queryResult = new DAL.Sales.PurchaseInvoice().Save(purchaseInvoice);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int purchaseInvoiceId, int userId)
        {
            return new DAL.Sales.PurchaseInvoice().SaveAttachments(attachments, purchaseInvoiceId, userId);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.PurchaseInvoice().GetDataById(Id);
        }
        public DataSet GetPurchaseInvoices(int companyId, string language)
        {
            return new DAL.Sales.PurchaseInvoice().GetPurchaseInvoices(companyId, language);
        }

        public QueryResult ChangeStatus(int purchaseInvoiceId, int statudid)
        {
            return new DAL.Sales.PurchaseInvoice().ChangeStatus(purchaseInvoiceId, statudid);
        }
    }
}
