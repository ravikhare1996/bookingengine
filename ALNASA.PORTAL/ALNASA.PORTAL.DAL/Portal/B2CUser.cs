using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.BOL;
using System.Data;
using Midwest.Security.RijndaelEncryptionAlg;


namespace ALNASA.PORTAL.DAL.Portal
{
    public class B2CUser
    {
        
        DBObject dbObject = null;
        public B2CUser()
        { dbObject = new DBObject(); }

        public QueryResult Save(tB2CUsers user)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_B2CUser_Save";
                dbObject.Cmd.Parameters.Add("@B2CUserId", SqlDbType.Int).Value = user.B2CUserId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = user.CompanyId;
                dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = user.Name;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;
                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = user.UserName;
                dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(user.Password);
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == -1)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "Email Already Register.";
                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                }

                if (queryResult.RecordId == -2)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "Mobile No Already Register.";
                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.agent.Save";
            }
            return queryResult;
        }

        public QueryResult IsValidUser(string userName, string password)
        {

            QueryResult queryResult = new QueryResult();
            try
            {
                //string pass = RijndaelEncryption.Encrypt("K@123");
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_User_IsValid";
                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = userName;
                dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(password);
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.RecordId = 0;
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Account.IsValidUser";
            }
            return queryResult;
        }

        public QueryResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_User_ChangePassword";
                dbObject.Cmd.Parameters.Add("@B2CUserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@OldPassword", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(oldPassword);
                dbObject.Cmd.Parameters.Add("@NewPassword", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(newPassword);
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.InvalidPassword;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.B2C.ChangePassword";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.RecordId = 0;
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.B2C.ChangePassword";
            }
            return queryResult;
        }
    }
}

