using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Sales
{
    public class Supplier
    {
        
        DBObject dbObject = null;
        public Supplier()
        { dbObject = new DBObject(); }

        public QueryResult Save(tSuppliers supplier)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_Save";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplier.SupplierId;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = supplier.CompanyId;
                dbObject.Cmd.Parameters.Add("@SupplierNameEn", SqlDbType.NVarChar).Value = supplier.SupplierNameEn;
                dbObject.Cmd.Parameters.Add("@SupplierNameAR", SqlDbType.NVarChar).Value = supplier.SupplierNameAR;
                dbObject.Cmd.Parameters.Add("@CRNumber", SqlDbType.NVarChar).Value = supplier.CRNumber;
                dbObject.Cmd.Parameters.Add("@CRExpiryDate", SqlDbType.NVarChar).Value = supplier.CRExpiryDate;
                dbObject.Cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = supplier.Address;
                dbObject.Cmd.Parameters.Add("@OverseasAddress", SqlDbType.NVarChar).Value = supplier.OverseasAddress;
                dbObject.Cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar).Value = supplier.ContactPerson;
                dbObject.Cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = supplier.Email;
                dbObject.Cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar).Value = supplier.Mobile;
                dbObject.Cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = supplier.Phone;
                dbObject.Cmd.Parameters.Add("@VATNumber", SqlDbType.NVarChar).Value = supplier.VATNumber;
                dbObject.Cmd.Parameters.Add("@SponsorName", SqlDbType.NVarChar).Value = supplier.SponsorName;
                dbObject.Cmd.Parameters.Add("@CreditLimit", SqlDbType.NVarChar).Value = supplier.CreditLimit;
                dbObject.Cmd.Parameters.Add("@StateId", SqlDbType.Int).Value = supplier.StateId;
                dbObject.Cmd.Parameters.Add("@BankName", SqlDbType.NVarChar).Value = supplier.BankName;
                dbObject.Cmd.Parameters.Add("@IFSCCode", SqlDbType.NVarChar).Value = supplier.IFSCCode;
                dbObject.Cmd.Parameters.Add("@Branch", SqlDbType.NVarChar).Value = supplier.Branch;
                dbObject.Cmd.Parameters.Add("@AccountHolderName", SqlDbType.NVarChar).Value = supplier.AccountHolderName;
                dbObject.Cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar).Value = supplier.AccountNo;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.NVarChar).Value = supplier.CountryId;
                if (supplier.SupplierId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = supplier.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = supplier.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId == 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SupplierAlreadyExists;
                    queryResult.ErrorFunction = " Sales.DAL.Supplier.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Supplier.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments> attachments, int supplierId, int userId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.beginTrans();

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.New && q.Deleted == false))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_SupplierAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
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
                    dbObject.Cmd.Parameters.Add("@SAId", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Sales.DAL.Supplier.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_SelById";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tSuppliers supplier = new tSuppliers();
                supplier = oDs.Tables[0].ToList<tSuppliers>()[0];
                supplier.Attachments = oDs.Tables[1].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = supplier;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.Supplier.GetDataById";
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
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_SelByLedgerId";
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
                queryResult.ErrorFunction = " Sales.DAL.Supplier.GetDataByLedgerId";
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
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_Del";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.SupplierHasData;
                    queryResult.ErrorFunction = " Sales.DAL.Supplier.Save";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = BOL.Resources.Messages.SupplierHasData;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Supplier.Delete";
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
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_Status";
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = id;
                dbObject.Cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = "";
                    queryResult.ErrorFunction = "Sales.DAL.Item.ChangeStatus";
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = "";
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Sales.DAL.Item.ChangeStatus";
            }
            return queryResult;
        }
        public DataSet GetSuppliers(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_Supplier_SellAll";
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

