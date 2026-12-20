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
    public class Customer
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Customer()
        {
            tables.Add(new BOL.Admin.Table("Sales", "tCustomers", "CustomerId"));
        }

        public QueryResult Save(tCustomers Customer)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, Customer.CustomerId);
            int userId = 0;
            if (Customer.CustomerId <= 0) userId = Customer.CreatedBy; else userId = Customer.ModifiedBy.Value;

            queryResult = new DAL.Sales.Customer().Save(Customer);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int customerId, int userId)
        {
            return  new DAL.Sales.Customer().SaveAttachments(attachments, customerId, userId); 
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Sales.Customer().GetDataById(Id);
        }

        public tCustomers GetDataByLedgerId(int Id)
        {
            return new DAL.Sales.Customer().GetDataByLedgerId(Id);
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Sales.Customer().Delete(Id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Sales.Customer().ChangeStatus(id, status);
        }

        public DataSet GetCustomers(int companyId, string language)
        {
            return new DAL.Sales.Customer().GetCustomers(companyId, language);
        }

        public QueryResult CheckCustomerCreditLimit(int customerId, decimal total)
        {
            return new DAL.Sales.Customer().CheckCustomerCreditLimit(customerId, total);
        }
    }
}
