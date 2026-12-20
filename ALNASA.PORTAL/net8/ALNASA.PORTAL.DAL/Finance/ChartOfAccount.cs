using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.DAL.Finance
{
    public class ChartOfAccount
    {
        DBObject dbObject = null;
        public ChartOfAccount()
        {
            dbObject = new DBObject();
        }

        public QueryResult SaveGroup(tChartOfAccounts chart)
        {
            QueryResult queryResult = new QueryResult();
            try
            {

                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_Save";
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.Int).Value = chart.ChartId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = chart.CompanyID;
                dbObject.Cmd.Parameters.Add("@COAChartName", SqlDbType.NVarChar).Value = chart.COAChartName;
                dbObject.Cmd.Parameters.Add("@ParentChartID", SqlDbType.NVarChar).Value = chart.ParentChartID;
                if (chart.ChartId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = chart.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = chart.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ChartAlreadyExists;
                    queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.SaveGroup";
                }
                else if (queryResult.RecordId == -1)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.EndOfLevel;
                    queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.SaveGroup";
                }
                dbObject.Cmd.CommandType = CommandType.Text;
                dbObject.Cmd.CommandText = "select COAChartCode From [Finance].[tChartOfAccounts] where ChartId = " + queryResult.RecordId;
                queryResult.OtherData = dbObject.Cmd.ExecuteScalar();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.SaveGroup";
            }
            return queryResult;

        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_SelById";
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tChartOfAccounts>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.GetDataById";
            }
            return queryResult;
        }

        public QueryResult Delete(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_Del";
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.GroupHasData;
                    queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.Delete";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.GroupHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.Delete";
            }
            return queryResult;
        }

        public QueryResult getChartByCode(int companyId, string chartCode)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_SelByCode";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@COAChartCode", SqlDbType.VarChar).Value = chartCode;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tChartOfAccounts>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.ChartOfAccount.getChartByCode";
            }
            return queryResult;
        }

        public DataSet getChartListByCode(int companyId, int parentChartId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChartOfAccount_GetChartByParent";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@ParentChartId", SqlDbType.Int).Value = parentChartId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet getSubChartById(int companyId, int parentChartId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.Text;
                dbObject.Cmd.CommandText = "select * from [Finance].[FnGetSubCharts_ByChartID](" + parentChartId + "," + companyId + ")";
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
    }
}
