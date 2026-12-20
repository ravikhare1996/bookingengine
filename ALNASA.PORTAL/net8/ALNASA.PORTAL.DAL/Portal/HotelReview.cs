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
    public class HotelReview
    {
        
        DBObject dbObject = null;
        public HotelReview()
        { dbObject = new DBObject(); }

        public QueryResult Save(tHotelReviews HotelReview)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_HotelReview_Save";
                dbObject.Cmd.Parameters.Add("@HotelReviewId", SqlDbType.Int).Value = HotelReview.HotelReviewId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = HotelReview.CompanyId;
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.NVarChar).Value = HotelReview.HotelId;
                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = HotelReview.UserName;
                dbObject.Cmd.Parameters.Add("@PostedDate", SqlDbType.NVarChar).Value = HotelReview.PostedDate;
                dbObject.Cmd.Parameters.Add("@ReviewTitle", SqlDbType.NVarChar).Value = HotelReview.ReviewTitle;
                dbObject.Cmd.Parameters.Add("@ReviewRating", SqlDbType.NVarChar).Value = HotelReview.ReviewRating;
                dbObject.Cmd.Parameters.Add("@ReviewPosition", SqlDbType.NVarChar).Value = HotelReview.ReviewPosition;
                dbObject.Cmd.Parameters.Add("@ReviewDescription", SqlDbType.NVarChar).Value = HotelReview.ReviewDescription;
                dbObject.Cmd.Parameters.Add("@ReviewImage", SqlDbType.NVarChar).Value = HotelReview.ReviewImage;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelReviewAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.HotelReview.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.HotelReview.Save";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelReview_SelById";
                dbObject.Cmd.Parameters.Add("@HotelReviewId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tHotelReviews HotelReview = new tHotelReviews();
                HotelReview = oDs.Tables[0].ToList<tHotelReviews>()[0];
                queryResult.OtherData = HotelReview;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.HotelReview.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelReview_Del";
                dbObject.Cmd.Parameters.Add("@HotelReviewId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelReviewHasData;
                    queryResult.ErrorFunction = " Portal.DAL.HotelReview.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.HotelReviewHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.HotelReview.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_HotelReview_Status";
                dbObject.Cmd.Parameters.Add("@HotelReviewId", SqlDbType.Int).Value = id;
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
        public DataSet GetHotelReviews(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_HotelReview_SellAll";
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

