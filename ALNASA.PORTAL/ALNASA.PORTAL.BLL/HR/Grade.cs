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
    public class Grade
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Grade()
        {
            tables.Add(new BOL.Admin.Table("HR", "tGrades", "GradeId"));
        }

        public QueryResult Save(tGrades grade)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, grade.GradeId);
            int userId = 0;
            userId = grade.UserId;

            queryResult = new DAL.HR.Grade().Save(grade);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.HR.Grade().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.HR.Grade().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.HR.Grade().ChangeStatus(id, status);
        }

        public DataSet GetGrades(int companyId, string language)
        {
            return new DAL.HR.Grade().GetGrades(companyId, language);
        }
    }
}
