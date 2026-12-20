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
    public class Customization
    {
        DBObject dbObject = null;
        public Customization()
        {
            dbObject = new DBObject();
        }
        public QueryResult Save(tCustomization cust)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Customization_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = cust.CompanyId;
                dbObject.Cmd.Parameters.Add("@BankGroup", SqlDbType.Int).Value = cust.BankGroup ;
                dbObject.Cmd.Parameters.Add("@CashGroup", SqlDbType.Int).Value = cust.CashGroup;
                dbObject.Cmd.Parameters.Add("@ChequeGroup", SqlDbType.Int).Value = cust.ChequeGroup;
                dbObject.Cmd.Parameters.Add("@ProfitLossLedger", SqlDbType.Int).Value = cust.ProfitLossLedger;
                dbObject.Cmd.Parameters.Add("@EmployeeGroup", SqlDbType.Int).Value = cust.EmployeeGroup;
                dbObject.Cmd.Parameters.Add("@CustomerGroup", SqlDbType.Int).Value = cust.CustomerGroup;
                dbObject.Cmd.Parameters.Add("@SupplierGroup", SqlDbType.Int).Value = cust.SupplierGroup;
                dbObject.Cmd.Parameters.Add("@VoucherNo", SqlDbType.Bit).Value = cust.IsVoucherNoMandatory;
                dbObject.Cmd.Parameters.Add("@PostingType", SqlDbType.Int).Value = cust.PostingType;
                dbObject.Cmd.Parameters.Add("@CashAccount", SqlDbType.Int).Value = cust.CashAccount;
                dbObject.Cmd.Parameters.Add("@CashCostCenter", SqlDbType.Int).Value = cust.CashCostCenter;
                dbObject.Cmd.Parameters.Add("@SalesAccount", SqlDbType.Int).Value = cust.SalesAccount;
                dbObject.Cmd.Parameters.Add("@SalesCostCenter", SqlDbType.Int).Value = cust.SalesCostCenter;
                dbObject.Cmd.Parameters.Add("@PurchaseAccount", SqlDbType.Int).Value = cust.PurchaseAccount;
                dbObject.Cmd.Parameters.Add("@PurchaseCostCenter", SqlDbType.Int).Value = cust.PurchaseCostCenter;
                if (cust.Id == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = cust.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = cust.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.BranchAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Customization.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Customization.Save";
            }
            return queryResult;
        }

        public QueryResult GetCustomization(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Customization_SelById";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tCustomization>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Customization.GetCustomization";
                queryResult.OtherData = new tCustomization();
            }
            return queryResult;
        }

        public QueryResult GetNextFinancialYearDetails(int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Finance.USP_FinancialYear_Get]";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<NextFinancialYear>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Customization.GetCustomization";
                queryResult.OtherData = new tCustomization();
            }
            return queryResult;
        }

        public QueryResult CreateNextFinacialYear(int companyId,int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_NextFinancialYear";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                queryResult.RecordId = 0;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Customization.CreateNextFinacialYear";
            }
            return queryResult;
        }
    }
}
