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
    public class RoomMarkUp
    {
        
        DBObject dbObject = null;
        public RoomMarkUp()
        { dbObject = new DBObject(); }

        public QueryResult Save(tRoomMarkUps RoomMarkUp)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomMarkUp_Save";
                dbObject.Cmd.Parameters.Add("@RoomMarkUpId", SqlDbType.Int).Value = RoomMarkUp.RoomMarkUpId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = RoomMarkUp.CompanyId;
                dbObject.Cmd.Parameters.Add("@HotelId", SqlDbType.NVarChar).Value = RoomMarkUp.HotelId;
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.NVarChar).Value = RoomMarkUp.RoomTypeId;
                dbObject.Cmd.Parameters.Add("@MarkUpTypeId", SqlDbType.NVarChar).Value = RoomMarkUp.MarkUpTypeId;
                dbObject.Cmd.Parameters.Add("@RoomPrice", SqlDbType.NVarChar).Value = RoomMarkUp.RoomPrice;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomMarkUpAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.RoomMarkUp.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomMarkUp.Save";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomMarkUp_SelById";
                dbObject.Cmd.Parameters.Add("@RoomMarkUpId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tRoomMarkUps RoomMarkUp = new tRoomMarkUps();
                RoomMarkUp = oDs.Tables[0].ToList<tRoomMarkUps>()[0];
                queryResult.OtherData = RoomMarkUp;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomMarkUp.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomMarkUp_Del";
                dbObject.Cmd.Parameters.Add("@RoomMarkUpId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomMarkUpHasData;
                    queryResult.ErrorFunction = " Portal.DAL.RoomMarkUp.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomMarkUpHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.RoomMarkUp.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomMarkUp_Status";
                dbObject.Cmd.Parameters.Add("@RoomMarkUpId", SqlDbType.Int).Value = id;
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
        public DataSet GetRoomMarkUps(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomMarkUp_SellAll";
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

