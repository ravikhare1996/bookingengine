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
    public class JobTitle
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public JobTitle()
        {
            tables.Add(new BOL.Admin.Table("HR", "tJobTitles", "JobTitleId"));
        }

        public QueryResult Save(tJobTitles jobType)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, jobType.JobTitleId);
            int userId = 0;
            userId = jobType.UserId;

            queryResult = new DAL.HR.JobTitle().Save(jobType);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.HR.JobTitle().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.HR.JobTitle().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.HR.JobTitle().ChangeStatus(id, status);
        }

        public DataSet GetJobTitles(int companyId, string language)
        {
            return new DAL.HR.JobTitle().GetJobTitles(companyId, language);
        }
    }
}
