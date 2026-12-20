using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Travel
{
    public class AirLine
    {
        
        DBObject dbObject = null;
        public AirLine()
        { dbObject = new DBObject(); }

        public QueryResult Save(tAirLines roomType)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_AirLine_Save";
                dbObject.Cmd.Parameters.Add("@AirLineId", SqlDbType.Int).Value = roomType.AirLineId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = roomType.CompanyId;
                dbObject.Cmd.Parameters.Add("@AirLineEn", SqlDbType.NVarChar).Value = roomType.AirLineEn;
                dbObject.Cmd.Parameters.Add("@AirLineAR", SqlDbType.NVarChar).Value = roomType.AirLineAR;
                dbObject.Cmd.Parameters.Add("@AirLineCode", SqlDbType.NVarChar).Value = roomType.AirLineCode;
                dbObject.Cmd.Parameters.Add("@Designator", SqlDbType.NVarChar).Value = roomType.Designator;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = roomType.Description;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Travel.AirLineAlreadyExists;
                    queryResult.ErrorFunction = " Travel.DAL.AirLine.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.AirLine.Save";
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
                dbObject.Cmd.CommandText = "Travel.USP_AirLine_SelById";
                dbObject.Cmd.Parameters.Add("@AirLineId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tAirLines roomType = new tAirLines();
                roomType = oDs.Tables[0].ToList<tAirLines>()[0];
                queryResult.OtherData = roomType;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.AirLine.GetDataById";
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
                dbObject.Cmd.CommandText = "Travel.USP_AirLine_Del";
                dbObject.Cmd.Parameters.Add("@AirLineId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Travel.AirLineHasData;
                    queryResult.ErrorFunction = " Travel.DAL.AirLine.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Travel.AirLineHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.AirLine.Delete";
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
                dbObject.Cmd.CommandText = "Travel.USP_AirLine_Status";
                dbObject.Cmd.Parameters.Add("@AirLineId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Travel.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetAirLines(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_AirLine_SellAll";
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

