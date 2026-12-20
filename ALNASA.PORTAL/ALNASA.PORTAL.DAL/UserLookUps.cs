using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using System.Data;

namespace ALNASA.PORTAL.DAL
{
    public class UserLookUps
    {
        DBObject dbObject = null;
        public UserLookUps()
        {
            dbObject = new DBObject();
        }

        public QueryResult Save(BOL.UserLookUps userLookUp)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();
                dbObject.Cmd.CommandText = "USP_UserLookUps_Save";
                dbObject.Cmd.Parameters.Add("@ID", SqlDbType.Int).Value = userLookUp.ID;
                dbObject.Cmd.Parameters.Add("@DisplayNameEn", SqlDbType.NVarChar).Value = userLookUp.DisplayNameEn;
                dbObject.Cmd.Parameters.Add("@SequenceNo", SqlDbType.Int).Value = userLookUp.SequenceNo;
                dbObject.Cmd.Parameters.Add("@ParentId", SqlDbType.Int).Value = userLookUp.ParentId;

                dbObject.Cmd.Parameters.Add("@User", SqlDbType.NVarChar).Value = userLookUp.CreatedBy;
                queryResult.ErrorNo = 0;
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "Name Already Exists";
                    queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.UserLookUps.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.UserLookUps.Save";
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
                dbObject.Cmd.CommandText = "USP_UserLookUps_SelById";
                dbObject.Cmd.Parameters.Add("@ID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                BOL.UserLookUps userLookUp = oDs.Tables[0].ToList<BOL.UserLookUps>()[0];
                queryResult.OtherData = userLookUp;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.GetDataById";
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
                dbObject.Cmd.CommandText = "USP_UserLookUps_Del";
                dbObject.Cmd.Parameters.Add("@ID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "LookUp is in use, cannot be deleted.";
                    queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.UserLookUps";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "LookUp is in use, cannot be deleted.";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.UserLookUps.Delete";
            }
            return queryResult;
        }
    }
}
