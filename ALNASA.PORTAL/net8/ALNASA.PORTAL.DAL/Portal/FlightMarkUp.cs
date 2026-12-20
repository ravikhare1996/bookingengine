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
    public class FlightMarkUp
    {
        
        DBObject dbObject = null;
        public FlightMarkUp()
        { dbObject = new DBObject(); }

        public QueryResult Save(tFlightMarkUps markup)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_FlightMarkUp_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = markup.CompanyId;
                dbObject.Cmd.Parameters.Add("@UserTypeId", SqlDbType.Int).Value = markup.UserTypeId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = markup.AgentId;
                dbObject.Cmd.Parameters.Add("@B2CId", SqlDbType.Int).Value = markup.B2CId;
                dbObject.Cmd.Parameters.Add("@AirlineId", SqlDbType.Int).Value = markup.AirlineId;
                dbObject.Cmd.Parameters.Add("@MarkUpType", SqlDbType.Int).Value = markup.MarkUpType;
                dbObject.Cmd.Parameters.Add("@MarkUpValue", SqlDbType.Decimal).Value = markup.MarkUpValue;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = markup.CreatedBy;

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

        public QueryResult Update(int fmid,decimal markUpValue,int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_FlightMarkUp_Upd";
                dbObject.Cmd.Parameters.Add("@FMID", SqlDbType.Int).Value = fmid;
                dbObject.Cmd.Parameters.Add("@MarkUpValue", SqlDbType.Decimal).Value = markUpValue;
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

        public QueryResult Delete(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_FlightMarkUp_Del";
                dbObject.Cmd.Parameters.Add("@FMID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.AgentHasData;
                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.AgentHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.agent.Delete";
            }
            return queryResult;
        }
        
    }
}

