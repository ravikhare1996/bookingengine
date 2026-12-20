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
    public class Currency
    {
        
        DBObject dbObject = null;
        public Currency()
        { dbObject = new DBObject(); }

        public QueryResult Save(tCurrencies Currency)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Currency_Save";
                dbObject.Cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value = Currency.CurrencyId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = Currency.CompanyId;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = Currency.CountryId;
                dbObject.Cmd.Parameters.Add("@CurrencyNameEn", SqlDbType.NVarChar).Value = Currency.CurrencyNameEn;
                dbObject.Cmd.Parameters.Add("@CurrencyNameAR", SqlDbType.NVarChar).Value = Currency.CurrencyNameAR;
                dbObject.Cmd.Parameters.Add("@CurrencyCode", SqlDbType.NVarChar).Value = Currency.CurrencyCode;
                dbObject.Cmd.Parameters.Add("@CurrencySymbol", SqlDbType.NVarChar).Value = Currency.CurrencySymbol;
                dbObject.Cmd.Parameters.Add("@MinorUnit", SqlDbType.NVarChar).Value = Currency.MinorUnit;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CurrencyAlreadyExists;
                    queryResult.ErrorFunction = " Admin.DAL.Currency.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.Currency.Save";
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
                dbObject.Cmd.CommandText = "Admin.USP_Currency_SelById";
                dbObject.Cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tCurrencies Currency = new tCurrencies();
                Currency = oDs.Tables[0].ToList<tCurrencies>()[0];
                queryResult.OtherData = Currency;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.Currency.GetDataById";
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
                dbObject.Cmd.CommandText = "Admin.USP_Currency_Del";
                dbObject.Cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CurrencyHasData;
                    queryResult.ErrorFunction = " Admin.DAL.Currency.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.CurrencyHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Currency.Delete";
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
                dbObject.Cmd.CommandText = "Admin.USP_Currency_Status";
                dbObject.Cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value = id;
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
        public DataSet GetCurrencies(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Currency_SellAll";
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

