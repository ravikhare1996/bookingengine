using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;

namespace ALNASA.PORTAL.DAL.Finance
{
    public class Voucher
    {
        DBObject dbObject = null;
        public Voucher()
        {
            dbObject = new DBObject();
        }

        public QueryResult Save(tVoucherMasters voucher)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.beginTrans();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Finance.USP_Voucher_Log";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = voucher.VoucherID;
                //dbObject.Cmd.ExecuteNonQuery();
                //Voucher Master
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Finance.USP_VoucherMaster_Ins";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = voucher.VoucherID;
                dbObject.Cmd.Parameters.Add("@VoucherType", SqlDbType.VarChar).Value = voucher.VOMVoucherType;
                dbObject.Cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = voucher.CompanyID;
                dbObject.Cmd.Parameters.Add("@FinYearID", SqlDbType.Int).Value = voucher.FinYearID;
                dbObject.Cmd.Parameters.Add("@ManualVoucherNo", SqlDbType.NVarChar).Value = voucher.VOMManualVoucherNo;
                dbObject.Cmd.Parameters.Add("@VoucherDate", SqlDbType.VarChar).Value = voucher.VOMVoucherDate;
                dbObject.Cmd.Parameters.Add("@PayedReceivedBy", SqlDbType.NVarChar).Value = voucher.VOMPayedReceivedBy;
                dbObject.Cmd.Parameters.Add("@PaymentType", SqlDbType.Int).Value = voucher.VOMPayRepType;
                dbObject.Cmd.Parameters.Add("@BankType", SqlDbType.Int).Value = voucher.VOMBankType;
                if (voucher.VOMBankTransferDate == null)
                    dbObject.Cmd.Parameters.Add("@BankTransferDate", SqlDbType.VarChar).Value = DBNull.Value;
                else
                    dbObject.Cmd.Parameters.Add("@BankTransferDate", SqlDbType.VarChar).Value = voucher.VOMBankTransferDate;
                dbObject.Cmd.Parameters.Add("@ChequeNo", SqlDbType.NVarChar).Value = voucher.VOMChequeNo;
                dbObject.Cmd.Parameters.Add("@ChequePayeeName", SqlDbType.NVarChar).Value = voucher.VOMChequePayeeName;
                if (voucher.VOMChequeDate == null)
                    dbObject.Cmd.Parameters.Add("@ChequeDate", SqlDbType.VarChar).Value = DBNull.Value;
                else
                    dbObject.Cmd.Parameters.Add("@ChequeDate", SqlDbType.VarChar).Value = voucher.VOMChequeDate;
                dbObject.Cmd.Parameters.Add("@PlaceOfIssue", SqlDbType.NVarChar).Value = voucher.VOMPlaceOfIssue;
                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = voucher.VOMDescription;
                dbObject.Cmd.Parameters.Add("@IsSingle", SqlDbType.Bit).Value = Convert.ToBoolean(voucher.IsSigleEntryVoucher);
                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = voucher.CreatedBy;
                int vouhcerId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (voucher.VoucherID > 0) vouhcerId = voucher.VoucherID;

