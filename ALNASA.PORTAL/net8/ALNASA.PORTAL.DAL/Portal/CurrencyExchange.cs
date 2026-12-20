using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Portal
{
    public class CurrencyExchange
    {
        
        DBObject dbObject = null;
        public CurrencyExchange()
        { dbObject = new DBObject(); }

        public QueryResult Save(tCurrencyExchanges currencyExchange)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_CurrencyExchange_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = currencyExchange.CompanyId;
                dbObject.Cmd.Parameters.Add("@BaseCurrencyId", SqlDbType.Int).Value = currencyExchange.BaseCurrencyId;
                dbObject.Cmd.Parameters.Add("@ToCurrencyId", SqlDbType.Int).Value = currencyExchange.ToCurrencyId;
                dbObject.Cmd.Parameters.Add("@ExchangeRate", SqlDbType.Decimal).Value = currencyExchange.ExchangeRate;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = currencyExchange.CreatedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "Data already added";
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

        public QueryResult Update(int ceid,decimal exchangeRate, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_CurrencyExchange_Upd";
                dbObject.Cmd.Parameters.Add("@CEID", SqlDbType.Int).Value = ceid;
                dbObject.Cmd.Parameters.Add("@ExchangeRate", SqlDbType.Decimal).Value = exchangeRate;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();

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
        
        
    }
}

