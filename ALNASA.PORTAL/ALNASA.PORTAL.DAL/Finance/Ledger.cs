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
    public class Ledger
    {
        DBObject dbObject = null;
        public Ledger()
        {
            dbObject = new DBObject();
        }

        public QueryResult SaveLedger(tLedgers ledger)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_Save";
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = ledger.LedgerId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = ledger.CompanyID;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.NVarChar).Value = ledger.FinYearID;
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.NVarChar).Value = ledger.ChartId;
                dbObject.Cmd.Parameters.Add("@LEDLedgerName", SqlDbType.NVarChar).Value = ledger.LEDLedgerName;
                dbObject.Cmd.Parameters.Add("@LEDLedgerAlias", SqlDbType.NVarChar).Value = ledger.LEDLedgerAlias;
                dbObject.Cmd.Parameters.Add("@LEDCostCentreApplied", SqlDbType.NVarChar).Value = ledger.LEDCostCentreApplied;
                dbObject.Cmd.Parameters.Add("@LEDAccountSide", SqlDbType.NVarChar).Value = 0;
                dbObject.Cmd.Parameters.Add("@LedgerCode", SqlDbType.NVarChar).Value = ledger.LedgerCode;
                if (ledger.LedgerId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = ledger.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = ledger.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ChartAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Ledger.SaveLedger";
                }
                else if (queryResult.RecordId == -1)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.EndOfLevel;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Ledger.SaveLedger";
                }
                dbObject.Cmd.CommandType = CommandType.Text;
                dbObject.Cmd.CommandText = "select LedgerCode From [Finance].[tLedgers] where LedgerId = " + queryResult.RecordId;
                queryResult.OtherData = dbObject.Cmd.ExecuteScalar();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.ChartOfAccount.SaveGroup";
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
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_Del";
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.LedgerHasData;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Ledger.Delete";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.LedgerHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Ledger.Delete";
            }
            return queryResult;
        }

        public DataSet getLedgersByParentGroup(int companyId, int parentChartId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_GetLedgersByParent";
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
    }
}
