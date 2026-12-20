using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.DAL;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class CompanyBank
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public CompanyBank()
        {
            tables.Add(new BOL.Admin.Table("Admin", "tCompanyBanks", "CBId"));
        }

        public QueryResult Save(tCompanyBanks CompanyBank)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, CompanyBank.CBId);
            int userId = 0;
            userId = CompanyBank.UserId;

            queryResult = new DAL.Admin.CompanyBank().Save(CompanyBank);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResult.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResult;
        }

        public QueryResult GetDataById(int id)
        {
            return new DAL.Admin.CompanyBank().GetDataById(id);
        }


        public QueryResult Delete(int id)
        {
            return new DAL.Admin.CompanyBank().Delete(id);
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            return new DAL.Admin.CompanyBank().ChangeStatus(id, status);
        }

        public DataSet GetCompanyBanks(int companyId, string language)
        {
            return new DAL.Admin.CompanyBank().GetCompanyBanks(companyId, language);
        }
    }
}
