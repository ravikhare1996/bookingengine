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
    public class DocumentType
    {
        
        DBObject dbObject = null;
        public DocumentType()
        { dbObject = new DBObject(); }

        public QueryResult Save(tDocumentTypes jobTitle)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_DocumentType_Save";
                dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = jobTitle.DocumentTypeId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = jobTitle.CompanyId;
                dbObject.Cmd.Parameters.Add("@DocumentTypeEn", SqlDbType.NVarChar).Value = jobTitle.DocumentTypeEn;
                dbObject.Cmd.Parameters.Add("@DocumentTypeAR", SqlDbType.NVarChar).Value = jobTitle.DocumentTypeAR;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = jobTitle.Description;
                dbObject.Cmd.Parameters.Add("@Expiring", SqlDbType.Bit).Value = jobTitle.Expiring;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.DocumentTypeAlreadyExists;
                    queryResult.ErrorFunction = " HR.DAL.DocumentType.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.DocumentType.Save";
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
                dbObject.Cmd.CommandText = "HR.USP_DocumentType_SelById";
                dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tDocumentTypes jobTitle = new tDocumentTypes();
                jobTitle = oDs.Tables[0].ToList<tDocumentTypes>()[0];
                queryResult.OtherData = jobTitle;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " HR.DAL.DocumentType.GetDataById";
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
                dbObject.Cmd.CommandText = "HR.USP_DocumentType_Del";
                dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages_HR.DocumentTypeHasData;
                    queryResult.ErrorFunction = " HR.DAL.DocumentType.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages_HR.DocumentTypeHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "HR.DAL.DocumentType.Delete";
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
                dbObject.Cmd.CommandText = "HR.USP_DocumentType_Status";
                dbObject.Cmd.Parameters.Add("@DocumentTypeId", SqlDbType.Int).Value = id;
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
        public DataSet GetDocumentTypes(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "HR.USP_DocumentType_SellAll";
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

