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
    public class Hotel
    {
        
        DBObject dbObject = null;
        public Hotel()
        { dbObject = new DBObject(); }

        public QueryResult Save(tHotels hotel)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_Save";
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = hotel.HotelId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = hotel.CompanyId;
                dbObject.Cmd.Parameters.Add("@HotelTypeId", SqlDbType.Int).Value = hotel.HotelTypeId;
                dbObject.Cmd.Parameters.Add("@HotelNameEn", SqlDbType.NVarChar).Value = hotel.HotelNameEn;
                dbObject.Cmd.Parameters.Add("@HotelNameAr", SqlDbType.NVarChar).Value = hotel.HotelNameAr;
                dbObject.Cmd.Parameters.Add("@StartContractDate", SqlDbType.NVarChar).Value = hotel.StartContractDate;
                dbObject.Cmd.Parameters.Add("@EndContractDate", SqlDbType.NVarChar).Value = hotel.EndContractDate;
                dbObject.Cmd.Parameters.Add("@CheckInTime", SqlDbType.NVarChar).Value = hotel.CheckInTime;
                dbObject.Cmd.Parameters.Add("@CheckOutTime", SqlDbType.NVarChar).Value = hotel.CheckOutTime;
                dbObject.Cmd.Parameters.Add("@MinimumStay", SqlDbType.Int).Value = hotel.MinimumStay;
                dbObject.Cmd.Parameters.Add("@MaximumStay", SqlDbType.Int).Value = hotel.MaximumStay;
                dbObject.Cmd.Parameters.Add("@StarRating", SqlDbType.Int).Value = hotel.StarRating;
                dbObject.Cmd.Parameters.Add("@HotelEmailId", SqlDbType.NVarChar).Value = hotel.HotelEmailId;
                dbObject.Cmd.Parameters.Add("@HotelInfo", SqlDbType.NVarChar).Value = hotel.HotelInfo;
                dbObject.Cmd.Parameters.Add("@LocationInfo", SqlDbType.NVarChar).Value = hotel.LocationInfo;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = hotel.CountryId;
                dbObject.Cmd.Parameters.Add("@CityId", SqlDbType.Int).Value = hotel.CityId;
                dbObject.Cmd.Parameters.Add("@HotelAmenities", SqlDbType.NVarChar).Value = hotel.HotelAmenities;
                dbObject.Cmd.Parameters.Add("@HotelAddress", SqlDbType.NVarChar).Value = hotel.HotelAddress;
                dbObject.Cmd.Parameters.Add("@PostalCode", SqlDbType.NVarChar).Value = hotel.PostalCode;
                dbObject.Cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar).Value = hotel.PhoneNo;
                dbObject.Cmd.Parameters.Add("@ThumbImage", SqlDbType.NVarChar).Value = hotel.ThumbImage;
                dbObject.Cmd.Parameters.Add("@HotelImage", SqlDbType.NVarChar).Value = hotel.HotelImage;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.Hotel.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.Hotel.Save";
            }
            return queryResult;
        }

        public QueryResult Update(int hotelId, string thumbImage,string hotelImage)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_Update";
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = hotelId;
                dbObject.Cmd.Parameters.Add("@ThumbImage", SqlDbType.NVarChar).Value = thumbImage;
                dbObject.Cmd.Parameters.Add("@HotelImage", SqlDbType.NVarChar).Value = hotelImage;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomDetail.Update";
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
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_SelById";
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tHotels Hotel = new tHotels();
                Hotel = oDs.Tables[0].ToList<tHotels>()[0];
                Hotel.Attachments = oDs.Tables[1].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = Hotel;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.Hotel.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_Del";
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelHasData;
                    queryResult.ErrorFunction = " Portal.DAL.Hotel.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.Hotel.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_Status";
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = id;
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
        public DataSet GetHotels(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Hotel_SellAll";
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

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int hotelId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.New && q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Portal].[USP_HotelAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.Int).Value = hotelId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Portal].[USP_HotelAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@HAID", SqlDbType.Int).Value = attachment.AID;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.Hotel.Save";
            }
            return queryResult;
        }
    }
}

