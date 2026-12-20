using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.HR;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.HR
{
    public class JobTitle
    {
        
        DBObject dbObject = null;
        public JobTitle()
        { dbObject = new DBObject(); }

        public QueryResult Save(tJobTitles jobTitle)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_JobTitle_Save";
                dbObject.Cmd.Parameters.Add("@JobTitleId", SqlDbType.Int).Value = jobTitle.JobTitleId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = jobTitle.CompanyId;
                dbObject.Cmd.Parameters.Add("@JobTitleEn", SqlDbType.NVarChar).Value = jobTitle.JobTitleEn;
                dbObject.Cmd.Parameters.Add("@JobTitleAR", SqlDbType.NVarChar).Value = jobTitle.JobTitleAR;
                dbObject.Cmd.Parameters.Add("@JobDescription", SqlDbType.NVarChar).Value = jobTitle.JobDescription;
                dbObject.Cmd.Parameters.Add("@EssentialDuties", SqlDbType.NVarChar).Value = jobTitle.EssentialDuties;
                dbObject.Cmd.Parameters.Add("@EducationRequirements", SqlDbType.NVarChar).Value = jobTitle.EducationRequirements;
                dbObject.Cmd.Parameters.Add("@WorkExperience", SqlDbType.NVarChar).Value = jobTitle.WorkExperience;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.JobTitleAlreadyExists;
                    queryResult.ErrorFunction = " HR.DAL.JobTitle.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.JobTitle.Save";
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
                dbObject.Cmd.CommandText = "HR.USP_JobTitle_SelById";
                dbObject.Cmd.Parameters.Add("@JobTitleId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tJobTitles jobTitle = new tJobTitles();
                jobTitle = oDs.Tables[0].ToList<tJobTitles>()[0];
                queryResult.OtherData = jobTitle;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.JobTitle.GetDataById";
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
                dbObject.Cmd.CommandText = "HR.USP_JobTitle_Del";
                dbObject.Cmd.Parameters.Add("@JobTitleId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.JobTitleHasData;
                    queryResult.ErrorFunction = " HR.DAL.JobTitle.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_HR.JobTitleHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.JobTitle.Delete";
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
                dbObject.Cmd.CommandText = "HR.USP_JobTitle_Status";
                dbObject.Cmd.Parameters.Add("@JobTitleId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "HR.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetJobTitles(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_JobTitle_SellAll";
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

