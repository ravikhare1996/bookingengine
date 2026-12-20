using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL; using ALNASA.PORTAL.BOL.Admin;

namespace ALNASA.PORTAL.DAL.Finance
{
    public class Reports
    {
        DBObject dbObject = null;
        public Reports()
        {
            dbObject = new DBObject();
        }
        public DataSet getTrailBalanceByCharts(int companyId, int finYearId, int level, string lang, string fromDate, string toDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_TrailBalance_ByChart";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Level", SqlDbType.Int).Value = level;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataTable GetCostCenterBalances(int companyId, int finYearId, int level, int userId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterBalance_ByCCGroup";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Level", SqlDbType.Int).Value = level;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.VarChar).Value = userId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
            }
            catch (Exception ex)
            {
            }
            return oDt;
        }

        public DataSet getTrailBalanceByLedgers(int companyId, int finYearId, string fromDate, string toDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_TrailBalance_ByLedger";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet LedgerRPT(int userId, int finYearId, int LedgerId, int branchId, int divisionId, string fromDate, string toDate, int withPreviousBalance, int employeeId, int vehicleId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;

                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = LedgerId;


                dbObject.Cmd.CommandText = "Finance.USP_Ledger_RPT";

                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = LedgerId;
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId;
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = divisionId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Cmd.Parameters.Add("@WithPreviousBalance", SqlDbType.VarChar).Value = withPreviousBalance;
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.VarChar).Value = employeeId;
                dbObject.Cmd.Parameters.Add("@VehicleId", SqlDbType.VarChar).Value = vehicleId;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet LedgerBranchRPT(int finYearId, int LedgerId, int BranchId, string fromDate, string toDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_Branch_RPT";
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = LedgerId;
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = BranchId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet LedgerCompleteRPT(int userId, int finYearId, int ChartId, int BranchId, int DivisionId, string fromDate, string toDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_Complete_RPT";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.Int).Value = ChartId;
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = BranchId;
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = DivisionId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;                
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet LedgerBalanceRPT(int finYearId, string fromDate, string toDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_LedgerBalance_RPT";
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet BalanceSheetRPT(int userId, int companyId, int finYearId, int level, string lang)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_BalanceSheet_RPT";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Level", SqlDbType.VarChar).Value = level;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public Decimal ClosingStock(int companyId)
        {
            Decimal closingBalance = 0;
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Stock_Closing";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.beginTrans();
                closingBalance = Convert.ToDecimal(dbObject.Cmd.ExecuteScalar());
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
            }
            return closingBalance;
        }

        public DataSet IncomeSheetRPT(int userId, int companyId, int finYearId, int level, string lang, bool hasZeroTrans)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_IncomeSheet_RPT";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Level", SqlDbType.VarChar).Value = level;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
                dbObject.Cmd.Parameters.Add("@HasZeroTrans", SqlDbType.VarChar).Value = hasZeroTrans;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet OrderInvoice(int orderId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_RPT_Order_Invoice";
                dbObject.Cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataTable GetDimensionNames(int branchId, int divisionId, int employeeId, int vehicleId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_RPT_GetDimensions";
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId;
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = divisionId;
                dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                dbObject.Cmd.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vehicleId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
            }
            catch (Exception ex)
            {
            }
            return oDt;
        }

        public DataSet getCostCenterBalanceByCharts(int companyId, int finYearId, string lang)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterBalance_ByChart";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet getCostCenterBalanceByCostCenter(int companyId, int finYearId, string lang)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterBalance_ByCostCenter";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.VarChar).Value = lang;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
        public DataSet LedgerAgentCompleteRPT(int userId, int finYearId, int ChartId, int BranchId, int DivisionId, string fromDate, string toDate, int AgentId)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Finance].[USP_Ledger_CompleteBySalesAgent_RPT]";
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = finYearId;
                dbObject.Cmd.Parameters.Add("@ChartId", SqlDbType.Int).Value = ChartId;
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = BranchId;
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = DivisionId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = AgentId;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
        public DataSet GetVATReport(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_VAT_SellAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }

        public DataSet GetDayBook(int companyId, string language,string voucherDate)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Ledger_DayBook_SellAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;
                dbObject.Cmd.Parameters.Add("@VoucherDate", SqlDbType.NVarChar).Value = voucherDate;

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

