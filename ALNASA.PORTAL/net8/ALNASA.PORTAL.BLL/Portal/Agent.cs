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
    public class Agent
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Agent()
        {
            tables.Add(new BOL.Admin.Table("Portal", "tAgents", "AgentId"));
        }

        public QueryResult Save(tAgents agent)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, agent.AgentId);
            int userId = 0;
            if (agent.AgentId <= 0) userId = agent.UserId; else userId = agent.UserId;

            queryResult = new DAL.Portal.Agent().Save(agent);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int AgentId, int userId)
        {
            return  new DAL.Portal.Agent().SaveAttachments(attachments, AgentId, userId); 
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Portal.Agent().GetDataById(Id);
        }

        public tAgents GetDataByLedgerId(int Id)
        {
            return new DAL.Portal.Agent().GetDataByLedgerId(Id);
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Portal.Agent().Delete(Id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Portal.Agent().ChangeStatus(id, status);
        }

        public DataSet GetAgents(int companyId, string language)
        {
            return new DAL.Portal.Agent().GetAgents(companyId, language);
        }

        public QueryResult SaveDebitCredits(tAgentDebitCredits agent)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().SaveDebitCredits(agent);
            return queryResult;
        }

        public QueryResult SaveCreditRequest(tAgentCreditRequests agent)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().SaveCreditRequest(agent);
            return queryResult;
        }

        public QueryResult UpdateCreditRequest(int crid, int statusId,string rejectionRemarks, int userId)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().UpdateCreditRequest(crid, statusId, rejectionRemarks, userId);
            return queryResult;
        }

        public QueryResult GetCreditRequest(int crid)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().GetCreditRequest(crid);
            return queryResult;
        }

        public QueryResult SaveCashRequest(tAgentCashRequests agent)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().SaveCashRequest(agent);
            return queryResult;
        }

        public QueryResult UpdateCashRequest(int crid, int statusId,string rejectionRemarks, int userId)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().UpdateCashRequest(crid, statusId, rejectionRemarks, userId);
            return queryResult;
        }

        public QueryResult GetCashRequest(int crid)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().GetCashRequest(crid);
            return queryResult;
        }

        public QueryResult UpdateAgentRegistration(int agentId, int statusId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            queryResult = new DAL.Portal.Agent().UpdateAgentRegistration(agentId, statusId, userId);
            return queryResult;
        }

        public DataTable GetAgentBalance(int agentId)
        {
            return new DAL.Portal.Agent().GetAgentBalance(agentId);
        }
    }
} 
