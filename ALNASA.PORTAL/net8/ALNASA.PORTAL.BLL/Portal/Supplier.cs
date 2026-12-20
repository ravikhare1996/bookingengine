using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Portal
{
    public class Supplier
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Supplier()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tSuppliers", "SupplierId"));
        }

        public QueryResult Save(tSuppliers agent)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, agent.SupplierId);
            int userId = 0;
            if (agent.SupplierId <= 0) userId = agent.UserId; else userId = agent.UserId;

            queryResult = new DAL.Portal.Supplier().Save(agent);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int SupplierId, int userId)
        {
            return  new DAL.Portal.Supplier().SaveAttachments(attachments, SupplierId, userId); 
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Portal.Supplier().GetDataById(Id);
        }

        public tSuppliers GetDataByLedgerId(int Id)
        {
            return new DAL.Portal.Supplier().GetDataByLedgerId(Id);
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Portal.Supplier().Delete(Id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.Supplier().ChangeStatus(id, status);
        }

        public DataSet GetSuppliers(int companyId, string language)
        {
            return new DAL.Portal.Supplier().GetSuppliers(companyId, language);
        }
    }
}