                if (vouhcerId > 0)
                {
                    foreach (tVoucherDetails vod in voucher.VoucherDetails)
                    {
                        dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                        dbObject.Cmd.Parameters.Clear();
                        dbObject.Cmd.CommandText = "Finance.USP_VoucherDetail_Ins";
                        dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                        dbObject.Cmd.Parameters.Add("@VoucherDetailID", SqlDbType.Int).Value = vod.voucherDetailId;
                        dbObject.Cmd.Parameters.Add("@TransactionType", SqlDbType.VarChar).Value = vod.TransactionType;
                        dbObject.Cmd.Parameters.Add("@LedgerId", SqlDbType.Int).Value = vod.ledgerId;
                        dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = voucher.FinYearID;
                        dbObject.Cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = vod.branchId;
                        dbObject.Cmd.Parameters.Add("@DivisionId", SqlDbType.Int).Value = vod.divisionId;
                        if (vod.TransactionType == "T")
                        {
                            dbObject.Cmd.Parameters.Add("@Debit", SqlDbType.Decimal).Value = vod.amount;
                            dbObject.Cmd.Parameters.Add("@Credit", SqlDbType.Decimal).Value = 0;
                        }
                        else if (vod.TransactionType == "F")
                        {
                            dbObject.Cmd.Parameters.Add("@Debit", SqlDbType.Decimal).Value = 0;
                            dbObject.Cmd.Parameters.Add("@Credit", SqlDbType.Decimal).Value = vod.amount;
                        }
                        dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = vod.description;
                        dbObject.Cmd.Parameters.Add("@CostCenterApplicable", SqlDbType.Int).Value = 0;
                        dbObject.Cmd.Parameters.Add("@VoucherDate", SqlDbType.VarChar).Value = voucher.VOMVoucherDate;
                        dbObject.Cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = vod.EmployeeId;
                        dbObject.Cmd.Parameters.Add("@VehicleId", SqlDbType.Int).Value = vod.VehicleId;
                        dbObject.Cmd.ExecuteNonQuery();
                    }
                    queryResult.ErrorNo = 0;
                    queryResult.RecordId = vouhcerId;
                    if (voucher.IsSigleEntryVoucher == 0) {
                        if (voucher.VOMVoucherType == "P")
                        {
                            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                            dbObject.Cmd.Parameters.Clear();
                            dbObject.Cmd.CommandText = "Umrah.USP_PaymentDetail_UnFlag";
                            dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                            dbObject.Cmd.ExecuteNonQuery();
                            foreach (tPaymentDetails payment in voucher.PaymentDetails)
                            {
                                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                                dbObject.Cmd.Parameters.Clear();
                                dbObject.Cmd.CommandText = "Umrah.USP_PaymentDetail_Save";
                                dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                                dbObject.Cmd.Parameters.Add("@TripRequestId", SqlDbType.Int).Value = payment.TripRequestId;
                                dbObject.Cmd.Parameters.Add("@DataId", SqlDbType.Int).Value = payment.DataId;
                                dbObject.Cmd.Parameters.Add("@RequestNo", SqlDbType.NVarChar).Value = payment.RequestNo;
                                dbObject.Cmd.Parameters.Add("@RequestDate", SqlDbType.NVarChar).Value = payment.RequestDate;
                                dbObject.Cmd.Parameters.Add("@Type", SqlDbType.NVarChar).Value = payment.Type;
                                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = payment.Description;
                                dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = payment.Amount;
                                dbObject.Cmd.Parameters.Add("@Profit", SqlDbType.NVarChar).Value = payment.Profit;
                                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = voucher.CreatedBy;
                                dbObject.Cmd.ExecuteNonQuery();
                            }
                            if (voucher.BankCharges > 0)
                            {
                                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                                dbObject.Cmd.Parameters.Clear();
                                dbObject.Cmd.CommandText = "Finance.USP_Voucher_BankCharges";
                                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = voucher.CompanyID;
                                dbObject.Cmd.Parameters.Add("@FinYearId", SqlDbType.Int).Value = voucher.FinYearID;
                                dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                                dbObject.Cmd.Parameters.Add("@BankCharges", SqlDbType.Decimal).Value = voucher.BankCharges;
                                dbObject.Cmd.Parameters.Add("@BankChargesVAT", SqlDbType.Decimal).Value = voucher.BankChargesVAT;
                                dbObject.Cmd.ExecuteNonQuery();
                            }
                        }
                        else if (voucher.VOMVoucherType == "R")
                        {
                            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                            dbObject.Cmd.Parameters.Clear();
                            dbObject.Cmd.CommandText = "Umrah.USP_ReceiptDetail_UnFlag";
                            dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                            dbObject.Cmd.ExecuteNonQuery();
                            foreach (tPaymentDetails payment in voucher.PaymentDetails)
                            {
                                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                                dbObject.Cmd.Parameters.Clear();
                                dbObject.Cmd.CommandText = "Umrah.USP_ReceiptDetail_Save";
                                dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                                dbObject.Cmd.Parameters.Add("@TripRequestId", SqlDbType.Int).Value = payment.TripRequestId;
                                dbObject.Cmd.Parameters.Add("@RequestNo", SqlDbType.NVarChar).Value = payment.RequestNo;
                                dbObject.Cmd.Parameters.Add("@RequestDate", SqlDbType.NVarChar).Value = payment.RequestDate;
                                dbObject.Cmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = payment.Description;
                                dbObject.Cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = payment.Amount;
                                dbObject.Cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = voucher.CreatedBy;
                                dbObject.Cmd.ExecuteNonQuery();
                            }
                        }

                        if (voucher.VOMVoucherType == "P" || voucher.VOMVoucherType == "R")
                        {
                            dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                            dbObject.Cmd.Parameters.Clear();
                            dbObject.Cmd.CommandText = "Finance.USP_Voucher_Upd_PaymentReceiptStatus";
                            dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                            dbObject.Cmd.Parameters.Add("@VoucherType", SqlDbType.VarChar).Value = voucher.VOMVoucherType;
                            dbObject.Cmd.ExecuteNonQuery();
                        }
                    }
                    dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "Finance.USP_FixBalances_NextYear";
                    dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = vouhcerId;
                    dbObject.Cmd.ExecuteNonQuery();
                    dbObject.commitTrans();
                }
                else
                {
                    dbObject.rollBackTrans();
                    queryResult.ErrorDesc = "Error while saving to voucher master";
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = " Finance.DAL.Voucher.Save";
                }
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.Voucher.Save";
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
            if (gridParram.SearchValue == null)
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = DBNull.Value;
            else
                dbObject.Cmd.Parameters.Add("@SearchValue", SqlDbType.NVarChar).Value = gridParram.SearchValue;
            dbObject.Cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = gridParram.Flag;
            dbObject.Da.SelectCommand = dbObject.Cmd;
            dbObject.Da.Fill(oDs);

