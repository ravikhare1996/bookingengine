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
    public class Supplier
    {
        DBObject dbObject = null;
        public Supplier()
        { dbObject = new DBObject(); }

        public QueryResult Save(tSuppliers agent)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_Save";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = agent.SupplierId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = agent.CompanyId;
                dbObject.Cmd.Parameters.Add("@SupplierName", SqlDbType.NVarChar).Value = agent.SupplierName;
                dbObject.Cmd.Parameters.Add("@LicenseNo", SqlDbType.NVarChar).Value = agent.LicenseNo;
                dbObject.Cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar).Value = agent.PhoneNo;
                dbObject.Cmd.Parameters.Add("@OwnerFirstName", SqlDbType.NVarChar).Value = agent.OwnerFirstName;
                dbObject.Cmd.Parameters.Add("@OwnerLastName", SqlDbType.NVarChar).Value = agent.OwnerLastName;
                dbObject.Cmd.Parameters.Add("@MobileNo", SqlDbType.NVarChar).Value = agent.MobileNo;
                dbObject.Cmd.Parameters.Add("@Designation", SqlDbType.NVarChar).Value = agent.Designation;
                dbObject.Cmd.Parameters.Add("@TotalRooms", SqlDbType.Int).Value = agent.TotalRooms;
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
                dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = agent.SupplierUserName;
                if (agent.SupplierPassword != null)
                    dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(agent.SupplierPassword);
                else dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = "";
                if (agent.SupplierId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = agent.UserId;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = agent.UserId;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                int supplierId = queryResult.RecordId;
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SupplierAlreadyExists;
                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                }
                else
                {
                    if (agent.SupplierId == 0)
                    {
                        int userRoleId = new Admin.UserRole().GetSupplierUserRole(agent.CompanyId);
                        if (userRoleId > 0)
                        {
                            BOL.Admin.tUsers user = new BOL.Admin.tUsers();
                            user.CompanyId = agent.CompanyId;
                            user.UserId = 0;
                            user.UserType = "General";
                            user.UserRoleId = userRoleId;
                            user.UserName = agent.SupplierUserName;
                            user.FullName = agent.SupplierName;
                            user.Email = agent.ReservationEmail;
                            user.Password = RijndaelEncryption.Encrypt("12345");
                            user.Module = "Supplier";
                            //creating agent user
                            dbObject.Cmd.CommandText = "Admin.USP_User_Save";
                            dbObject.Cmd.Parameters.Clear();
                            dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = user.CompanyId;
                            dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                            dbObject.Cmd.Parameters.Add("@UserType", SqlDbType.NVarChar).Value = user.UserType;
                            dbObject.Cmd.Parameters.Add("@ReferenceId", SqlDbType.Int).Value = queryResult.RecordId;
                            dbObject.Cmd.Parameters.Add("@UserRoleId", SqlDbType.Int).Value = user.UserRoleId;
                            dbObject.Cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = user.UserName;
                            dbObject.Cmd.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = user.FullName;
                            dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;
                            dbObject.Cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = user.Password;
                            dbObject.Cmd.Parameters.Add("@Module", SqlDbType.NVarChar).Value = user.Module;
                            queryResult.ErrorNo = 0;
                            queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                            //update user status if register user
                            //if (agent.StatusId == 0)
                            //{
                            //    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                            //    dbObject.Cmd.Parameters.Clear();
                            //    dbObject.Cmd.CommandText = "Admin.USP_User_Status";
                            //    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = queryResult.RecordId;
                            //    dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = 0;
                            //    queryResult.ErrorNo = 0;
                            //    dbObject.Cmd.ExecuteNonQuery();
                            //}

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
                queryResult.RecordId = supplierId;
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
                    dbObject.Cmd.CommandText = "[Portal].[USP_SupplierAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = agentId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_SupplierAttachment_Del]";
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
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_SelById";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tSuppliers agent = new tSuppliers();
                agent = oDs.Tables[0].ToList<tSuppliers>()[0];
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


        public tSuppliers GetDataByLedgerId(int Id)
        {
            tSuppliers cust = new tSuppliers();
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_SelByLedgerId";
                dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                cust = oDs.Tables[0].ToList<tSuppliers>()[0];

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
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_Del";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SupplierHasData;
                    queryResult.ErrorFunction = " Portal.DAL.agent.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.SupplierHasData;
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
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_Status";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = id;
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

        public DataSet GetSuppliers(int companyId,string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Portal.USP_Supplier_SellAll";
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

