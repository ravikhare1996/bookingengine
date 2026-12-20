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
    public class SalaryType
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public SalaryType()
        {
            tables.Add(new BOL.Admin.Table("HR", "tSalaryTypes", "SalaryTypeId"));
        }

        public QueryResult Save(tSalaryTypes jobType)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, jobType.SalaryTypeId);
            int userId = 0;
            userId = jobType.UserId;

            queryResult = new DAL.HR.SalaryType().Save(jobType);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.HR.SalaryType().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.HR.SalaryType().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.HR.SalaryType().ChangeStatus(id, status);
        }

        public DataSet GetSalaryTypes(int companyId, string language)
        {
            return new DAL.HR.SalaryType().GetSalaryTypes(companyId, language);
        }
    }
}
