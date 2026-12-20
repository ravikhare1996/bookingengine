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
    public class SalesOrder
    {
        
        DBObject dbObject = null;
        public SalesOrder()
        { dbObject = new DBObject(); }

        public QueryResult Save(tSalesOrders salesOrder)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_SalesOrder_Save";
                dbObject.Cmd.Parameters.Add("SalesOrderId", SqlDbType.Int).Value = salesOrder.SalesOrderId;
                dbObject.Cmd.Parameters.Add("CompanyId", SqlDbType.Int).Value = salesOrder.CompanyId;
                dbObject.Cmd.Parameters.Add("CustomerId", SqlDbType.Int).Value = salesOrder.CustomerId;
                dbObject.Cmd.Parameters.Add("ReferenceNo", SqlDbType.NVarChar).Value = salesOrder.ReferenceNo;
                dbObject.Cmd.Parameters.Add("Description", SqlDbType.NVarChar).Value = salesOrder.Description;
                dbObject.Cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = salesOrder.SubTotal;
                dbObject.Cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = salesOrder.Total;
                dbObject.Cmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = salesOrder.ServiceFee;
                dbObject.Cmd.Parameters.Add("@Commission", SqlDbType.Decimal).Value = salesOrder.Commission;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = salesOrder.TDS;
                dbObject.Cmd.Parameters.Add("@TDSValue", SqlDbType.Decimal).Value = salesOrder.TDSValue;
                dbObject.Cmd.Parameters.Add("@SGSTValue", SqlDbType.Decimal).Value = salesOrder.SGSTValue;
                dbObject.Cmd.Parameters.Add("@CGSTValue", SqlDbType.Decimal).Value = salesOrder.CGSTValue;
                dbObject.Cmd.Parameters.Add("@IGSTValue", SqlDbType.Decimal).Value = salesOrder.IGSTValue;
                dbObject.Cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = salesOrder.NetTotal;
                if (salesOrder.SalesOrderId == 0)
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesOrder.CreatedBy;
                else
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = salesOrder.ModifiedBy;

                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                foreach (tSalesOrderDetails orderDetail in salesOrder.SalesOrderDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Sales.USP_SalesOrderDetail_Save";
                    dbObject.Cmd.Parameters.Add("SODID", SqlDbType.Int).Value = orderDetail.SODID;
                    dbObject.Cmd.Parameters.Add("SalesOrderId", SqlDbType.Int).Value = queryResult.RecordId;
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
                queryResult.ErrorFunction = " Sales.DAL.salesOrder.Save";
            }
            return queryResult;
        }

        public QueryResult SaveAttachments(List<BOL.Admin.tAttachments>  attachments, int salesOrderId,int userId)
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
                    dbObject.Cmd.CommandText = "[Sales].[USP_SalesOrderAttachment_Save]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SalesOrderId", SqlDbType.Int).Value = salesOrderId;
                    dbObject.Cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = attachment.Name;
                    dbObject.Cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar).Value = attachment.FilePath;
                    dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                foreach (BOL.Admin.tAttachments attachment in attachments.Where(q => q.Deleted == true))
                {
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.CommandText = "[Sales].[USP_SalesOrderAttachment_Del]";
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@SOAID", SqlDbType.Int).Value = attachment.AID;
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
                queryResult.ErrorFunction = " Sales.DAL.salesOrder.Save";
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
                dbObject.Cmd.CommandText = "Sales.USP_SalesOrder_SelById";
                dbObject.Cmd.Parameters.Add("@SalesOrderId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tSalesOrders salesOrder = new tSalesOrders();
                salesOrder = oDs.Tables[0].ToList<tSalesOrders>()[0];
                salesOrder.SalesOrderDetails= oDs.Tables[1].ToList<tSalesOrderDetails>().ToList();
                salesOrder.Attachments = oDs.Tables[2].ToList<BOL.Admin.tAttachments>();
                queryResult.OtherData = salesOrder;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Sales.DAL.salesOrder.GetDataById";
            }
            return queryResult;
        }
        public DataSet GetSalesOrders(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Sales.USP_SalesOrder_SellAll";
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

