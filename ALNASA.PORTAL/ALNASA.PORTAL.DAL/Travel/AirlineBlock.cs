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
    public class AirlineBlock
    {

        DBObject dbObject = null;
        public AirlineBlock()
        { dbObject = new DBObject(); }

        public QueryResult Save(tAirlineBlocks airlineBlock)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_AirlineBlock_Save";
                dbObject.Cmd.Parameters.Add("@ABID", SqlDbType.Int).Value = airlineBlock.ABID;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = airlineBlock.CompanyId;
                dbObject.Cmd.Parameters.Add("@BookingDate", SqlDbType.NVarChar).Value = airlineBlock.BookingDate;
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = airlineBlock.SupplierId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = airlineBlock.AgentId;
                dbObject.Cmd.Parameters.Add("@LocationId", SqlDbType.Int).Value = airlineBlock.LocationId;
                dbObject.Cmd.Parameters.Add("@Sector", SqlDbType.NVarChar).Value = airlineBlock.Sector;
                dbObject.Cmd.Parameters.Add("@Days", SqlDbType.Int).Value = airlineBlock.Days;
                dbObject.Cmd.Parameters.Add("@AirlineId", SqlDbType.Int).Value = airlineBlock.AirlineId;
                dbObject.Cmd.Parameters.Add("@PNRNo", SqlDbType.NVarChar).Value = airlineBlock.PNRNo;
                dbObject.Cmd.Parameters.Add("@Seats", SqlDbType.Int).Value = airlineBlock.Seats;
                dbObject.Cmd.Parameters.Add("@GoingDate", SqlDbType.NVarChar).Value = airlineBlock.GoingDate;
                dbObject.Cmd.Parameters.Add("@ReturnDate", SqlDbType.NVarChar).Value = airlineBlock.ReturnDate;
                dbObject.Cmd.Parameters.Add("@Fare", SqlDbType.Decimal).Value = airlineBlock.Fare;
                dbObject.Cmd.Parameters.Add("@FirstTimeLimit", SqlDbType.NVarChar).Value = airlineBlock.FirstTimeLimit;
                dbObject.Cmd.Parameters.Add("@FirstEMDAmount", SqlDbType.Decimal).Value = airlineBlock.FirstEMDAmount;
                dbObject.Cmd.Parameters.Add("@SecondTimeLimit", SqlDbType.NVarChar).Value = airlineBlock.SecondTimeLimit;
                dbObject.Cmd.Parameters.Add("@SecondEMDAmount", SqlDbType.Decimal).Value = airlineBlock.SecondEMDAmount;
                dbObject.Cmd.Parameters.Add("@ThirdTimeLimit", SqlDbType.NVarChar).Value = airlineBlock.ThirdTimeLimit;
                dbObject.Cmd.Parameters.Add("@TotalPaid", SqlDbType.Decimal).Value = airlineBlock.TotalPaid;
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
                queryResult.ErrorFunction = " Travel.DAL.airlineBlock.Save";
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
                dbObject.Cmd.CommandText = "Travel.USP_AirlineBlock_SelById";
                dbObject.Cmd.Parameters.Add("@ABID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tAirlineBlocks AirlineBlock = new tAirlineBlocks();
                AirlineBlock = oDs.Tables[0].ToList<tAirlineBlocks>()[0];
                queryResult.OtherData = AirlineBlock;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.airlineBlock.GetDataById";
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
                dbObject.Cmd.CommandText = "Travel.USP_AirlineBlock_Del";
                dbObject.Cmd.Parameters.Add("@ABID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Travel.AirlineBlockHasData;
                    queryResult.ErrorFunction = " Travel.DAL.airlineBlock.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Travel.AirlineBlockHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.airlineBlock.Delete";
            }
            return queryResult;
        }

        public DataSet GetAirlineBlocks(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_AirlineBlock_SellAll";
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

