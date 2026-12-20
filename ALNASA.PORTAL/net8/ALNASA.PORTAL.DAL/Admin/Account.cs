using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using Midwest.Security.RijndaelEncryptionAlg;
using System.Transactions;


namespace ALNASA.PORTAL.DAL.Admin
{
    public class Account
    {
        DBObject dbObject = null;
        public Account()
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
            if (gridParram.SearchValue == null || gridParram.WhereColumn == "")
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = DBNull.Value;
            else
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = gridParram.SearchValue;
            dbObject.Cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = gridParram.Flag;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public QueryResult IsValidUser(string userName, string password)
        {
            //using (TransactionScope scope = new TransactionScope())
            //{
            //    try
            //    {
            //        dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            //        dbObject.Cmd.CommandType = CommandType.Text;
            //        dbObject.Cmd.CommandText = "Insert into Test values (11,'111111')";
            //        dbObject.beginTrans();
            //        dbObject.Cmd.ExecuteNonQuery();
            //        dbObject.commitTrans();


            //        dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            //        dbObject.Cmd.CommandType = CommandType.Text;
            //        dbObject.Cmd.CommandText = "Insert into Test values (11,'111111','12')";
            //        dbObject.beginTrans();
            //        dbObject.Cmd.ExecuteNonQuery();
            //        dbObject.commitTrans();

            //        scope.Complete();
            //        scope.Dispose();
            //    }
            //    catch(Exception ex)
            //    {
            //        scope.Dispose();
            //    }
            //    finally
            //    {
            //    }
            //}
            QueryResult queryResult = new QueryResult();
            try
            {
                //string pass = RijndaelEncryption.Encrypt("K@123");
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_IsValid";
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

        public int HasSession(int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_HasSession";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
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
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Account.HasSession";
            }
            return queryResult.RecordId;
        }

        public DataSet GetUserCompleteInfo(int userId,string language)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_User_GetCompleteInfo";
            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public QueryResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_ChangePassword";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@OldPassword", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(oldPassword); 
                dbObject.Cmd.Parameters.Add("@NewPassword", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(newPassword);
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.InvalidPassword;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Account.ChangePassword";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.RecordId = 0;
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Account.ChangePassword";
            }
            return queryResult;
        }

