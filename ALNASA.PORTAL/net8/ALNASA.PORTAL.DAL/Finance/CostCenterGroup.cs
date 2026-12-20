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
    public class CostCenterGroup
    {
        DBObject dbObject = null;
        public CostCenterGroup()
        {
            dbObject = new DBObject();
        }

        public QueryResult SaveGroup(tCostCenterGroups ccGroup)
        {
            QueryResult queryResult = new QueryResult();
            try
            {

                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterGroup_Save";
                dbObject.Cmd.Parameters.Add("@CCGroupId", SqlDbType.Int).Value = ccGroup.CCGroupId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = ccGroup.CompanyID;
                dbObject.Cmd.Parameters.Add("@CCGroupName", SqlDbType.NVarChar).Value = ccGroup.CCGroupName;
                dbObject.Cmd.Parameters.Add("@ParentID", SqlDbType.NVarChar).Value = ccGroup.ParentID;
                if (ccGroup.CCGroupId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = ccGroup.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = ccGroup.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.ChartAlreadyExists;
                    queryResult.ErrorFunction = " Finance.DAL.CostCenterGroup.SaveGroup";
                }
                queryResult.OtherData = ""; 
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.CostCenterGroup.SaveGroup";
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
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterGroup_SelById";
                dbObject.Cmd.Parameters.Add("@CCGroupId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tCostCenterGroups>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.CostCenterGroup.GetDataById";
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
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterGroup_Del";
                dbObject.Cmd.Parameters.Add("@CCGroupId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.GroupHasData;
                    queryResult.ErrorFunction = " Finance.DAL.CostCenterGroup.Delete";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.GroupHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.CostCenterGroup.Delete";
            }
            return queryResult;
        }


        public DataTable GetCostCenterGroupList(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenterGroup_SelAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
            }
            catch (Exception ex)
            {
            }
            return oDt;
        }

        public DataTable GetCostCenterList(int companyId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_CostCenter_SellAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
            }
            catch (Exception ex)
            {
            }
            return oDt;
        }
    }
}
