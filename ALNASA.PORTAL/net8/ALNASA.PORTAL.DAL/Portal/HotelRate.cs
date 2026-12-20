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
    public class HotelRate
    {
        
        DBObject dbObject = null;
        public HotelRate()
        { dbObject = new DBObject(); }

        public QueryResult Save(tHotelRates HotelRate)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_HotelRate_Save";
                dbObject.Cmd.Parameters.Add("@HotelRateId", SqlDbType.Int).Value = HotelRate.HotelRateId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = HotelRate.CompanyId;
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.NVarChar).Value = HotelRate.HotelId;
                dbObject.Cmd.Parameters.Add("@HotelSeasonId", SqlDbType.NVarChar).Value = HotelRate.HotelSeasonId;
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.NVarChar).Value = HotelRate.RoomTypeId;
                dbObject.Cmd.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = HotelRate.FromDate;
                dbObject.Cmd.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = HotelRate.ToDate;
                dbObject.Cmd.Parameters.Add("@RoomPrice", SqlDbType.NVarChar).Value = HotelRate.RoomPrice;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == -2)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelRateAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.HotelRate.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.HotelRate.Save";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelRate_SelById";
                dbObject.Cmd.Parameters.Add("@HotelRateId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tHotelRates HotelRate = new tHotelRates();
                HotelRate = oDs.Tables[0].ToList<tHotelRates>()[0];
                queryResult.OtherData = HotelRate;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.HotelRate.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelRate_Del";
                dbObject.Cmd.Parameters.Add("@HotelRateId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelRateHasData;
                    queryResult.ErrorFunction = " Portal.DAL.HotelRate.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelRateHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.HotelRate.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelRate_Status";
                dbObject.Cmd.Parameters.Add("@HotelRateId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Portal.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetHotelRates(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_HotelRate_SellAll";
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

