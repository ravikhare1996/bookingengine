using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Admin
{
    public class CompanyBank
    {
        
        DBObject dbObject = null;
        public CompanyBank()
        { dbObject = new DBObject(); }

        public QueryResult Save(tCompanyBanks companyBank)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_Save";
                dbObject.Cmd.Parameters.Add("@CBId", SqlDbType.Int).Value = companyBank.CBId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyBank.CompanyId;
                dbObject.Cmd.Parameters.Add("@BankName", SqlDbType.NVarChar).Value = companyBank.BankName;
                dbObject.Cmd.Parameters.Add("@AccountName", SqlDbType.NVarChar).Value = companyBank.AccountName;
                dbObject.Cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar).Value = companyBank.AccountNo;
                dbObject.Cmd.Parameters.Add("@IBAN", SqlDbType.NVarChar).Value = companyBank.IBAN;
                dbObject.Cmd.Parameters.Add("@SwiftCode", SqlDbType.NVarChar).Value = companyBank.SwiftCode;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CompanyBankAlreadyExists;
                    queryResult.ErrorFunction = " Admin.DAL.companyBank.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.companyBank.Save";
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
                dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_SelById";
                dbObject.Cmd.Parameters.Add("@CBID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tCompanyBanks CompanyBank = new tCompanyBanks();
                CompanyBank = oDs.Tables[0].ToList<tCompanyBanks>()[0];
                queryResult.OtherData = CompanyBank;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.companyBank.GetDataById";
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
                dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_Del";
                dbObject.Cmd.Parameters.Add("@CBID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CompanyBankHasData;
                    queryResult.ErrorFunction = " Admin.DAL.companyBank.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.CompanyBankHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.companyBank.Delete";
            }
            return queryResult;
        }

        public QueryResult ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_Status";
                dbObject.Cmd.Parameters.Add("@CBID", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Admin.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetCompanyBanks(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyBank_SellAll";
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
    }
}

