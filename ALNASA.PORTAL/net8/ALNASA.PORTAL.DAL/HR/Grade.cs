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
    public class Grade
    {
        
        DBObject dbObject = null;
        public Grade()
        { dbObject = new DBObject(); }

        public QueryResult Save(tGrades jobTitle)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Grade_Save";
                dbObject.Cmd.Parameters.Add("@GradeId", SqlDbType.Int).Value = jobTitle.GradeId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = jobTitle.CompanyId;
                dbObject.Cmd.Parameters.Add("@GradeEn", SqlDbType.NVarChar).Value = jobTitle.GradeEn;
                dbObject.Cmd.Parameters.Add("@GradeAR", SqlDbType.NVarChar).Value = jobTitle.GradeAR;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = jobTitle.Description;
                dbObject.Cmd.Parameters.Add("@MinimumSalary", SqlDbType.NVarChar).Value = jobTitle.MinimumSalary;
                dbObject.Cmd.Parameters.Add("@MaximumSalary", SqlDbType.NVarChar).Value = jobTitle.MaximumSalary;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.GradeAlreadyExists;
                    queryResult.ErrorFunction = " HR.DAL.Grade.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Grade.Save";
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
                dbObject.Cmd.CommandText = "HR.USP_Grade_SelById";
                dbObject.Cmd.Parameters.Add("@GradeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tGrades jobTitle = new tGrades();
                jobTitle = oDs.Tables[0].ToList<tGrades>()[0];
                queryResult.OtherData = jobTitle;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.Grade.GetDataById";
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
                dbObject.Cmd.CommandText = "HR.USP_Grade_Del";
                dbObject.Cmd.Parameters.Add("@GradeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.GradeHasData;
                    queryResult.ErrorFunction = " HR.DAL.Grade.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_HR.GradeHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.Grade.Delete";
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
                dbObject.Cmd.CommandText = "HR.USP_Grade_Status";
                dbObject.Cmd.Parameters.Add("@GradeId", SqlDbType.Int).Value = id;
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
        public DataSet GetGrades(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_Grade_SellAll";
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

