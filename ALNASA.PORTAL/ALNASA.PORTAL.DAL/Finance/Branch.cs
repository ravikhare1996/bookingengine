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
    public class Branch
    {
        DBObject dbObject = null;
        public Branch()
        {
            dbObject = new DBObject();
        }
        public QueryResult Save(tBranches branch)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Branch_Save";
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branch.BranchId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = branch.CompanyId;
                dbObject.Cmd.Parameters.Add("@BranchNameEn", SqlDbType.NVarChar).Value = branch.BranchNameEn;
                dbObject.Cmd.Parameters.Add("@BranchNameAr", SqlDbType.NVarChar).Value = branch.BranchNameAr;
                dbObject.Cmd.Parameters.Add("@BranchAddress", SqlDbType.NVarChar).Value = branch.BranchAddress;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NText).Value = branch.Email;
                dbObject.Cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = branch.Phone;
                dbObject.Cmd.Parameters.Add("@Fax", SqlDbType.VarChar).Value = branch.Fax;
                if (branch.BranchId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = branch.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = branch.ModifiedBy;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Finance.BranchAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Branch.Save";
                }
                dbObject.commitTrans();


            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Branch.Save";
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
                dbObject.Cmd.CommandText = "Admin.USP_Branch_SelById";
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                queryResult.OtherData = oDs.Tables[0].ToList<tBranches>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Branch.GetDataById";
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
                dbObject.Cmd.CommandText = "Admin.USP_Branch_Del";
                dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Finance.BranchHasData;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Branch.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages_Finance.BranchHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Branch.Delete";
            }
            return queryResult;
        }
        public DataSet GetBranchs(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Branch_SellAll";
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

