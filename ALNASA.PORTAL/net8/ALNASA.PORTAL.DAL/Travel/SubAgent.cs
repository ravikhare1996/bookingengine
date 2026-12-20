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
    public class SubAgent
    {
        
        DBObject dbObject = null;
        public SubAgent()
        { dbObject = new DBObject(); }

        public QueryResult Save(tSubAgents customer)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_Save";
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = customer.SubAgentId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = customer.CompanyId;
                dbObject.Cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;
                dbObject.Cmd.Parameters.Add("@SubAgentNameEn", SqlDbType.NVarChar).Value = customer.SubAgentNameEn;
                dbObject.Cmd.Parameters.Add("@SubAgentNameAR", SqlDbType.NVarChar).Value = customer.SubAgentNameAR;
                dbObject.Cmd.Parameters.Add("@CRNumber", SqlDbType.NVarChar).Value = customer.CRNumber;
                dbObject.Cmd.Parameters.Add("@CRExpiryDate", SqlDbType.NVarChar).Value = customer.CRExpiryDate;
                dbObject.Cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = customer.Address;
                dbObject.Cmd.Parameters.Add("@OverseasAddress", SqlDbType.NVarChar).Value = customer.OverseasAddress;
                dbObject.Cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar).Value = customer.ContactPerson;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = customer.Email;
                dbObject.Cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar).Value = customer.Mobile;
                dbObject.Cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = customer.Phone;
                dbObject.Cmd.Parameters.Add("@VATNumber", SqlDbType.NVarChar).Value = customer.VATNumber;
                dbObject.Cmd.Parameters.Add("@SponsorName", SqlDbType.NVarChar).Value = customer.SponsorName;
                dbObject.Cmd.Parameters.Add("@CreditLimit", SqlDbType.NVarChar).Value = customer.CreditLimit;
                dbObject.Cmd.Parameters.Add("@Discount", SqlDbType.NVarChar).Value = customer.Discount;
                dbObject.Cmd.Parameters.Add("@StateId", SqlDbType.Int).Value = customer.StateId;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = customer.CountryId;
                dbObject.Cmd.Parameters.Add("@BankName", SqlDbType.NVarChar).Value = customer.BankName;
                dbObject.Cmd.Parameters.Add("@IFSCCode", SqlDbType.NVarChar).Value = customer.IFSCCode;
                dbObject.Cmd.Parameters.Add("@Branch", SqlDbType.NVarChar).Value = customer.Branch;
                dbObject.Cmd.Parameters.Add("@AccountHolderName", SqlDbType.NVarChar).Value = customer.AccountHolderName;
                dbObject.Cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar).Value = customer.AccountNo;
                if (customer.SubAgentId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = customer.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = customer.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SubAgentAlreadyExists;
                    queryResult.ErrorFunction = " Travel.DAL.SubAgent.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.SubAgent.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int customerId,int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q=>q.New && q.Deleted==false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Umrah].[USP_SubAgentAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = customerId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Umrah].[USP_SubAgentAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@CAId", SqlDbType.Int).Value = attachment.AID;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.commitTrans();
                queryResult.ErrorNo = 0;
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.SubAgent.Save";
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
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_SelById";
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tSubAgents customer = new tSubAgents();
                customer = oDs.Tables[0].ToList<tSubAgents>()[0];
                customer.Attachments = oDs.Tables[1].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = customer;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.SubAgent.GetDataById";
            }
            return queryResult;
        }

        public tSubAgents GetDataByLedgerId(int Id)
        {
            tSubAgents cust = new tSubAgents();
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_SelByLedgerId";
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                cust = oDs.Tables[0].ToList<tSubAgents>()[0];

                queryResult.OtherData = cust;


            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.SubAgent.GetDataByLedgerId";
            }
            return cust;
        }

        public QueryResult Delete(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_Del";
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SubAgentHasData;
                    queryResult.ErrorFunction = " Travel.DAL.SubAgent.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.SubAgentHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.SubAgent.Delete";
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
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_Status";
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Travel.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }

        public DataSet GetSubAgents(int companyId,string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_SellAll";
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

        public QueryResult CheckSubAgentCreditLimit(int customerId,decimal total)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_SubAgent_Check_CreditLimit";
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = customerId;
                dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = total;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.OtherData = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Travel.DAL.Item.GetSubAgentBalance";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Travel.DAL.Item.GetSubAgentBalance";
            }
            return queryResult;
        }
    }
}

