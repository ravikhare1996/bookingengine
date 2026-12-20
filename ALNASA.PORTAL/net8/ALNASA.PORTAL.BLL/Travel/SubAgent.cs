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
    public class SubAgent
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public SubAgent()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tSubAgents", "SubAgentId"));
        }

        public QueryResult Save(tSubAgents SubAgent)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, SubAgent.SubAgentId);
            int userId = 0;
            if (SubAgent.SubAgentId <= 0) userId = SubAgent.CreatedBy; else userId = SubAgent.ModifiedBy.Value;

            queryResult = new DAL.Travel.SubAgent().Save(SubAgent);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int customerId, int userId)
        {
            return  new DAL.Travel.SubAgent().SaveAttachments(attachments, customerId, userId); 
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Travel.SubAgent().GetDataById(Id);
        }

        public tSubAgents GetDataByLedgerId(int Id)
        {
            return new DAL.Travel.SubAgent().GetDataByLedgerId(Id);
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Travel.SubAgent().Delete(Id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Travel.SubAgent().ChangeStatus(id, status);
        }

        public DataSet GetSubAgents(int companyId, string language)
        {
            return new DAL.Travel.SubAgent().GetSubAgents(companyId, language);
        }

        public QueryResult CheckSubAgentCreditLimit(int customerId, decimal total)
        {
            return new DAL.Travel.SubAgent().CheckSubAgentCreditLimit(customerId, total);
        }
    }
}