        public string Session(int type, int userid, string sessionId)
        {
            string dbSessionId = "";
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_User_Session";
                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.Int).Value = type;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userid;
                dbObject.Cmd.Parameters.Add("@SessionId", SqlDbType.NVarChar).Value = sessionId;
                dbObject.beginTrans();
                dbSessionId=dbObject.Cmd.ExecuteScalar().ToString();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbSessionId = "";
                dbObject.rollBackTrans();
            }
            return dbSessionId;
        }

        public QueryResult IsValidApiToken(string ApiKey)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_ApiToken_IsValid";
                dbObject.Cmd.Parameters.Add("@ApiKey", SqlDbType.NVarChar).Value = ApiKey;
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

        public void ErrorLog(string controller,string action,string message,string stackTrace)
        {
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Error_Log";
                dbObject.Cmd.Parameters.Add("@Controller", SqlDbType.NVarChar).Value = controller;
                dbObject.Cmd.Parameters.Add("@Action", SqlDbType.NVarChar).Value = action;
                dbObject.Cmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = message;
                dbObject.Cmd.Parameters.Add("@StackTrace", SqlDbType.NVarChar).Value = stackTrace;
                dbObject.beginTrans();
                 dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
        }

        public DataTable GetNotifications(int companyId,int userId, string userType,int agentId, string language)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Notification_Get";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.NVarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
            dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = userType;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.NVarChar).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDt);
            return oDt;
        }

        public DataTable GetNotificationsHR(int companyId, int userId, string userType, int agentId, string language)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "HR.USP_Notification_Get";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.NVarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
            dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = userType;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.NVarChar).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDt);
            return oDt;
        }


        public DataTable GetMessages(int companyId, int userId, string userType, int agentId, string language)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Finance.USP_Messages_Get";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.NVarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
            dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = userType;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.NVarChar).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDt);
            return oDt;
        }

        public string GetEmail(int id, string type)
        {
            string email = "";
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Email_Get";
                dbObject.Cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = type;
                dbObject.beginTrans();
                email = dbObject.Cmd.ExecuteScalar().ToString();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                email = "";
                dbObject.rollBackTrans();
            }
            return email;
        }

        public string GetColumnVisibilty(int userId, string gridName)
        {
            string email = "";
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_ColumnVisibilty_Get";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@GridName", SqlDbType.NVarChar).Value = gridName;
                dbObject.beginTrans();
                email = dbObject.Cmd.ExecuteScalar().ToString();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                email = "";
                dbObject.rollBackTrans();
            }
            return email;
        }

        public string SaveColumnVisibilty(int userId, string gridName,string permissions)
        {
            string email = "";
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_ColumnVisibilty_Save";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@GridName", SqlDbType.NVarChar).Value = gridName;
                dbObject.Cmd.Parameters.Add("@Permissions", SqlDbType.NVarChar).Value = permissions;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                email = "";
                dbObject.rollBackTrans();
            }
            return email;
        }

        public void UpdateNotification(int id)
        {
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Notification_Upd";
                dbObject.Cmd.Parameters.Add("Id", SqlDbType.Int).Value = id;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
        }

        public void UpdateMessage(int id)
        {
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Message_Upd";
                dbObject.Cmd.Parameters.Add("Id", SqlDbType.Int).Value = id;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
        }

        public DataTable GetTableColumns(string tableName)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_Table_Columns]";
            dbObject.Cmd.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = tableName;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDt);
            return oDt;
        }

        public void BulkInsertToTable(DataTable oDt,string tableName) {
            try
            {
                Microsoft.Data.SqlClient.SqlConnection con = new Microsoft.Data.SqlClient.SqlConnection(dbObject.GetConnStr());
                using (Microsoft.Data.SqlClient.SqlBulkCopy bulkCopy = new Microsoft.Data.SqlClient.SqlBulkCopy(con))
                {
                    bulkCopy.DestinationTableName = tableName;
                    try
                    {
                        con.Open();
                        bulkCopy.WriteToServer(oDt);
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        con.Close();
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            catch(Exception ex){

            }
        }

        public DataSet GetTablesData(List<BOL.Admin.Table> tables, int value)
        {
           

            if (value == 0) return new DataSet();
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_ExecuteSql]";
            dbObject.Cmd.Parameters.Add("@SqlQuery", SqlDbType.NVarChar).Value = GetTableQuery(tables, value);
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            
            return oDs;
        }

        public DataSet ExecuteSql(string sqlQuery)
        {
            DataSet oDs = new DataSet();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "[Admin].[USP_ExecuteSql]";
            dbObject.Cmd.Parameters.Add("@SqlQuery", SqlDbType.NVarChar).Value = sqlQuery;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);
            return oDs;
        }

        public string GetTableQuery(List<BOL.Admin.Table> tables,int value) {
            string tableQuery = "";
            string fieldName = tables[0].PrimaryKey;
            foreach (Table table in tables) {
                tableQuery += "SELECT * FROM "+ table.Schema +"."+table.TableName+ " WITH(NOLOCK) WHERE " + fieldName + " = "+ value +";";
            }
            return tableQuery;
        }
        public DataTable ChangeFinancialYears(int userId, int finYearId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "admin.USP_User_ChangeFinYear";
                dbObject.Cmd.Parameters.Add("UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
                return oDt;
            }
            catch (Exception ex)
            {
                return oDt;
            }
        }

        public void UpdateNotifications(int companyId, int userId, string userType, int agentId, string language)
        {
            DataTable oDt = new DataTable();
            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "HR.USP_UpdateNotifications";
            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.NVarChar).Value = companyId;
            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
            dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = userType;
            dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.NVarChar).Value = agentId;
            dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
            dbObject.beginTrans();
            dbObject.Cmd.ExecuteNonQuery();
            dbObject.commitTrans();
        }

        public QueryResult SaveIPAddressInfo(IPLocation location)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_IPAddressInfo_Save";
                dbObject.Cmd.Parameters.Add("@IAIID", SqlDbType.Int).Value = 0;
                dbObject.Cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar).Value = location.ip_address;
                dbObject.Cmd.Parameters.Add("@CountryCode", SqlDbType.NVarChar).Value = location.country_code;
                dbObject.Cmd.Parameters.Add("@CountryName", SqlDbType.NVarChar).Value = location.country_name;
                dbObject.Cmd.Parameters.Add("@RegionName", SqlDbType.NVarChar).Value = location.region_name;
                dbObject.Cmd.Parameters.Add("@CityName", SqlDbType.NVarChar).Value = location.city_name ;
                dbObject.Cmd.Parameters.Add("@Latitude", SqlDbType.NVarChar).Value = location.latitude;
                dbObject.Cmd.Parameters.Add("@Longitude", SqlDbType.NVarChar).Value = location.longitude;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CountryAlreadyExists;
                    queryResult.ErrorFunction = "Admin.DAL.Account.SaveIPAddressInfo";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Account.SaveIPUserActivity";
            }
            return queryResult;
        }

        public QueryResult SaveUserActivity(int userid,int iaiid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_UserActivity_Save";
                dbObject.Cmd.Parameters.Add("@userid", SqlDbType.NVarChar).Value= userid;
                dbObject.Cmd.Parameters.Add("@iaiid", SqlDbType.NVarChar).Value = iaiid;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.Account.SaveIPUserActivity";
            }
            return queryResult;
        }

        public QueryResult GetIPAddressInfo(string ip_address)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_IPAddressInfo_Get";
                dbObject.Cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar).Value = ip_address;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.Account.GetIPAddressInfo";
            }
            return queryResult;
        }

        public DataTable UmrahDashboard(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Umrah.USP_Dashboard_Umrah";
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
                return oDt;
            }
            catch (Exception ex)
            {
                return oDt;
            }
        }

        public DataTable AgentDashboard(int agentId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Umrah.USP_Dashboard_Agent";
                dbObject.Cmd.Parameters.Add("AgentId", SqlDbType.Int).Value = agentId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
                return oDt;
            }
            catch (Exception ex)
            {
                return oDt;
            }
        }

        public DataTable TransportDashboard(int transportCompanyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Umrah.USP_Dashboard_Transport";
                dbObject.Cmd.Parameters.Add("TransportCompanyId", SqlDbType.Int).Value = transportCompanyId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
                return oDt;
            }
            catch (Exception ex)
            {
                return oDt;
            }
        }

        public QueryResult SaveQRCode(tQRCodeData QRCodeData)
        {

            QueryResult queryResult = new QueryResult();
            try
            {

                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "USP_ManageQRCodeData";
                dbObject.Cmd.Parameters.Add("@QRCodeData", SqlDbType.VarChar).Value = QRCodeData.QRCodeData;
                dbObject.Cmd.Parameters.Add("@BookingID", SqlDbType.Int).Value = QRCodeData.BookingID;
                dbObject.Cmd.Parameters.Add("@TextForQRCode", SqlDbType.VarChar).Value = QRCodeData.TextForQRCode;
                dbObject.Cmd.Parameters.Add("@methodName", SqlDbType.VarChar).Value = "ADD";
                queryResult.ErrorNo = 0;
                dbObject.begin();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                dbObject.close();
            }
            catch (Exception ex)
            {
                dbObject.close();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "QRCode.DAL.QRCode.Save";
            }
            return queryResult;
        }
    }
}
