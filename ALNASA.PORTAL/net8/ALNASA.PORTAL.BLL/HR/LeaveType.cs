using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.HR;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.HR
{
    public class LeaveType
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public LeaveType()
        {
            tables.Add(new BOL.Admin.Table("HR", "tLeaveTypes", "LeaveTypeId"));
        }

        public QueryResult Save(tLeaveTypes jobType)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, jobType.LeaveTypeId);
            int userId = 0;
            userId = jobType.UserId;

            queryResult = new DAL.HR.LeaveType().Save(jobType);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.HR.LeaveType().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.HR.LeaveType().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.HR.LeaveType().ChangeStatus(id, status);
        }

        public DataSet GetLeaveTypes(int companyId, string language)
        {
            return new DAL.HR.LeaveType().GetLeaveTypes(companyId, language);
        }

    }
}
