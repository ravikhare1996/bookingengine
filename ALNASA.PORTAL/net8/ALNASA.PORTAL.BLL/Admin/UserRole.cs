using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using System.Data;
using Newtonsoft.Json;
using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class UserRole
    {
        public List<tApplications> GetApplications(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Admin.UserRole().GetApplications(companyId).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<tApplications>();
        }

        public List<tMenuGroups> GetMenuGroup(int companyId,string module)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Admin.UserRole().GetMenuGroup(companyId, module).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<tMenuGroups>();
        }

        public List<tMenus> GetMenus(int companyId,string module)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Admin.UserRole().GetMenus(companyId, module).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<tMenus>();
        }

        public List<tMenuPrivileges> GetMenuPrivileges(int companyId)
        {
           return new DAL.Admin.UserRole().GetMenuPrivileges(companyId);
        }

        public QueryResult Save(tUserRoles userRole)
        {
            return new DAL.Admin.UserRole().Save(userRole);
        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            DataSet oDs = new DAL.Admin.UserRole().GetDataById(Id);
            try
            {
                queryResult.ErrorNo = 0;
                tUserRoles userRole = oDs.Tables[0].ToList<tUserRoles>()[0];
                userRole.UserRoleDetails = oDs.Tables[1].ToList<tUserRoleDetails>();
                queryResult.OtherData = userRole;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.BLL.UserRole.GetDataById";
            }
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            return new DAL.Admin.UserRole().Delete(Id);
        }
        public List<tMenus> GetMenusByCompanyId(int companyId, string type)
        {
            DataTable oDt = new DataTable();
            try
            {
                oDt = new DAL.Admin.UserRole().GetMenusByCompanyId(companyId, type).Tables[0];
            }
            catch
            {

            }
            return oDt.ToList<tMenus>();
        }

        public int GetAgentUserRole(int companyId) {
            return new DAL.Admin.UserRole().GetAgentUserRole(companyId);
        }

    }
}
