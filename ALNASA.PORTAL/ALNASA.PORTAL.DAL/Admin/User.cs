using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL; using ALNASA.PORTAL.BOL.Admin;
using Midwest.Security.RijndaelEncryptionAlg;

namespace ALNASA.PORTAL.DAL.Admin
{
    public class User
    {
        DBObject dbObject = null;
        public User()
        {
            dbObject = new DBObject();
        }
        public QueryResult Save(tUsers user)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = user.CompanyId;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = user.UserType;
                dbObject.Cmd.Parameters.Add("@ReferenceId", SqlDbType.Int).Value = user.ReferenceId;
                dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = user.UserRoleId;
                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value =user.UserName;
                dbObject.Cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = user.FullName;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;
                dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(user.Password);
                dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = user.Module;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -2;
                    queryResult.ErrorDesc = BOL.Resources.Messages.UserAlreadExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.Save";
            }
            return queryResult;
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

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_SelById";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tUsers>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.GetDataById";
            }
            return queryResult;
        }

        public QueryResult SetUserStatus(int userId, bool status)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_Status";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.SetUserStatus";
            }
            return queryResult;
        }

        public QueryResult ResetPassword(int userId, string password)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_ResetPassword";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(password);
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.ResetPassword";
            }
            return queryResult;
        }

        public QueryResult SetBusinessGroupUserStatus(int userId,int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserGroupRole_ChangeStatus";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.SetBusinessGroupUserStatus";
            }
            return queryResult;
        }

        public QueryResult SetBusinessGroupUserRole(int userId, int companyId,int userRoleId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserGroupRole_Save";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = userRoleId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.SetBusinessGroupUserRole";
            }
            return queryResult;
        }

        public QueryResult ValidateCompanyAccess(int userId, int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_ValidateCompany";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.ValidateCompanyAccess";
            }
            return queryResult;
        }


        public QueryResult ChangeTheme(int userId, string userTheme)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_Save_Theme";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@UserTheme", SqlDbType.NVarChar).Value = userTheme;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.User.ValidateCompanyAccess";
            }
            return queryResult;
        }



        
    }
}

