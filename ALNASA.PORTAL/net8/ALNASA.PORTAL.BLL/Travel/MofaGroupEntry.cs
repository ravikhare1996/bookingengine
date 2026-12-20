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
    public class MofaGroupEntry
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public MofaGroupEntry()
        {
            tables.Add(new BOL.Admin.Table("Travel", "tMofaGroupEntrys", "MGEID"));
        }

        public QueryResult Save(tMofaGroupEntrys route)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, route.MGEID);
            int userId = 0;
            userId = route.CreatedBy;

            queryResult = new DAL.Travel.MofaGroupEntry().Save(route);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Travel.MofaGroupEntry().GetDataById(id);
        }

        public DataSet GetMofaGroupEntrys(int companyId, string language)
        {
            return new DAL.Travel.MofaGroupEntry().GetMofaGroupEntrys(companyId, language);
        }

        public QueryResult SaveMofaPayment(tMofaPayments mofaPayment)
        {
            return new DAL.Travel.MofaGroupEntry().SaveMofaPayment(mofaPayment);
        }

        public QueryResult GetPaymentListData(int gcid)
        {
            return new DAL.Travel.MofaGroupEntry().GetPaymentListData(gcid);
        }

        public QueryResult SaveMofaReceipt(tMofaReceipts mofaReceipt)
        {
            return new DAL.Travel.MofaGroupEntry().SaveMofaReceipt(mofaReceipt);
        }

        public QueryResult GetReceiptListData(int gcid)
        {
            return new DAL.Travel.MofaGroupEntry().GetReceiptListData(gcid);
        }

        public QueryResult ChangeStatus(int mgeid,int statudid)
        {
            return new DAL.Travel.MofaGroupEntry().ChangeStatus(mgeid, statudid);
        }
    }
}
