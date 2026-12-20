using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Admin
{
    public class TermsAndCondition
    {
        
        DBObject dbObject = null;
        public TermsAndCondition()
        { dbObject = new DBObject(); }

        public QueryResult Save(tTermsAndConditions terms)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_TermsAndCondition_Save";
                dbObject.Cmd.Parameters.Add("@TACID", SqlDbType.Int).Value = terms.TACID;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = terms.CompanyId;
                dbObject.Cmd.Parameters.Add("@ForId", SqlDbType.Int).Value = terms.ForId;
                dbObject.Cmd.Parameters.Add("@TermsAndConditionEn", SqlDbType.NVarChar).Value = terms.TermsAndConditionEn;
                dbObject.Cmd.Parameters.Add("@TermsAndConditionAR", SqlDbType.NVarChar).Value = terms.TermsAndConditionAR;
                dbObject.Cmd.Parameters.Add("@TextBold", SqlDbType.Int).Value = terms.TextBold;
                dbObject.Cmd.Parameters.Add("@SequenceNo", SqlDbType.NVarChar).Value = terms.SequenceNo;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Admin.TermsAndConditionAlreadyExists;
                    queryResult.ErrorFunction = " Admin.DAL.TermsAndCondition.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.TermsAndCondition.Save";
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
                dbObject.Cmd.CommandText = "Admin.USP_TermsAndCondition_SelById";
                dbObject.Cmd.Parameters.Add("@TACID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tTermsAndConditions terms = new tTermsAndConditions();
                terms = oDs.Tables[0].ToList<tTermsAndConditions>()[0];
                queryResult.OtherData = terms;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Admin.DAL.TermsAndCondition.GetDataById";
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
                dbObject.Cmd.CommandText = "Admin.USP_TermsAndCondition_Del";
                dbObject.Cmd.Parameters.Add("@TACID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_Admin.TermsAndConditionHasData;
                    queryResult.ErrorFunction = " Admin.DAL.TermsAndCondition.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_Admin.TermsAndConditionHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.TermsAndCondition.Delete";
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
                dbObject.Cmd.CommandText = "Admin.USP_TermsAndCondition_Status";
                dbObject.Cmd.Parameters.Add("@TACID", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Admin.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetTermsAndConditions(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_TermsAndCondition_SellAll";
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

