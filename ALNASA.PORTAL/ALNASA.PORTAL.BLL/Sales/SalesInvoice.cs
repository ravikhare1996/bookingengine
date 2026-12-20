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
    public class SalesInvoice
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public SalesInvoice()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tSalesInvoices", "SalesInvoiceId"));
            tables.Add(new BOL.Admin.Table("Sales", "tSalesInvoiceDetails", "SIDID"));
        }

        public QueryResult Save(tSalesInvoices salesInvoice)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, salesInvoice.SalesInvoiceId);
            int userId = 0;
            if (salesInvoice.SalesInvoiceId <= 0) userId = salesInvoice.CreatedBy; else userId = salesInvoice.ModifiedBy.Value;

            queryResult = new DAL.Sales.SalesInvoice().Save(salesInvoice);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int salesInvoiceId, int userId)
        {
            return new DAL.Sales.SalesInvoice().SaveAttachments(attachments, salesInvoiceId, userId);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.SalesInvoice().GetDataById(Id);
        }

        public DataSet GetSalesInvoices(int companyId, string language)
        {
            return new DAL.Sales.SalesInvoice().GetSalesInvoices(companyId, language);
        }

        public QueryResult ChangeStatus(int salesInvoiceId, int statudid)
        {
            return new DAL.Sales.SalesInvoice().ChangeStatus(salesInvoiceId, statudid);
        }
    }
}
