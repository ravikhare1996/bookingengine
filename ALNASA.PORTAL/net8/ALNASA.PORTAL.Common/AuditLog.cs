using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ALNASA.PORTAL.Common
{
    public static class AuditLog
    {
        public static void CompareData(ref DataTable oDtLog, DataTable oDtOld, DataTable oDtNew,string  tableName,string primaryKey, int userId)
        {
            string[] skipColumns = { "createdby", "createddate", "modifiedby", "modifieddate", "flag" };
            string actionType = "I";
            foreach (DataRow oDrNew in oDtNew.Rows)
            {
                int primaryKeyValue = Convert.ToInt32(oDrNew[primaryKey]);
                DataRow[] oDrOldArray = null;
                if(oDtOld.Rows.Count>0) oDrOldArray = oDtOld.Select(primaryKey + "=" + primaryKeyValue);
                DataRow oDrOld = oDrOldArray !=null && oDrOldArray.Count() > 0 ? oDrOldArray[0] : null;
                if (oDrOld == null)
                {
                    actionType = "I";
                    foreach (DataColumn column in oDtNew.Columns)
                    {
                        if (skipColumns.Contains(column.ColumnName.ToLower())) continue;
                        if (column.ColumnName.ToString().ToLower() == primaryKey.ToLower()) continue;
                        DataRow oDr = oDtLog.NewRow();
                        oDr["TableLogId"] = "1";
                        oDr["ActionType"] = actionType;
                        oDr["TableName"] = tableName;
                        oDr["PrimaryKeyField"] = primaryKey;
                        oDr["PrimaryKeyValue"] = primaryKeyValue;
                        oDr["FieldName"] = column.ColumnName.ToString();
                        oDr["OldValue"] = "";
                        if (oDrNew[column.ColumnName] == null || oDrNew[column.ColumnName].ToString() == "") oDr["NewValue"] = "";
                        else oDr["NewValue"] = oDrNew[column.ColumnName].ToString().Substring(0, ((oDrNew[column.ColumnName].ToString().Length)< 999? (oDrNew[column.ColumnName].ToString().Length): 999));
                        oDr["UserId"] = userId;
                        oDtLog.Rows.Add(oDr);
                    }
                }
                else
                {
                    actionType = "U";
                    foreach (DataColumn column in oDtOld.Columns)
                    {
                        if (skipColumns.Contains(column.ColumnName.ToLower())) continue;
                        if (column.ColumnName.ToString().ToLower() == primaryKey.ToLower()) continue;
                        if (oDrOld[column.ColumnName].ToString() == oDrNew[column.ColumnName].ToString()) continue;
                        DataRow oDr = oDtLog.NewRow();
                        oDr["TableLogId"] = "1";
                        oDr["ActionType"] = actionType;
                        oDr["TableName"] = tableName;
                        oDr["PrimaryKeyField"] = primaryKey;
                        oDr["PrimaryKeyValue"] = primaryKeyValue;
                        oDr["FieldName"] = column.ColumnName.ToString();
                        if (oDrOld[column.ColumnName] ==null || oDrOld[column.ColumnName].ToString() == "") oDr["OldValue"] = "";
                        else oDr["OldValue"] = oDrOld[column.ColumnName].ToString().Substring(0, ((oDrOld[column.ColumnName].ToString().Length) < 999 ? (oDrOld[column.ColumnName].ToString().Length) : 999));
                        if (oDrNew[column.ColumnName] == null || oDrNew[column.ColumnName].ToString() == "") oDr["NewValue"] = "";
                        else oDr["NewValue"] = oDrNew[column.ColumnName].ToString().Substring(0, ((oDrNew[column.ColumnName].ToString().Length) < 999 ? (oDrNew[column.ColumnName].ToString().Length) : 999));
                        oDr["UserId"] = userId;
                        oDtLog.Rows.Add(oDr);
                    }
                }
            }
        }
    }
}
