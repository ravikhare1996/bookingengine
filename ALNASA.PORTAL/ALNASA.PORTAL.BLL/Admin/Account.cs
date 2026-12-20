using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.DAL;
using System.Data;
using ALNASA.PORTAL.Common;
using System.Threading;
using System.Globalization;

namespace ALNASA.PORTAL.BLL.Admin
{
    public class Account
    {
        public DataSet GetDataForGrid(GridParram gridParram)
        {
            return new DAL.Admin.Account().GetDataForGrid(gridParram);
        }

        public QueryResult IsValidUser(string userName, string password)
        {
            return new DAL.Admin.Account().IsValidUser(userName, password);
        }

        public int HasSession(int userId)
        {
            return new DAL.Admin.Account().HasSession(userId);
        }

        public DataSet GetUserCompleteInfo(int userId, string language)
        {
            return new DAL.Admin.Account().GetUserCompleteInfo(userId, language);
        }

        public QueryResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            return new DAL.Admin.Account().ChangePassword(userId, oldPassword, newPassword);
        }

        public string Session(int type, int userid, string sessionId)
        {
            return new DAL.Admin.Account().Session(type, userid, sessionId);
        }

        public void ErrorLog(string controller, string action, string message, string stackTrace)
        {
            new DAL.Admin.Account().ErrorLog(controller, action, message, stackTrace);
        }


        public DataTable GetNotifications(int companyId, int userId, string userType, int agentId, string language)
        {
            var dtmessges = new DataTable();
            var NotificationsDT = new DAL.Admin.Account().GetNotifications(companyId, userId, userType, agentId, language);
            var HRNotifications = new DAL.Admin.Account().GetNotificationsHR(companyId, userId, userType, agentId, language);

            NotificationsDT.Merge(HRNotifications);

            return NotificationsDT;
        }
        public DataTable GetMessages(int companyId, int userId, string userType, int agentId, string language)
        {
            return new DAL.Admin.Account().GetMessages(companyId, userId, userType, agentId, language);
        }
        public string GetEmail(int id, string type)
        {
            return new DAL.Admin.Account().GetEmail(id, type);
        }

        public string GetColumnVisibilty(int userId, string gridName) {
            return new DAL.Admin.Account().GetColumnVisibilty(userId, gridName);
        }

        public string SaveColumnVisibilty(int userId, string gridName, string permissions) {
            return new DAL.Admin.Account().SaveColumnVisibilty(userId, gridName, permissions);
        }

        public void UpdateNotification(int id)
        {
            new DAL.Admin.Account().UpdateNotification(id);
        }

        public void UpdateMessage(int id)
        {
            new DAL.Admin.Account().UpdateMessage(id);
        }

        public DataTable GetTableColumns(string tableName)
        {
           return new DAL.Admin.Account().GetTableColumns(tableName);
        }

        public static void AuditLog(List<BOL.Admin.Table> tables,DataSet oDsOld,DataSet oDsNew,int userId) {
            string currentLang = Thread.CurrentThread.CurrentCulture.Name.ToString().ToLower();
            if (currentLang == "ar-sa")
            {
                var cultureInfo = new CultureInfo("en-US");
                Thread.CurrentThread.CurrentUICulture = cultureInfo;
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
            }

            try
            {
                DataTable oDtLog = GetTableLogStructure();
                int counter = 0;
                string actionType = "I";
                foreach (BOL.Admin.Table table in tables)
                {
                    actionType = "I";

                    DataTable oDtOld = new DataTable();
                    if (oDsOld.Tables.Count >= (counter + 1)) oDtOld = oDsOld.Tables[counter];

                    DataTable oDtNew = new DataTable();
                    if (oDsNew.Tables.Count >= (counter + 1)) oDtNew = oDsNew.Tables[counter];

                    if (oDtOld.Rows.Count > 1) actionType = "U";

                    ALNASA.PORTAL.Common.AuditLog.CompareData(ref oDtLog, oDtOld, oDtNew, table.TableName, table.PrimaryKey, userId);

                    counter += 1;
                }
                new DAL.Admin.Account().BulkInsertToTable(oDtLog, "Admin.tTableLog");
            }
            catch{}
            finally
            {
                if (currentLang == "ar-sa")
                {
                    var cultureInfo = new CultureInfo("ar-sa");
                    Thread.CurrentThread.CurrentUICulture = cultureInfo;
                    Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
                }
            }
        }

        public static DataTable GetTableLogStructure() {
            DataTable oDt = new DataTable();
            DataColumn column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "TableLogId";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "ActionType";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "TableName";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "PrimaryKeyField";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "PrimaryKeyValue";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "FieldName";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "OldValue";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.String");
            column.ColumnName = "NewValue";
            oDt.Columns.Add(column);
            column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "UserId";
            oDt.Columns.Add(column);
            return oDt;
        }
        public DataTable ChangeFinancialYears(int userId,int finYearId)
        {
            return new DAL.Admin.Account().ChangeFinancialYears(userId, finYearId);
        }
        public QueryResult IsValidApiToken(string apikey)
        {
            return new DAL.Admin.Account().IsValidApiToken(apikey);
        }
        public void UpdateNotifications(int companyId, int userId, string userType, int agentId, string language)
        {
            new DAL.Admin.Account().UpdateNotifications(companyId, userId, userType, agentId, language);
        }

        public QueryResult SaveIPAddressInfo(BOL.Admin.IPLocation location)
        {
            return new DAL.Admin.Account().SaveIPAddressInfo(location);
        }

        public QueryResult SaveUserActivity(int userId,int iaiid)
        {
            return new DAL.Admin.Account().SaveUserActivity(userId, iaiid);
        }

        public QueryResult GetIPAddressInfo(string ip_address)
        {
            return new DAL.Admin.Account().GetIPAddressInfo(ip_address);
        }

        public DataTable UmrahDashboard(int companyId)
        {
            return new DAL.Admin.Account().UmrahDashboard(companyId);
        }

        public DataTable AgentDashboard(int companyId)
        {
            return new DAL.Admin.Account().AgentDashboard(companyId);
        }
        public DataTable TransportDashboard(int transportCompanyId)
        {
            return new DAL.Admin.Account().TransportDashboard(transportCompanyId);
        }

        public QueryResult SaveQRCode(BOL.Admin.tQRCodeData qrCodeData)
        {
            return new DAL.Admin.Account().SaveQRCode(qrCodeData);
        }
    }
}
