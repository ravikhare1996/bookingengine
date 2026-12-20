using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL; using ALNASA.PORTAL.BOL.Admin;
using Midwest.Security.RijndaelEncryptionAlg;

namespace ALNASA.PORTAL.DAL.Admin
{
    public class Company
    {
        DBObject dbObject = null;
        public Company()
        {
            dbObject = new DBObject();
        }
        public QueryResult Save(tCompanys company)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Company_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = company.CompanyID;
                dbObject.Cmd.Parameters.Add("@CMPCompanyName", SqlDbType.NVarChar).Value = company.CMPCompanyName;
                dbObject.Cmd.Parameters.Add("@CompanyNameAr", SqlDbType.NVarChar).Value = company.CompanyNameAr;
                dbObject.Cmd.Parameters.Add("@CMPShortName", SqlDbType.NVarChar).Value = company.CMPShortName;
                dbObject.Cmd.Parameters.Add("@CompanyNo", SqlDbType.NVarChar).Value = company.CompanyNo;
                dbObject.Cmd.Parameters.Add("@CMPAddress", SqlDbType.NText).Value = company.CMPAddress;
                dbObject.Cmd.Parameters.Add("@CMPEmail", SqlDbType.NVarChar).Value = company.CMPEmail;
                dbObject.Cmd.Parameters.Add("@CMPPhone", SqlDbType.VarChar).Value = company.CMPPhone;
                dbObject.Cmd.Parameters.Add("@CMPContactPerson", SqlDbType.VarChar).Value = company.CMPContactPerson;
                dbObject.Cmd.Parameters.Add("@CMPAccountingMonth", SqlDbType.Int).Value = company.CMPAccountingMonth;
                dbObject.Cmd.Parameters.Add("@NoOfChartLevels", SqlDbType.Int).Value = company.NoOfChartLevelsFinal;
                dbObject.Cmd.Parameters.Add("@ChartLastLevelLength", SqlDbType.Int).Value = company.ChartLastLevelLength;
                dbObject.Cmd.Parameters.Add("@AdminUserName", SqlDbType.NVarChar).Value = company.AdminUserName;
                dbObject.Cmd.Parameters.Add("@DefaultPassword", SqlDbType.NVarChar).Value = RijndaelEncryption.Encrypt(company.DefaultPassword);
                //dbObject.Cmd.Parameters.Add("@VATNumber", SqlDbType.NVarChar).Value = company.VATNumber;
                if (company.CompanyID == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = company.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = company.ModifiedBy;

                dbObject.Cmd.Parameters.Add("@Address1", SqlDbType.NVarChar).Value = company.Address1;
                dbObject.Cmd.Parameters.Add("@Address2", SqlDbType.NVarChar).Value = company.Address2;
                dbObject.Cmd.Parameters.Add("@Website", SqlDbType.NVarChar).Value = company.Website;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.NVarChar).Value = company.CountryId;
                dbObject.Cmd.Parameters.Add("@StateId", SqlDbType.NVarChar).Value = company.StateId;


                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                //update applications status - finance
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyApplication_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = Applications.Finance;
                dbObject.Cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = company.Finance;
                dbObject.Cmd.ExecuteNonQuery();
                //update applications status - operations
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyApplication_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = Applications.Operations;
                dbObject.Cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = company.Operations;
                dbObject.Cmd.ExecuteNonQuery();
                //update applications status - Inventory
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyApplication_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = Applications.Inventory;
                dbObject.Cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = company.Inventory;
                dbObject.Cmd.ExecuteNonQuery();
                //update applications status - Inventory
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanyApplication_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = Applications.VehicleTracking;
                dbObject.Cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = company.VehicleTracking;
                dbObject.Cmd.ExecuteNonQuery();
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CompanyAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.Save";
                }
                else if (queryResult.RecordId == -1)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.UserAlreadyExists;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.Save";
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
            if(gridParram.SearchValue ==null || gridParram.WhereColumn =="")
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
                dbObject.Cmd.CommandText = "Admin.USP_Company_SelById";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                tCompanys company = oDs.Tables[0].ToList<tCompanys>()[0];
                foreach (DataRow oDr in oDs.Tables[1].Rows) {
                    if ((int)Applications.Finance == Convert.ToInt32(oDr["ApplicationId"])) company.Finance = Convert.ToBoolean(oDr["IsActive"]);
                    if ((int)Applications.Operations == Convert.ToInt32(oDr["ApplicationId"])) company.Operations = Convert.ToBoolean(oDr["IsActive"]);
                    if ((int)Applications.Inventory == Convert.ToInt32(oDr["ApplicationId"])) company.Inventory = Convert.ToBoolean(oDr["IsActive"]);
                    if ((int)Applications.VehicleTracking == Convert.ToInt32(oDr["ApplicationId"])) company.VehicleTracking = Convert.ToBoolean(oDr["IsActive"]);
                }
                queryResult.OtherData = company;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.GetDataById";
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
                dbObject.Cmd.CommandText = "Admin.USP_Company_Del";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.CompanyHasData;
                    queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = BOL.Resources.Messages.CompanyHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.Delete";
            }
            return queryResult;
        }

        public QueryResult IsChartLevelEditable(int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Company_IsChartLevelEditable";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.IsChartLevelEditable";
            }
            return queryResult;
        }

        public QueryResult ActiveChange(int id, string type)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Admin].[USP_ActiveChange]";
                dbObject.Cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.VarChar).Value = type;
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
                queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.Hotel.HotelTypeChange";
            }
            return queryResult;
        }

        public QueryResult SaveSettings(tCompanySettings settings)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanySetting_Save";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = settings.CompanyId;
                dbObject.Cmd.Parameters.Add("@VatPercent", SqlDbType.Decimal).Value = settings.VatPercent;
                dbObject.Cmd.Parameters.Add("@VatDescription", SqlDbType.NVarChar).Value = settings.VatDescription;
                dbObject.Cmd.Parameters.Add("@SupplierGroupId", SqlDbType.NVarChar).Value = settings.SupplierGroupId;
                dbObject.Cmd.Parameters.Add("@CustomerGroupId", SqlDbType.NVarChar).Value = settings.CustomerGroupId;
                dbObject.Cmd.Parameters.Add("@IndirectExpensesGroupId", SqlDbType.NVarChar).Value = settings.IndirectExpensesGroupId;
                dbObject.Cmd.Parameters.Add("@PurchaseAccount", SqlDbType.NVarChar).Value = settings.PurchaseAccount;
                dbObject.Cmd.Parameters.Add("@SalesAccount", SqlDbType.NVarChar).Value = settings.SalesAccount;
                dbObject.Cmd.Parameters.Add("@VATAccount", SqlDbType.NVarChar).Value = settings.VATAccount;
                dbObject.Cmd.Parameters.Add("@CashBackAccount", SqlDbType.NVarChar).Value = settings.CashBackAccount;
                dbObject.Cmd.Parameters.Add("@CurFinYearId", SqlDbType.NVarChar).Value = settings.CurFinYearId;
                dbObject.Cmd.Parameters.Add("@CurrencyId", SqlDbType.NVarChar).Value = settings.CurrencyId;
                dbObject.Cmd.Parameters.Add("@CompanyBankId", SqlDbType.NVarChar).Value = settings.CompanyBankId;
                dbObject.Cmd.Parameters.Add("@PortalAccount", SqlDbType.NVarChar).Value = settings.PortalAccount;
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
                queryResult.ErrorFunction = "Operations.DAL.CompanySetting.Save";
            }
            return queryResult;
        }

        public QueryResult GetSettings(int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_CompanySetting_Get";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                tCompanySettings settings = oDs.Tables[0].ToList<tCompanySettings>()[0];
                
                queryResult.OtherData = settings;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " ALNASA.PORTAL.DAL.Company.GetDataById";
            }
            return queryResult;
        }

        public QueryResult SaveDocument(tCompanyDocuments document)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Company_Save_Document";
                dbObject.beginTrans();
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.Parameters.Add("CDID", SqlDbType.Int).Value = document.CDID;
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = document.CompanyId;
                dbObject.Cmd.Parameters.Add("DocumentName", SqlDbType.NVarChar).Value = document.DocumentName;
                dbObject.Cmd.Parameters.Add("DocumentPath", SqlDbType.NVarChar).Value = document.DocumentPath;
                dbObject.Cmd.Parameters.Add("ExpiryDate", SqlDbType.NVarChar).Value = document.ExpiryDate;
                dbObject.Cmd.Parameters.Add("UserId", SqlDbType.Int).Value = document.CreatedBy;
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "Document Name already exists";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Company.SaveDocuments";
            }
            return queryResult;
        }

        public QueryResult DeleteDocument(int cdid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.USP_Company_Del_Document";
                dbObject.beginTrans();
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.Parameters.Add("CDID", SqlDbType.Int).Value = cdid;
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Admin.DAL.Company.SaveDocuments";
            }
            return queryResult;
        }

        public QueryResult SaveGSTSettings(tGSTSettings settings)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Admin].[USP_GSTSetting_Save]";
                dbObject.Cmd.Parameters.Add("@GSTID", SqlDbType.Int).Value = settings.GSTID;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = settings.CompanyId;
                dbObject.Cmd.Parameters.Add("@Ticketing_SGST", SqlDbType.Decimal).Value = settings.Ticketing_SGST;
                dbObject.Cmd.Parameters.Add("@Ticketing_CGST", SqlDbType.Decimal).Value = settings.Ticketing_CGST;
                dbObject.Cmd.Parameters.Add("@Ticketing_IGST", SqlDbType.Decimal).Value = settings.Ticketing_IGST;
                dbObject.Cmd.Parameters.Add("@Mofa_SGST", SqlDbType.Decimal).Value = settings.Mofa_SGST;
                dbObject.Cmd.Parameters.Add("@Mofa_CGST", SqlDbType.Decimal).Value = settings.Mofa_CGST;
                dbObject.Cmd.Parameters.Add("@Mofa_IGST", SqlDbType.Decimal).Value = settings.Mofa_IGST;
                dbObject.Cmd.Parameters.Add("@HotelRoomChargesLimit", SqlDbType.Decimal).Value = settings.HotelRoomChargesLimit;
                dbObject.Cmd.Parameters.Add("@Hotel1_SGST", SqlDbType.Decimal).Value = settings.Hotel1_SGST;
                dbObject.Cmd.Parameters.Add("@Hotel1_CGST", SqlDbType.Decimal).Value = settings.Hotel1_CGST;
                dbObject.Cmd.Parameters.Add("@Hotel1_IGST", SqlDbType.Decimal).Value = settings.Hotel1_IGST;
                dbObject.Cmd.Parameters.Add("@Hotel2_SGST", SqlDbType.Decimal).Value = settings.Hotel2_SGST;
                dbObject.Cmd.Parameters.Add("@Hotel2_CGST", SqlDbType.Decimal).Value = settings.Hotel2_CGST;
                dbObject.Cmd.Parameters.Add("@Hotel2_IGST", SqlDbType.Decimal).Value = settings.Hotel2_IGST;
                dbObject.Cmd.Parameters.Add("@Service_GST", SqlDbType.Decimal).Value = settings.Service_GST;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = settings.TDS;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                foreach (tGSTSettingDetails gstSettingDetail in settings.GSTSettingDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Admin.USP_GSTSettingDetail_Save";
                    dbObject.Cmd.Parameters.Add("@GSTDID", SqlDbType.Int).Value = gstSettingDetail.GSTDID;
                    dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = settings.CompanyId;
                    dbObject.Cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = gstSettingDetail.ItemId;
                    dbObject.Cmd.Parameters.Add("@TypeId", SqlDbType.Decimal).Value = gstSettingDetail.TypeId;
                    dbObject.Cmd.Parameters.Add("@SGST", SqlDbType.Int).Value = gstSettingDetail.SGST;
                    dbObject.Cmd.Parameters.Add("@CGST", SqlDbType.Decimal).Value = gstSettingDetail.CGST;
                    dbObject.Cmd.Parameters.Add("@IGST", SqlDbType.Decimal).Value = gstSettingDetail.IGST;

                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (tGSTRoomCharges gstRoomCharges in settings.GSTRoomCharges)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Admin.USP_GSTRoomCharge_Save";
                    dbObject.Cmd.Parameters.Add("@GSTRID", SqlDbType.Int).Value = gstRoomCharges.GSTRID;
                    dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = settings.CompanyId;
                    dbObject.Cmd.Parameters.Add("@RoomChargeId", SqlDbType.Int).Value = gstRoomCharges.RoomChargeId;
                    dbObject.Cmd.Parameters.Add("@SGST", SqlDbType.Int).Value = gstRoomCharges.SGST;
                    dbObject.Cmd.Parameters.Add("@CGST", SqlDbType.Decimal).Value = gstRoomCharges.CGST;
                    dbObject.Cmd.Parameters.Add("@IGST", SqlDbType.Decimal).Value = gstRoomCharges.IGST;
                    dbObject.Cmd.ExecuteNonQuery();
                }
                queryResult.ErrorNo = 0;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Operations.DAL.SaveGSTSettings.Save";
            }
            return queryResult;
        }

        public QueryResult GetGSTSettings(int companyId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Admin.[USP_GSTSetting_Get]";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
                tGSTSettings settings = new tGSTSettings();
                if (oDs.Tables[0].Rows.Count > 0)
                {
                    settings = oDs.Tables[0].ToList<tGSTSettings>()[0];
                    settings.GSTSettingDetails = oDs.Tables[1].ToList<tGSTSettingDetails>().ToList();
                    //settings.GSTRoomCharges = oDs.Tables[2].ToList<tGSTRoomCharges>().ToList();
                }
                else
                {
                    settings = new tGSTSettings();
                    settings.JSONGSTSettingDetails = "[]";
                }
                queryResult.OtherData = settings;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "ALNASA.PORTAL.DAL.Company.GetGSTSettings";
            }
            return queryResult;
        }
    }
}
