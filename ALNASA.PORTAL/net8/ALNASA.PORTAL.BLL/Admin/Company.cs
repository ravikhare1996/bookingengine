using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class Company
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Company()
        {
            tables.Add(new BOL.Admin.Table("ADMIN", "tCompanys", "CompanyID"));
            tables.Add(new BOL.Admin.Table("ADMIN", "tCompanySettings", "CSID"));
            
        }

        public QueryResult Save(tCompanys company)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, company.CompanyID);
            int userId = 0;
            if (company.CompanyID <= 0) userId = company.CreatedBy; else userId = company.ModifiedBy.Value;

            queryResult = new DAL.Admin.Company().Save(company);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            return new DAL.Admin.Company().GetDataForGrid(gridParram);
        }

        public QueryResult GetDataById(int Id)
        {
            return new DAL.Admin.Company().GetDataById(Id);
        }
        public QueryResult Delete(int Id)
        {
            return new DAL.Admin.Company().Delete(Id);
        }
        public QueryResult IsChartLevelEditable(int companyId)
        {
            return new DAL.Admin.Company().IsChartLevelEditable(companyId);
        }

        public QueryResult ActiveChange(int id, string type) {
            return new DAL.Admin.Company().ActiveChange(id,type);
        }

        public QueryResult SaveSettings(tCompanySettings settings,int userId)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, settings.CompanyId);

            queryResult = new DAL.Admin.Company().SaveSettings(settings);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, settings.CompanyId );
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }
        public QueryResult GetSettings(int companyId)
        {
            return new DAL.Admin.Company().GetSettings(companyId);
        }
        public QueryResult SaveDocument(tCompanyDocuments document)
        {
            return new DAL.Admin.Company().SaveDocument(document);
        }
        public QueryResult DeleteDocument(int cdid)
        { return new DAL.Admin.Company().DeleteDocument(cdid); }

        public QueryResult SaveGSTSettings(tGSTSettings settings, int userId)
        {
            QueryResult queryResult = new QueryResult();

            queryResult = new DAL.Admin.Company().SaveGSTSettings(settings);

            return queryResult;
        }
        public QueryResult GetGSTSettings(int companyId)
        {
            return new DAL.Admin.Company().GetGSTSettings(companyId);
        }
    }
}

