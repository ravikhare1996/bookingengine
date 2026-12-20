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
    public class DocumentType
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public DocumentType()
        {
            tables.Add(new BOL.Admin.Table("HR", "tDocumentTypes", "DocumentTypeId"));
        }

        public QueryResult Save(tDocumentTypes jobType)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, jobType.DocumentTypeId);
            int userId = 0;
            userId = jobType.UserId;

            queryResult = new DAL.HR.DocumentType().Save(jobType);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.HR.DocumentType().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.HR.DocumentType().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.HR.DocumentType().ChangeStatus(id, status);
        }

        public DataSet GetDocumentTypes(int companyId, string language)
        {
            return new DAL.HR.DocumentType().GetDocumentTypes(companyId, language);
        }
    }
}
