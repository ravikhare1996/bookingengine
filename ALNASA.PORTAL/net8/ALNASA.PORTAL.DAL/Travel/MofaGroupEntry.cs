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
    public class MofaGroupEntry
    {
        
        DBObject dbObject = null;
        public MofaGroupEntry()
        { dbObject = new DBObject(); }

        public QueryResult Save(tMofaGroupEntrys mofaGroupEntry)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_MofaGroupEntry_Save";
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mofaGroupEntry.MGEID;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = mofaGroupEntry.CompanyId;
                dbObject.Cmd.Parameters.Add("@InvoiceNo", SqlDbType.NVarChar).Value = mofaGroupEntry.InvoiceNo;
                dbObject.Cmd.Parameters.Add("@InvoiceDate", SqlDbType.NVarChar).Value = mofaGroupEntry.InvoiceDate;
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = mofaGroupEntry.SupplierId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = mofaGroupEntry.AgentId;
                dbObject.Cmd.Parameters.Add("@SubAgentId", SqlDbType.Int).Value = mofaGroupEntry.SubAgentId;
                dbObject.Cmd.Parameters.Add("@MofaDate", SqlDbType.NVarChar).Value = mofaGroupEntry.MofaDate;
                dbObject.Cmd.Parameters.Add("@GroupCode", SqlDbType.NVarChar).Value = mofaGroupEntry.GroupCode;
                dbObject.Cmd.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = mofaGroupEntry.GroupName;
                dbObject.Cmd.Parameters.Add("@VisaValidity", SqlDbType.Int).Value = mofaGroupEntry.VisaValidity;
                dbObject.Cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value = mofaGroupEntry.Remarks;
                dbObject.Cmd.Parameters.Add("@GroupLeader", SqlDbType.NVarChar).Value = mofaGroupEntry.GroupLeader;
                dbObject.Cmd.Parameters.Add("@GLPassportNo", SqlDbType.NVarChar).Value = mofaGroupEntry.GLPassportNo;
                dbObject.Cmd.Parameters.Add("@GLMofaNo", SqlDbType.NVarChar).Value = mofaGroupEntry.GLMofaNo;
                dbObject.Cmd.Parameters.Add("@LocationId", SqlDbType.Int).Value = mofaGroupEntry.LocationId;
                dbObject.Cmd.Parameters.Add("@CountryId", SqlDbType.Int).Value = mofaGroupEntry.CountryId;
                dbObject.Cmd.Parameters.Add("@CityId", SqlDbType.Int).Value = mofaGroupEntry.CityId;
                dbObject.Cmd.Parameters.Add("@PAdultRate", SqlDbType.Decimal).Value = mofaGroupEntry.PAdultRate;
                dbObject.Cmd.Parameters.Add("@PAdultQuantity", SqlDbType.Int).Value = mofaGroupEntry.PAdultQuantity;
                dbObject.Cmd.Parameters.Add("@PChildQuantity", SqlDbType.Int).Value = mofaGroupEntry.PChildQuantity;
                dbObject.Cmd.Parameters.Add("@PInfantRate", SqlDbType.Decimal).Value = mofaGroupEntry.PInfantRate;
                dbObject.Cmd.Parameters.Add("@PInfantQuantity", SqlDbType.Int).Value = mofaGroupEntry.PInfantQuantity;
                dbObject.Cmd.Parameters.Add("@PTotalVisa", SqlDbType.Int).Value = mofaGroupEntry.PTotalVisa;
                dbObject.Cmd.Parameters.Add("@PDiscountType", SqlDbType.Int).Value = mofaGroupEntry.PDiscountType;
                dbObject.Cmd.Parameters.Add("@PDiscount", SqlDbType.Decimal).Value = mofaGroupEntry.PDiscount;
                dbObject.Cmd.Parameters.Add("@PTotal", SqlDbType.Decimal).Value = mofaGroupEntry.PTotal;
                dbObject.Cmd.Parameters.Add("@PVatPercent", SqlDbType.Decimal).Value = mofaGroupEntry.PVatPercent;
                dbObject.Cmd.Parameters.Add("@PVatValue", SqlDbType.Decimal).Value = mofaGroupEntry.PVatValue;
                dbObject.Cmd.Parameters.Add("@PNetTotal", SqlDbType.Decimal).Value = mofaGroupEntry.PNetTotal;
                dbObject.Cmd.Parameters.Add("@SAdultRate", SqlDbType.Decimal).Value = mofaGroupEntry.SAdultRate;
                dbObject.Cmd.Parameters.Add("@SAdultQuantity", SqlDbType.Int).Value = mofaGroupEntry.SAdultQuantity;
                dbObject.Cmd.Parameters.Add("@SChildQuantity", SqlDbType.Int).Value = mofaGroupEntry.SChildQuantity;
                dbObject.Cmd.Parameters.Add("@SInfantRate", SqlDbType.Decimal).Value = mofaGroupEntry.SInfantRate;
                dbObject.Cmd.Parameters.Add("@SInfantQuantity", SqlDbType.Int).Value = mofaGroupEntry.SInfantQuantity;
                dbObject.Cmd.Parameters.Add("@STotalVisa", SqlDbType.Int).Value = mofaGroupEntry.STotalVisa;
                dbObject.Cmd.Parameters.Add("@SDiscountType", SqlDbType.Int).Value = mofaGroupEntry.SDiscountType;
                dbObject.Cmd.Parameters.Add("@SDiscount", SqlDbType.Decimal).Value = mofaGroupEntry.SDiscount;
                dbObject.Cmd.Parameters.Add("@STotal", SqlDbType.Decimal).Value = mofaGroupEntry.STotal;
                dbObject.Cmd.Parameters.Add("@SVatPercent", SqlDbType.Decimal).Value = mofaGroupEntry.SVatPercent;
                dbObject.Cmd.Parameters.Add("@SVatValue", SqlDbType.Decimal).Value = mofaGroupEntry.SVatValue;
                dbObject.Cmd.Parameters.Add("@SNetTotal", SqlDbType.Decimal).Value = mofaGroupEntry.SNetTotal;
                dbObject.Cmd.Parameters.Add("@PQRText", SqlDbType.NVarChar).Value = mofaGroupEntry.PQRText;
                dbObject.Cmd.Parameters.Add("@PQRData", SqlDbType.NVarChar).Value = mofaGroupEntry.PQRData;
                dbObject.Cmd.Parameters.Add("@SQRText", SqlDbType.NVarChar).Value = mofaGroupEntry.SQRText;
                dbObject.Cmd.Parameters.Add("@SQRData", SqlDbType.NVarChar).Value = mofaGroupEntry.SQRData;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = mofaGroupEntry.CreatedBy;
                dbObject.Cmd.Parameters.Add("@IsGST", SqlDbType.Bit).Value = mofaGroupEntry.IsGST;
                dbObject.Cmd.Parameters.Add("@SupplierFee", SqlDbType.Decimal).Value = mofaGroupEntry.SupplierFee;
                dbObject.Cmd.Parameters.Add("@PCommission", SqlDbType.Decimal).Value = mofaGroupEntry.PCommission;
                dbObject.Cmd.Parameters.Add("@PTDS", SqlDbType.Decimal).Value = mofaGroupEntry.PTDS;
                dbObject.Cmd.Parameters.Add("@PSGST", SqlDbType.Decimal).Value = mofaGroupEntry.PSGST;
                dbObject.Cmd.Parameters.Add("@PCGST", SqlDbType.Decimal).Value = mofaGroupEntry.PCGST;
                dbObject.Cmd.Parameters.Add("@PIGST", SqlDbType.Decimal).Value = mofaGroupEntry.PIGST;
                dbObject.Cmd.Parameters.Add("@SCommission", SqlDbType.Decimal).Value = mofaGroupEntry.SCommission;
                dbObject.Cmd.Parameters.Add("@STDS", SqlDbType.Decimal).Value = mofaGroupEntry.STDS;
                dbObject.Cmd.Parameters.Add("@SSGST", SqlDbType.Decimal).Value = mofaGroupEntry.SSGST;
                dbObject.Cmd.Parameters.Add("@SCGST", SqlDbType.Decimal).Value = mofaGroupEntry.SCGST;
                dbObject.Cmd.Parameters.Add("@SIGST", SqlDbType.Decimal).Value = mofaGroupEntry.SIGST;
                dbObject.Cmd.Parameters.Add("@SGST", SqlDbType.Decimal).Value = mofaGroupEntry.SGST;
                dbObject.Cmd.Parameters.Add("@CGST", SqlDbType.Decimal).Value = mofaGroupEntry.CGST;
                dbObject.Cmd.Parameters.Add("@IGST", SqlDbType.Decimal).Value = mofaGroupEntry.IGST;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = mofaGroupEntry.TDS;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                if (queryResult.RecordId > 0) {
                    ////voucher posting - purchase
                    //dbObject.Cmd.Parameters.Clear();
                    //dbObject.Cmd.CommandText = "[Travel].[USP_Voucher_MofaGroupEntry_Purchase]";
                    //dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = queryResult.RecordId;
                    //dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = mofaGroupEntry.CreatedBy;
                    //dbObject.Cmd.ExecuteNonQuery();

                    ////voucher posting - Sales
                    //dbObject.Cmd.Parameters.Clear();
                    //dbObject.Cmd.CommandText = "[Travel].[USP_Voucher_MofaGroupEntry_Sales]";
                    //dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = queryResult.RecordId;
                    //dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = mofaGroupEntry.CreatedBy;
                    //dbObject.Cmd.ExecuteNonQuery();
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.MofaGroupEntry.Save";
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
                dbObject.Cmd.CommandText = "Travel.USP_MofaGroupEntry_SelById";
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tMofaGroupEntrys ticketBooking = new tMofaGroupEntrys();
                ticketBooking = oDs.Tables[0].ToList<tMofaGroupEntrys>()[0];
                queryResult.OtherData = ticketBooking;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.MofaGroupEntry.GetDataById";
            }
            return queryResult;
        }

        public DataSet GetMofaGroupEntrys(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_MofaGroupEntry_SellAll";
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

        public QueryResult SaveMofaPayment(tMofaPayments mofaPayment)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Travel].[USP_MofaPayment_Save]";
                dbObject.Cmd.Parameters.Add("@MPID", SqlDbType.Int).Value = 0;
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mofaPayment.MGEID;
                dbObject.Cmd.Parameters.Add("@TypeId", SqlDbType.Int).Value = mofaPayment.TypeId;
                dbObject.Cmd.Parameters.Add("@MethodId", SqlDbType.NVarChar).Value = mofaPayment.MethodId;
                dbObject.Cmd.Parameters.Add("@PaymentDate", SqlDbType.NVarChar).Value = mofaPayment.PaymentDate;
                dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.NVarChar).Value = mofaPayment.Amount;
                dbObject.Cmd.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = mofaPayment.Comments;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = mofaPayment.UserId;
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
                queryResult.ErrorFunction = " Travel.DAL.MofaGroupEntry.SaveMofaPayment";
            }
            return queryResult;
        }

        public QueryResult GetPaymentListData(int mgeid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Travel].[USP_MofaPayment_List]";
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mgeid;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);


                queryResult.OtherData1 = oDs.Tables[0];
                queryResult.OtherData2 = oDs.Tables[1];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Hotel.DAL.guestCheckIn.GetGuestListData";
            }
            return queryResult;
        }

        public QueryResult SaveMofaReceipt(tMofaReceipts mofaReceipt)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Travel].[USP_MofaReceipt_Save]";
                dbObject.Cmd.Parameters.Add("@MRID", SqlDbType.Int).Value = 0;
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mofaReceipt.MGEID;
                dbObject.Cmd.Parameters.Add("@TypeId", SqlDbType.Int).Value = mofaReceipt.TypeId;
                dbObject.Cmd.Parameters.Add("@MethodId", SqlDbType.NVarChar).Value = mofaReceipt.MethodId;
                dbObject.Cmd.Parameters.Add("@PaymentDate", SqlDbType.NVarChar).Value = mofaReceipt.PaymentDate;
                dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.NVarChar).Value = mofaReceipt.Amount;
                dbObject.Cmd.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = mofaReceipt.Comments;
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = mofaReceipt.UserId;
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
                queryResult.ErrorFunction = " Travel.DAL.MofaGroupEntry.SaveMofaReceipt";
            }
            return queryResult;
        }

        public QueryResult GetReceiptListData(int mgeid)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "[Travel].[USP_MofaReceipt_List]";
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mgeid;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);


                queryResult.OtherData1 = oDs.Tables[0];
                queryResult.OtherData2 = oDs.Tables[1];
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Hotel.DAL.guestCheckIn.GetGuestListData";
            }
            return queryResult;
        }

        public QueryResult ChangeStatus(int mgeid, int statusId)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Travel.USP_MofaGroupEntry_ChangeStatus";
                dbObject.Cmd.Parameters.Add("@MGEID", SqlDbType.Int).Value = mgeid;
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
                queryResult.ErrorFunction = " Umrah.DAL.arrival.Save";
            }
            return queryResult;
        }
    }
}

