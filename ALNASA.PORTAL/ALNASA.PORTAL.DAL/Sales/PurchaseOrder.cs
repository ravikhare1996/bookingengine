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
    public class PurchaseOrder
    {
        
        DBObject dbObject = null;
        public PurchaseOrder()
        { dbObject = new DBObject(); }

        public QueryResult Save(tPurchaseOrders purchaseOrder)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseOrder_Save";
                dbObject.Cmd.Parameters.Add("PurchaseOrderId", SqlDbType.Int).Value = purchaseOrder.PurchaseOrderId;
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = purchaseOrder.CompanyId;
                dbObject.Cmd.Parameters.Add("SupplierId", SqlDbType.Int).Value = purchaseOrder.SupplierId;
                dbObject.Cmd.Parameters.Add("ReferenceNo", SqlDbType.NVarChar).Value = purchaseOrder.ReferenceNo;
                dbObject.Cmd.Parameters.Add("Description", SqlDbType.NVarChar).Value = purchaseOrder.Description;
                dbObject.Cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = purchaseOrder.SubTotal;
                dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = purchaseOrder.Total;
                dbObject.Cmd.Parameters.Add("@SupplierFee", SqlDbType.Decimal).Value = purchaseOrder.SupplierFee;
                dbObject.Cmd.Parameters.Add("@Commission", SqlDbType.Decimal).Value = purchaseOrder.Commission;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = purchaseOrder.TDS;
                dbObject.Cmd.Parameters.Add("@TDSValue", SqlDbType.Decimal).Value = purchaseOrder.TDSValue;
                dbObject.Cmd.Parameters.Add("@SGSTValue", SqlDbType.Decimal).Value = purchaseOrder.SGSTValue;
                dbObject.Cmd.Parameters.Add("@CGSTValue", SqlDbType.Decimal).Value = purchaseOrder.CGSTValue;
                dbObject.Cmd.Parameters.Add("@IGSTValue", SqlDbType.Decimal).Value = purchaseOrder.IGSTValue;
                dbObject.Cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = purchaseOrder.NetTotal;
                if (purchaseOrder.PurchaseOrderId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseOrder.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = purchaseOrder.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                foreach (tPurchaseOrderDetails orderDetail in purchaseOrder.PurchaseOrderDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_PurchaseOrderDetail_Save";
                    dbObject.Cmd.Parameters.Add("PODID", SqlDbType.Int).Value = orderDetail.PODID;
                    dbObject.Cmd.Parameters.Add("PurchaseOrderId", SqlDbType.Int).Value = queryResult.RecordId;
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

                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.purchaseOrder.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int purchaseOrderId,int userId)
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
                    dbObject.Cmd.CommandText = "[Sales].[USP_PurchaseOrderAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@PurchaseOrderId", SqlDbType.Int).Value = purchaseOrderId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_PurchaseOrderAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@POAId", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Sales.DAL.purchaseOrder.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseOrder_SelById";
                dbObject.Cmd.Parameters.Add("@PurchaseOrderId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tPurchaseOrders purchaseOrder = new tPurchaseOrders();
                purchaseOrder = oDs.Tables[0].ToList<tPurchaseOrders>()[0];
                purchaseOrder.PurchaseOrderDetails= oDs.Tables[1].ToList<tPurchaseOrderDetails>().ToList();
                purchaseOrder.Attachments = oDs.Tables[2].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = purchaseOrder;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.purchaseOrder.GetDataById";
            }
            return queryResult;
        }

        public DataSet GetPurchaseOrders(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_PurchaseOrder_SellAll";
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


