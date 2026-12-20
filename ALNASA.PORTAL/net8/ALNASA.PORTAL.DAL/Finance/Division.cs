using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.DAL.Finance
{
    public class Division
    {
        DBObject dbObject = null;
        public Division()
        {
            dbObject = new DBObject();
        }
        public QueryResult Save(tDivisions division)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Division_Save";
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = division.DivisionId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = division.CompanyId;
                dbObject.Cmd.Parameters.Add("@DIVDivisionName", SqlDbType.NVarChar).Value = division.DIVDivisionName;
                dbObject.Cmd.Parameters.Add("@DIVDescription", SqlDbType.NVarChar).Value = division.DIVDescription;
                dbObject.Cmd.Parameters.Add("@CCGroupId", SqlDbType.Int).Value = division.CCGroupId;
                if (division.DivisionId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = division.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = division.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.DivisionAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Division.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Division.Save";
            }
            return queryResult;
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            DataSet oDs = new DataSet();

            dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
            dbObject.Cmd.CommandText = "Admin.USP_MVCGridData";
            dbObject.Cmd.Parameters.Add("@FunctionWithParrams", SqlDbType.NVarChar).Value = gridParram.FunctionDetails;
            dbObject.Cmd.Parameters.Add("@StartIndex", SqlDbType.Int).Value = gridParram.StartIndex;
            dbObject.Cmd.Parameters.Add("@EndIndex", SqlDbType.Int).Value = gridParram.EndIndex;
            dbObject.Cmd.Parameters.Add("@OrderByColumn", SqlDbType.VarChar).Value = gridParram.OrderByColumn;
            dbObject.Cmd.Parameters.Add("@Where", SqlDbType.VarChar).Value = gridParram.WhereColumn;
            if (gridParram.SearchValue == null)
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = DBNull.Value;
            else
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = gridParram.SearchValue;
            dbObject.Cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = gridParram.Flag;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Division_SelById";
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tDivisions>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Division.GetDataById";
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
                dbObject.Cmd.CommandText = "Finance.USP_Division_Del";
                dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.DivisionHasData;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Division.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.DivisionHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Division.Delete";
            }
            return queryResult;
        }
    }
}
