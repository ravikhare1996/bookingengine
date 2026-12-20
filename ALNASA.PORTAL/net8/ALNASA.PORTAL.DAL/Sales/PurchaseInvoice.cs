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
    public class PurchaseInvoice
    {
        
        DBObject dbObject = null;
        public PurchaseInvoice()
        { dbObject = new DBObject(); }

        public QueryResult Save(tPurchaseInvoices purchaseInvoice)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                //remove stock
                if (purchaseInvoice.PurchaseInvoiceId > 0)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoice_Update_Stock";
                    dbObject.Cmd.Parameters.Add("@PurchaseInvoiceId", SqlDbType.Int).Value = purchaseInvoice.PurchaseInvoiceId;
                    dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = "minus";
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoice_Save";
                dbObject.Cmd.Parameters.Add("PurchaseInvoiceId", SqlDbType.Int).Value = purchaseInvoice.PurchaseInvoiceId;
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = purchaseInvoice.CompanyId;
                dbObject.Cmd.Parameters.Add("SupplierId", SqlDbType.Int).Value = purchaseInvoice.SupplierId;
                dbObject.Cmd.Parameters.Add("ReferenceNo", SqlDbType.NVarChar).Value = purchaseInvoice.ReferenceNo;
                dbObject.Cmd.Parameters.Add("Description", SqlDbType.NVarChar).Value = purchaseInvoice.Description;
                dbObject.Cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = purchaseInvoice.SubTotal;
                dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = purchaseInvoice.Total;
                dbObject.Cmd.Parameters.Add("@SupplierFee", SqlDbType.Decimal).Value = purchaseInvoice.SupplierFee;
                dbObject.Cmd.Parameters.Add("@Commission", SqlDbType.Decimal).Value = purchaseInvoice.Commission;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = purchaseInvoice.TDS;
                dbObject.Cmd.Parameters.Add("@TDSValue", SqlDbType.Decimal).Value = purchaseInvoice.TDSValue;
                dbObject.Cmd.Parameters.Add("@SGSTValue", SqlDbType.Decimal).Value = purchaseInvoice.SGSTValue;
                dbObject.Cmd.Parameters.Add("@CGSTValue", SqlDbType.Decimal).Value = purchaseInvoice.CGSTValue;
                dbObject.Cmd.Parameters.Add("@IGSTValue", SqlDbType.Decimal).Value = purchaseInvoice.IGSTValue;
                dbObject.Cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = purchaseInvoice.NetTotal;
                dbObject.Cmd.Parameters.Add("PurchaseOrderId", SqlDbType.Decimal).Value = purchaseInvoice.PurchaseOrderId;
                if (purchaseInvoice.PurchaseInvoiceId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseInvoice.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseInvoice.ModifiedBy;
                dbObject.Cmd.Parameters.Add("@QRText", SqlDbType.NVarChar).Value = purchaseInvoice.QRText;
                dbObject.Cmd.Parameters.Add("@QRData", SqlDbType.NVarChar).Value = purchaseInvoice.QRData;

                queryResult.ErrorNo = 0;
                
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                foreach (tPurchaseInvoiceDetails orderDetail in purchaseInvoice.PurchaseInvoiceDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoiceDetail_Save";
                    dbObject.Cmd.Parameters.Add("PIDID", SqlDbType.Int).Value = orderDetail.PIDID;
                    dbObject.Cmd.Parameters.Add("PurchaseInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
                    dbObject.Cmd.Parameters.Add("ItemId", SqlDbType.Int).Value = orderDetail.ItemId;
                    dbObject.Cmd.Parameters.Add("Quantity", SqlDbType.Int).Value = orderDetail.Quantity;
                    dbObject.Cmd.Parameters.Add("Price", SqlDbType.Decimal).Value = orderDetail.Price;
                    dbObject.Cmd.Parameters.Add("Percentage", SqlDbType.Bit).Value = orderDetail.IsPercentage;
                    dbObject.Cmd.Parameters.Add("Discount", SqlDbType.Decimal).Value = orderDetail.Discount;
                    dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = orderDetail.Total;
                    dbObject.Cmd.Parameters.Add("@SGST", SqlDbType.Decimal).Value = orderDetail.SGST;
                    dbObject.Cmd.Parameters.Add("@CGST", SqlDbType.Decimal).Value = orderDetail.CGST;
                    dbObject.Cmd.Parameters.Add("@IGST", SqlDbType.Decimal).Value = orderDetail.IGST;
                    dbObject.Cmd.Parameters.Add("@SGSTValue", SqlDbType.Decimal).Value = orderDetail.SGSTValue;
                    dbObject.Cmd.Parameters.Add("@CGSTValue", SqlDbType.Decimal).Value = orderDetail.CGSTValue;
                    dbObject.Cmd.Parameters.Add("@IGSTValue", SqlDbType.Decimal).Value = orderDetail.IGSTValue;
                    dbObject.Cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = orderDetail.NetTotal;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                //update stock
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoice_Update_Stock";
                dbObject.Cmd.Parameters.Add("PurchaseInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = "plus";
                dbObject.Cmd.ExecuteNonQuery();

                //voucher posting
                //dbObject.Cmd.Parameters.Clear();
                //dbObject.Cmd.CommandText = "Sales.USP_Voucher_Purchase";
                //dbObject.Cmd.Parameters.Add("PurchaseInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
                //if (purchaseInvoice.PurchaseInvoiceId == 0)
                //    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseInvoice.CreatedBy;
                //else
                //    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseInvoice.ModifiedBy;
                //dbObject.Cmd.ExecuteNonQuery();

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.purchaseInvoice.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int purchaseInvoiceId,int userId)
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
                    dbObject.Cmd.CommandText = "[Sales].[USP_PurchaseInvoiceAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@PurchaseInvoiceId", SqlDbType.Int).Value = purchaseInvoiceId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_PurchaseInvoiceAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@PIAId", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Sales.DAL.purchaseInvoice.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoice_SelById";
                dbObject.Cmd.Parameters.Add("@PurchaseInvoiceId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tPurchaseInvoices purchaseInvoice = new tPurchaseInvoices();
                purchaseInvoice = oDs.Tables[0].ToList<tPurchaseInvoices>()[0];
                purchaseInvoice.PurchaseInvoiceDetails= oDs.Tables[1].ToList<tPurchaseInvoiceDetails>().ToList();
                purchaseInvoice.Attachments = oDs.Tables[2].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = purchaseInvoice;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.purchaseInvoice.GetDataById";
            }
            return queryResult;
        }
        public DataSet GetPurchaseInvoices(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoice_SellAll";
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

        public QueryResult ChangeStatus(int purchaseInvoiceId, int statusId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseInvoices_ChangeStatus";
                dbObject.Cmd.Parameters.Add("@PurchaseInvoiceId", SqlDbType.Int).Value = purchaseInvoiceId;
                dbObject.Cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = statusId;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Umrah.DAL.arrival.ChangeStatus";
            }
            return queryResult;
        }
    }
}

