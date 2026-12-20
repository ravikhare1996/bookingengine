using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.BOL;
using System.Data;
using Midwest.Security.RijndaelEncryptionAlg;


namespace ALNASA.PORTAL.DAL.Portal
{
    public class Agent
    {
        
        DBObject dbObject = null;
        public Agent()
        { dbObject = new DBObject(); }

        public QueryResult Save(tAgents agent)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();
                
                if (queryResult.ErrorNo == 0)
                {
                   
                    dbObject.Cmd.CommandText = "Portal.USP_Agent_Save";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agent.AgentId;
                    dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = agent.CompanyId;
                    dbObject.Cmd.Parameters.Add("@AgentName", SqlDbType.NVarChar).Value = agent.AgentName;
                    dbObject.Cmd.Parameters.Add("@LicenseNo", SqlDbType.NVarChar).Value = agent.LicenseNo;
                    dbObject.Cmd.Parameters.Add("@NatureOfBusiness", SqlDbType.NVarChar).Value = agent.NatureOfBusiness;
                    dbObject.Cmd.Parameters.Add("@OwnerFirstName", SqlDbType.NVarChar).Value = agent.OwnerFirstName;
                    dbObject.Cmd.Parameters.Add("@OwnerLastName", SqlDbType.NVarChar).Value = agent.OwnerLastName;
                    dbObject.Cmd.Parameters.Add("@MobileNo", SqlDbType.NVarChar).Value = agent.MobileNo;
                    dbObject.Cmd.Parameters.Add("@Designation", SqlDbType.NVarChar).Value = agent.Designation;
                    dbObject.Cmd.Parameters.Add("@IATANo", SqlDbType.NVarChar).Value = agent.IATANo;
                    dbObject.Cmd.Parameters.Add("@ReservationEmail", SqlDbType.NVarChar).Value = agent.ReservationEmail;
                    dbObject.Cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = agent.Address;
                    dbObject.Cmd.Parameters.Add("@Website", SqlDbType.NVarChar).Value = agent.Website;
                    dbObject.Cmd.Parameters.Add("@ZipCode", SqlDbType.NVarChar).Value = agent.ZipCode;
                    dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = agent.CountryId;
                    dbObject.Cmd.Parameters.Add("@StateId", SqlDbType.Int).Value = agent.StateId;
                    dbObject.Cmd.Parameters.Add("@City", SqlDbType.NVarChar).Value = agent.City;
                    dbObject.Cmd.Parameters.Add("@MBV", SqlDbType.Int).Value = agent.MBV;
                    dbObject.Cmd.Parameters.Add("@PanNumber", SqlDbType.NVarChar).Value = agent.PanNumber;
                    dbObject.Cmd.Parameters.Add("@NameAsPerPan", SqlDbType.NVarChar).Value = agent.NameAsPerPan;
                    dbObject.Cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = agent.StatusId;
                    //dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = agent.AgentUserName;
                    //dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = 
                    if (agent.AgentId == 0)
                        dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = agent.UserId;
                    else
                        dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = agent.UserId;

                    queryResult.ErrorNo = 0;
                   
                    queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                    int agentId = queryResult.RecordId;

                    if (queryResult.RecordId == 0)
                    {
                        queryResult.ErrorNo = -1;
                        queryResult.ErrorDesc = BOL.Resources.Messages.AgentAlreadyExists;
                        queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                    }
                    else {
                        if (agent.AgentId == 0)
                        {
                            int userRoleId = new Admin.UserRole().GetAgentUserRole(agent.CompanyId);
                            if (userRoleId > 0)
                            {
                                BOL.Admin.tUsers user = new BOL.Admin.tUsers();
                                user.CompanyId = agent.CompanyId;
                                user.UserId = 0;
                                user.UserType = "General";
                                user.UserRoleId = userRoleId;
                                user.UserName = agent.AgentUserName;
                                user.FullName = agent.AgentName;
                                user.Email = agent.ReservationEmail;
                                user.Password = RijndaelEncryption.Encrypt(agent.AgentPassword);
                                user.Module = "Agent";
                                //creating agent user
                                dbObject.Cmd.CommandText = "Admin.USP_User_Save";
                                dbObject.Cmd.Parameters.Clear();
                                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = user.CompanyId;
                                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                                dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = user.UserType;
                                dbObject.Cmd.Parameters.Add("@ReferenceId", SqlDbType.Int).Value = agentId;
                                dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = user.UserRoleId;
                                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = user.UserName;
                                dbObject.Cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = user.FullName;
                                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;
                                dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = user.Password;
                                dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = user.Module;
                                queryResult.ErrorNo = 0;
                                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                                //update user status if register user
                                if (agent.StatusId == 0)
                                {
                                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                                    dbObject.Cmd.Parameters.Clear();
                                    dbObject.Cmd.CommandText = "Admin.USP_User_Status";
                                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = queryResult.RecordId;
                                    dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = 0;
                                    queryResult.ErrorNo = 0;
                                    dbObject.Cmd.ExecuteNonQuery();
                                }

                                if (queryResult.RecordId == 0)
                                {
                                    queryResult.ErrorNo = -1;
                                    queryResult.ErrorDesc = "UserName already exist, please enter another username.";
                                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                                }
                            }
                            else
                            {
                                queryResult.ErrorNo = -1;
                                queryResult.ErrorDesc = "Error while getting agent user role";
                                queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                            }
                        }
                    }

                    queryResult.RecordId = agentId;
                }
                if(queryResult.ErrorNo ==0)
                    dbObject.commitTrans();
                else
                    dbObject.rollBackTrans();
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

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int agentId,int userId)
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
                    dbObject.Cmd.CommandText = "[Portal].[USP_AgentAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Portal].[USP_AgentAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@AAId", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Portal.DAL.agent.Save";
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
                dbObject.Cmd.CommandText = "Portal.USP_Agent_SelById";
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tAgents agent = new tAgents();
                agent = oDs.Tables[0].ToList<tAgents>()[0];
                agent.Attachments = oDs.Tables[1].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = agent;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.agent.GetDataById";
            }
            return queryResult;
        }


        public tAgents GetDataByLedgerId(int Id)
        {
            tAgents cust = new tAgents();
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Agent_SelByLedgerId";
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                cust = oDs.Tables[0].ToList<tAgents>()[0];

                queryResult.OtherData = cust;


            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.agent.GetDataByLedgerId";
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
                dbObject.Cmd.CommandText = "Portal.USP_FlightMarkUp_Del";
                dbObject.Cmd.Parameters.Add("@FMID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.AgentHasData;
                    queryResult.ErrorFunction = " Portal.DAL.agent.Delete";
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

        public QueryResult ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Agent_Status";
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Portal.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Portal.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }

        public DataSet GetAgents(int companyId,string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Agent_SellAll";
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

        public QueryResult SaveDebitCredits(tAgentDebitCredits agent)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentDebitCredit_Save";
                
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = agent.CompanyId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agent.AgentId;
                dbObject.Cmd.Parameters.Add("@CreditTowardsId", SqlDbType.NVarChar).Value = agent.CreditTowardsId;
                dbObject.Cmd.Parameters.Add("@CreditTypeId", SqlDbType.NVarChar).Value = agent.CreditTypeId;
                dbObject.Cmd.Parameters.Add("@TransactionType", SqlDbType.NVarChar).Value = agent.TransactionType;
                dbObject.Cmd.Parameters.Add("@Debit", SqlDbType.NVarChar).Value = agent.Debit;
                dbObject.Cmd.Parameters.Add("@Credit", SqlDbType.NVarChar).Value = agent.Credit;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = agent.Description;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = agent.UserId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                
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

        public QueryResult SaveCreditRequest(tAgentCreditRequests agent)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCreditRequest_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = agent.CompanyId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agent.AgentId;
                dbObject.Cmd.Parameters.Add("@CreditTowardsId", SqlDbType.NVarChar).Value = agent.CreditTowardsId;
                dbObject.Cmd.Parameters.Add("@CreditAmount", SqlDbType.NVarChar).Value = agent.CreditAmount;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = agent.Description;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = agent.UserId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());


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

        public QueryResult UpdateCreditRequest(int crid,int statusId,string rejectionRemarks,int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCreditRequest_Update";
                dbObject.Cmd.Parameters.Add("@CRID", SqlDbType.Int).Value = crid;
                dbObject.Cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = statusId;
                dbObject.Cmd.Parameters.Add("@RejectionRemarks", SqlDbType.NVarChar).Value = rejectionRemarks;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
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

        public QueryResult GetCreditRequest(int crid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCreditRequest_Get";
                dbObject.Cmd.Parameters.Add("@CRID", SqlDbType.Int).Value = crid;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                queryResult.OtherData = oDs.Tables[0].ToList<tAgentCreditRequests>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.agent.GetDataById";
            }
            return queryResult;
        }

        public QueryResult SaveCashRequest(tAgentCashRequests agent)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCashRequest_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = agent.CompanyId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agent.AgentId;
                dbObject.Cmd.Parameters.Add("@RequestTypeId", SqlDbType.Int).Value = agent.RequestTypeId;
                dbObject.Cmd.Parameters.Add("@BankId", SqlDbType.Int).Value = agent.BankId;
                dbObject.Cmd.Parameters.Add("@Branch", SqlDbType.NVarChar).Value = agent.Branch;
                dbObject.Cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar).Value = agent.AccountNo;
                dbObject.Cmd.Parameters.Add("@TransactionNo", SqlDbType.NVarChar).Value = agent.TransactionNo;
                dbObject.Cmd.Parameters.Add("@TransactionDate", SqlDbType.NVarChar).Value = agent.TransactionDate;
                dbObject.Cmd.Parameters.Add("@CreditTowardsId", SqlDbType.Int).Value = agent.CreditTowardsId;
                dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = agent.Amount;
                dbObject.Cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value = agent.Remarks;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = agent.UserId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());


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

        public QueryResult UpdateCashRequest(int crid, int statusId,string rejectionRemarks, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCashRequest_Update";
                dbObject.Cmd.Parameters.Add("@CRID", SqlDbType.Int).Value = crid;
                dbObject.Cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = statusId;
                dbObject.Cmd.Parameters.Add("@RejectionRemarks", SqlDbType.NVarChar).Value = rejectionRemarks;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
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

        public QueryResult GetCashRequest(int crid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_AgentCashRequest_Get";
                dbObject.Cmd.Parameters.Add("@CRID", SqlDbType.Int).Value = crid;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                queryResult.OtherData = oDs.Tables[0].ToList<tAgentCashRequests>()[0];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Portal.DAL.agent.GetDataById";
            }
            return queryResult;
        }

        public QueryResult UpdateAgentRegistration(int agentId, int statusId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Agent_Update";
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;
                dbObject.Cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = statusId;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = userId;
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

        public DataTable GetAgentBalance(int agentId)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Agent_Balance";
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = agentId;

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

