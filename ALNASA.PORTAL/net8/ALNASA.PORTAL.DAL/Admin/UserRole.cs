using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL; using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.DAL.Admin
{
    public class UserRole
    {
        DBObject dbObject = null;
        public UserRole()
        {
            dbObject = new DBObject();
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_MVCGridData";
            dbObject.Cmd.Parameters.Add("@FunctionWithParrams", SqlDbType.NVarChar).Value = gridParram.FunctionDetails;
            dbObject.Cmd.Parameters.Add("@StartIndex", SqlDbType.Int).Value = gridParram.StartIndex;
            dbObject.Cmd.Parameters.Add("@EndIndex", SqlDbType.Int).Value = gridParram.EndIndex;
            dbObject.Cmd.Parameters.Add("@OrderByColumn", SqlDbType.VarChar).Value = gridParram.OrderByColumn;
            dbObject.Cmd.Parameters.Add("@Where", SqlDbType.VarChar).Value = gridParram.WhereColumn;
            if (gridParram.SearchValue == null)
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = DBNull.Value;
            else
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = gridParram.SearchValue;
            dbObject.Cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = gridParram.Flag;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetDataById(int Id)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserRole_SelById";
                dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = Id;
                
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
                
            }
            return oDs;
        }

        public QueryResult Delete(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserRole_Del";
                dbObject.Cmd.Parameters.Add("@UserRoleID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.UserRoleHasData;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.UserRole.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.UserRoleHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.UserRole.Delete";
            }
            return queryResult;
        }

        public DataSet GetApplications(int companyId)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Application_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public DataSet GetMenuGroup(int companyId,string module)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_MenuGroup_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = module;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }
        

        public DataSet GetMenus(int companyId,string module)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Menu_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = module;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public List<tMenuPrivileges> GetMenuPrivileges(int companyId)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_MenuPrivliege_GetAll";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDt);
            return oDt.ToList<tMenuPrivileges>();
        }
        public DataSet GetMenusByCompanyId(int companyId, string type)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_Menu_GetByCompanyId";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
            dbObject.Cmd.Parameters.Add("@Type", SqlDbType.VarChar).Value = type;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }
        public QueryResult Save(tUserRoles userRole)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserRole_Save";
                dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = userRole.UserRoleId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = userRole.CompanyId;
                dbObject.Cmd.Parameters.Add("@UserRoleName", SqlDbType.NVarChar).Value = userRole.UserRoleName;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = userRole.Description;
                dbObject.Cmd.Parameters.Add("@Dashboard", SqlDbType.NVarChar).Value = userRole.Dashboard;
                if (userRole.UserRoleId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userRole.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userRole.ModifiedBy;
                dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = userRole.Module;

                int userRoleId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                //save role details
                foreach (tUserRoleDetails roleDetails in userRole.UserRoleDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "Admin.USP_UserRoleDetail_Save";
                    dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = userRoleId;
                    dbObject.Cmd.Parameters.Add("@MenuId", SqlDbType.Int).Value = roleDetails.MenuId;
                    dbObject.Cmd.Parameters.Add("@Permissions", SqlDbType.VarChar).Value = roleDetails.Permissions;
                    dbObject.Cmd.ExecuteScalar();
                }

                queryResult.ErrorNo = 0;
                queryResult.RecordId = userRoleId;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.UserRole.Save";
            }
            return queryResult;
        }

        public int GetAgentUserRole(int companyId)
        {
            int userRoleId = 0;
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Admin.USP_UserRole_Create_AgentRole";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;

                userRoleId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
            return userRoleId;
        }

        public int GetSupplierUserRole(int companyId)
        {
            int userRoleId = 0;
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Admin.USP_UserRole_Create_SupplierRole";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;

                userRoleId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
            return userRoleId;
        }
    }
}