            return oDs;
        }

        public DataSet GetDataById(int Id)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Voucher_SelById";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = Id;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {

            }
            return oDs;
        }

        public QueryResult Post(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Voucher_Post";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.Voucher.Post";
            }
            return queryResult;
        }

        public QueryResult Post(VoucherPosting voucherPosting)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Voucher_Post";
                dbObject.beginTrans();
                foreach (tVoucherMasters voucher in voucherPosting.Vouchers)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = voucher.VoucherID;
                    dbObject.Cmd.ExecuteNonQuery();
                }
                queryResult.ErrorNo = 0;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.Voucher.Post";
            }
            return queryResult;
        }



        public QueryResult DeleteByIds(VoucherPosting voucherPosting)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_VoucherMaster_Del";
                dbObject.beginTrans();
                foreach (tVoucherMasters voucher in voucherPosting.Vouchers)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = voucher.VoucherID;
                    dbObject.Cmd.ExecuteNonQuery();
                }
                queryResult.ErrorNo = 0;
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.Voucher.DeleteByIds";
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
                dbObject.Cmd.CommandText = "Finance.USP_VoucherMaster_Del";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());
                if (queryResult.RecordId != 0)
                {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = BOL.Resources.Messages.VoucherDelete;
                    queryResult.ErrorFunction = " Finance.DAL.Voucher.Delete";
                }
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.Parameters.Clear();
                dbObject.Cmd.CommandText = "Finance.USP_FixBalances_NextYear";
                dbObject.Cmd.Parameters.Add("@VoucherID", SqlDbType.Int).Value = Id;
                dbObject.Cmd.ExecuteNonQuery();
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Finance.DAL.Voucher.Delete";
            }
            return queryResult;
        }

        public DataSet VoucherPDF(int voucherId, string voucherType)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_Voucher_PDF";
                dbObject.Cmd.Parameters.Add("@VoucherId", SqlDbType.Int).Value = voucherId;
                dbObject.Cmd.Parameters.Add("@VoucherType", SqlDbType.VarChar).Value = voucherType;
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
        public DataTable ChangeFinancialYear(int FinYearID)
        {
            DataTable oDt = new DataTable();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Finance.USP_ChangeFinancialYear";
                dbObject.Cmd.Parameters.Add("@FinYearID", SqlDbType.Int).Value = FinYearID;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDt);
                return oDt;
            }
            catch (Exception ex)
            {

                return oDt;
            }

        }
    }
}
