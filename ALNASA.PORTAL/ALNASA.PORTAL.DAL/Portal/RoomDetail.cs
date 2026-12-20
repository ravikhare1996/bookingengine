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
    public class RoomDetail
    {
        
        DBObject dbObject = null;
        public RoomDetail()
        { dbObject = new DBObject(); }

        public QueryResult Save(tRoomDetails RoomDetail)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_Save";
                dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = RoomDetail.RoomDetailId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = RoomDetail.CompanyId;
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.NVarChar).Value = RoomDetail.HotelId;
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.NVarChar).Value = RoomDetail.RoomTypeId;
                dbObject.Cmd.Parameters.Add("@RoomDescription", SqlDbType.NVarChar).Value = RoomDetail.RoomDescription;
                dbObject.Cmd.Parameters.Add("@RoomCancellationPolicy", SqlDbType.NVarChar).Value = RoomDetail.RoomCancellationPolicy;
                dbObject.Cmd.Parameters.Add("@RoomImage", SqlDbType.NVarChar).Value = RoomDetail.RoomImage;
                dbObject.Cmd.Parameters.Add("@RoomAmenity", SqlDbType.NVarChar).Value = RoomDetail.RoomAmenity;
                dbObject.Cmd.Parameters.Add("@RoomPrice", SqlDbType.Decimal).Value = RoomDetail.RoomPrice;
                dbObject.Cmd.Parameters.Add("@RoomTax", SqlDbType.Decimal).Value = RoomDetail.RoomTax;
                dbObject.Cmd.Parameters.Add("@SmokingPreference", SqlDbType.Bit).Value = RoomDetail.SmokingPreference;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == -2)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomDetailAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.RoomDetail.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomDetail.Save";
            }
            return queryResult;
        }

        public QueryResult Update(int roomDetailId, string imagePath)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_Update";
                dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = roomDetailId;
                dbObject.Cmd.Parameters.Add("@RoomImage", SqlDbType.NVarChar).Value = imagePath;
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_SelById";
                dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tRoomDetails RoomDetail = new tRoomDetails();
                RoomDetail = oDs.Tables[0].ToList<tRoomDetails>()[0];
                RoomDetail.Attachments = oDs.Tables[1].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = RoomDetail;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomDetail.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_Del";
                dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomDetailHasData;
                    queryResult.ErrorFunction = " Portal.DAL.RoomDetail.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomDetailHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.RoomDetail.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_Status";
                dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = id;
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
        public DataSet GetRoomDetails(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomDetail_SellAll";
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

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int roomDetailId, int userId)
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
                    dbObject.Cmd.CommandText = "[Portal].[USP_RoomDetailAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = roomDetailId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Portal].[USP_RoomDetailAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@RoomDetailId", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = "Portal.DAL.RoomDetail.Save";
            }
            return queryResult;
        }
    }
}

