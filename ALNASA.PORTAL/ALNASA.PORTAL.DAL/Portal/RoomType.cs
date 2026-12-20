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
    public class RoomType
    {
        
        DBObject dbObject = null;
        public RoomType()
        { dbObject = new DBObject(); }

        public QueryResult Save(tRoomTypes roomType)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomType_Save";
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.Int).Value = roomType.RoomTypeId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = roomType.CompanyId;
                dbObject.Cmd.Parameters.Add("@RoomTypeEn", SqlDbType.NVarChar).Value = roomType.RoomTypeEn;
                dbObject.Cmd.Parameters.Add("@RoomTypeAR", SqlDbType.NVarChar).Value = roomType.RoomTypeAR;
                dbObject.Cmd.Parameters.Add("@NoOfBeds", SqlDbType.Int).Value = roomType.NoOfBeds;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = roomType.Description;
                dbObject.Cmd.Parameters.Add("@RoomViewId", SqlDbType.NVarChar).Value = roomType.RoomViewId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomTypeAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.RoomType.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomType.Save";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomType_SelById";
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tRoomTypes roomType = new tRoomTypes();
                roomType = oDs.Tables[0].ToList<tRoomTypes>()[0];
                queryResult.OtherData = roomType;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.RoomType.GetDataById";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomType_Del";
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomTypeHasData;
                    queryResult.ErrorFunction = " Portal.DAL.RoomType.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Portal.RoomTypeHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.RoomType.Delete";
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
                dbObject.Cmd.CommandText = "Portal.USP_RoomType_Status";
                dbObject.Cmd.Parameters.Add("@RoomTypeId", SqlDbType.Int).Value = id;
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
        public DataSet GetRoomTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_RoomType_SellAll";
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

