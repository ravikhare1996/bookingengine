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
    public class SalesInvoice
    {
        
        DBObject dbObject = null;
        public SalesInvoice()
        { dbObject = new DBObject(); }

        public QueryResult Save(tSalesInvoices salesInvoice)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                //remove stock
                if (salesInvoice.SalesInvoiceId > 0)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_Update_Stock";
                    dbObject.Cmd.Parameters.Add("@SalesInvoiceId", SqlDbType.Int).Value = salesInvoice.SalesInvoiceId;
                    dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = "minus";
                    dbObject.Cmd.ExecuteNonQuery();
                }

                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_Save";
                dbObject.Cmd.Parameters.Add("SalesInvoiceId", SqlDbType.Int).Value = salesInvoice.SalesInvoiceId;
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = salesInvoice.CompanyId;
                dbObject.Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = salesInvoice.CustomerId;
                dbObject.Cmd.Parameters.Add("ReferenceNo", SqlDbType.NVarChar).Value = salesInvoice.ReferenceNo;
                dbObject.Cmd.Parameters.Add("Description", SqlDbType.NVarChar).Value = salesInvoice.Description;
                dbObject.Cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = salesInvoice.SubTotal;
                dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = salesInvoice.Total;
                dbObject.Cmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = salesInvoice.ServiceFee;
                dbObject.Cmd.Parameters.Add("@Commission", SqlDbType.Decimal).Value = salesInvoice.Commission;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = salesInvoice.TDS;
                dbObject.Cmd.Parameters.Add("@TDSValue", SqlDbType.Decimal).Value = salesInvoice.TDSValue;
                dbObject.Cmd.Parameters.Add("@SGSTValue", SqlDbType.Decimal).Value = salesInvoice.SGSTValue;
                dbObject.Cmd.Parameters.Add("@CGSTValue", SqlDbType.Decimal).Value = salesInvoice.CGSTValue;
                dbObject.Cmd.Parameters.Add("@IGSTValue", SqlDbType.Decimal).Value = salesInvoice.IGSTValue;
                dbObject.Cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = salesInvoice.NetTotal;
                dbObject.Cmd.Parameters.Add("SalesOrderId", SqlDbType.Decimal).Value = salesInvoice.SalesOrderId;
                dbObject.Cmd.Parameters.Add("@InvoiceDate", SqlDbType.NVarChar).Value =salesInvoice.SalesInvoiceDate;
                if (salesInvoice.SalesInvoiceId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesInvoice.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesInvoice.ModifiedBy;
                dbObject.Cmd.Parameters.Add("@QRText", SqlDbType.NVarChar).Value = salesInvoice.QRText;
                dbObject.Cmd.Parameters.Add("@QRData", SqlDbType.NVarChar).Value = salesInvoice.QRData;

                queryResult.ErrorNo = 0;
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                foreach (tSalesInvoiceDetails orderDetail in salesInvoice.SalesInvoiceDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_SalesInvoiceDetail_Save";
                    dbObject.Cmd.Parameters.Add("SIDID", SqlDbType.Int).Value = orderDetail.SIDID;
                    dbObject.Cmd.Parameters.Add("SalesInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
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
                dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_Update_Stock";
                dbObject.Cmd.Parameters.Add("SalesInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = "plus";
                dbObject.Cmd.ExecuteNonQuery();

                ////voucher posting
                //dbObject.Cmd.Parameters.Clear();
                //dbObject.Cmd.CommandText = "Sales.USP_Voucher_Sales";
                //dbObject.Cmd.Parameters.Add("SalesInvoiceId", SqlDbType.Int).Value = queryResult.RecordId;
                //if (salesInvoice.SalesInvoiceId == 0)
                //    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesInvoice.CreatedBy;
                //else
                //    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesInvoice.ModifiedBy;
                //dbObject.Cmd.ExecuteNonQuery();


                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.salesInvoice.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int salesInvoiceId,int userId)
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
                    dbObject.Cmd.CommandText = "[Sales].[USP_SalesInvoiceAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SalesInvoiceId", SqlDbType.Int).Value = salesInvoiceId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_SalesInvoiceAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SIAID", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Sales.DAL.salesInvoice.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_SelById";
                dbObject.Cmd.Parameters.Add("@SalesInvoiceId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tSalesInvoices salesInvoice = new tSalesInvoices();
                salesInvoice = oDs.Tables[0].ToList<tSalesInvoices>()[0];
                salesInvoice.SalesInvoiceDetails= oDs.Tables[1].ToList<tSalesInvoiceDetails>().ToList();
                salesInvoice.Attachments = oDs.Tables[2].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = salesInvoice;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.salesInvoice.GetDataById";
            }
            return queryResult;
        }
        public DataSet GetSalesInvoices(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_SellAll";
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
                dbObject.Cmd.CommandText = "Sales.USP_SalesInvoice_ChangeStatus";
                dbObject.Cmd.Parameters.Add("@SalesInvoiceId", SqlDbType.Int).Value = purchaseInvoiceId;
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

