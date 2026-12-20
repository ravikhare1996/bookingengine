using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.DAL;
using System.Data;

namespace ALNASA.PORTAL.BLL.Finance
{
    public class Voucher
    {
        List<BOL.Admin.Table> tables = new List<BOL.Admin.Table>();
        public Voucher()
        {
            tables.Add(new BOL.Admin.Table("FINANCE", "tVoucherMasters", "VoucherId"));
            tables.Add(new BOL.Admin.Table("FINANCE", "tVoucherDetails", "VoucherDetailID"));
        }

        public QueryResult SavePaymentVoucher(tVoucherMasters voucher)
        {
            QueryResult queryResultN = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, voucher.VoucherID);
            int userId = voucher.CreatedBy; 

            if (voucher.VOMManualVoucherNo == null) voucher.VOMManualVoucherNo = "";
            //set voucher type to payment
            voucher.VOMVoucherType = "P";
            //IsSigleEntryVoucher =1 then multi
            if (voucher.IsSigleEntryVoucher == 1)
            {
                //update Transaction Type 
                decimal sumOfCredit = 0;
                foreach (tVoucherDetails vod in voucher.VoucherDetails)
                {
                    vod.TransactionType = "T";
                    sumOfCredit += vod.amount;
                }
                if (sumOfCredit == 0)
                {
                    QueryResult queryResult = new QueryResult();
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = "Finance.BLL.Voucher.PaymentVoucherSave";
                    queryResult.ErrorDesc = "There should be atleast one (Pay To) and transaction amount should be greater than 0";
                }
                //Insert Transaction Type From into voucherdetails
                tVoucherDetails vodF = new tVoucherDetails();
                vodF.TransactionType = "F";
                vodF.voucherDetailId = voucher.voucherDetailId;
                vodF.ledgerId = voucher.LedgerIdFrom;
                vodF.branchId = voucher.BranchId.Value;
                vodF.divisionId = voucher.DivisionId.Value;
                vodF.description = voucher.VOMDescription;
                vodF.amount = sumOfCredit;
                vodF.EmployeeId = voucher.EmployeeId.Value;
                vodF.VehicleId = voucher.VehicleId.Value;
                voucher.VoucherDetails.Add(vodF);
            }
            else
            {
                voucher.VoucherDetails = new List<tVoucherDetails>();
                //From ledger details
                tVoucherDetails vodF = new tVoucherDetails();
                vodF.TransactionType = "F";
                vodF.voucherDetailId = voucher.voucherDetailId;
                vodF.ledgerId = voucher.LedgerIdFrom;
                vodF.branchId = voucher.BranchId.Value;
                vodF.divisionId = voucher.DivisionId.Value;
                vodF.description = voucher.VOMDescription;
                vodF.amount = Convert.ToDecimal(voucher.Amount.Replace(",",""));
                voucher.VoucherDetails.Add(vodF);
                //To ledger details
                tVoucherDetails vodT = new tVoucherDetails();
                vodT.TransactionType = "T";
                vodT.voucherDetailId = voucher.voucherDetailIdTo;
                vodT.ledgerId = voucher.LedgerIdTo;
                vodT.branchId = voucher.BranchIdTo.Value;
                vodT.divisionId = voucher.DivisionIdTo.Value;
                vodT.description = voucher.VOMDescriptionTo;
                vodT.amount = Convert.ToDecimal(voucher.Amount.Replace(",", ""));
                voucher.VoucherDetails.Add(vodT);
            }

            queryResultN =  new DAL.Finance.Voucher().Save(voucher);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResultN.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResultN;
        }

        public QueryResult SaveReceiptVoucher(tVoucherMasters voucher)
        {
            QueryResult queryResultN = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, voucher.VoucherID);
            int userId = voucher.CreatedBy;

            if (voucher.VOMManualVoucherNo == null) voucher.VOMManualVoucherNo = "";
            //set voucher type to Receipt
            voucher.VOMVoucherType = "R";
            //IsSigleEntryVoucher =1 then multi
            if (voucher.IsSigleEntryVoucher == 1)
            {
                //update Transaction Type 
                decimal sumOfDebit = 0;
                foreach (tVoucherDetails vod in voucher.VoucherDetails)
                {
                    vod.TransactionType = "F";
                    sumOfDebit += vod.amount;
                }
                if (sumOfDebit == 0)
                {
                    QueryResult queryResult = new QueryResult();
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorFunction = "Finance.BLL.Voucher.PaymentVoucherSave";
                    queryResult.ErrorDesc = "There should be atleast one (Pay To) and transaction amount should be greater than 0";
                }
                //Insert Transaction Type From into voucherdetails
                tVoucherDetails vodF = new tVoucherDetails();
                vodF.TransactionType = "T";
                vodF.voucherDetailId = voucher.voucherDetailId;
                vodF.ledgerId = voucher.LedgerIdFrom;
                vodF.branchId = voucher.BranchId.Value;
                vodF.divisionId = voucher.DivisionId.Value;
                vodF.description = voucher.VOMDescription;
                vodF.amount = sumOfDebit;
                vodF.EmployeeId = voucher.EmployeeId.Value;
                vodF.VehicleId = voucher.VehicleId.Value;
                voucher.VoucherDetails.Add(vodF);
            }
            else
            {
                voucher.VoucherDetails = new List<tVoucherDetails>();
                //From ledger details
                tVoucherDetails vodF = new tVoucherDetails();
                vodF.TransactionType = "T";
                vodF.voucherDetailId = voucher.voucherDetailIdTo;
                vodF.ledgerId = voucher.LedgerIdFrom;
                vodF.branchId = voucher.BranchId.Value;
                vodF.divisionId = voucher.DivisionId.Value;
                vodF.description = voucher.VOMDescription;
                vodF.amount = Convert.ToDecimal(voucher.Amount.Replace(",", "")); 
                voucher.VoucherDetails.Add(vodF);
                //To ledger details
                tVoucherDetails vodT = new tVoucherDetails();
                vodT.TransactionType = "F";
                vodT.voucherDetailId = voucher.voucherDetailId;
                vodT.ledgerId = voucher.LedgerIdTo;
                vodT.branchId = voucher.BranchIdTo.Value;
                vodT.divisionId = voucher.DivisionIdTo.Value;
                vodT.description = voucher.VOMDescriptionTo;
                vodT.amount = Convert.ToDecimal(voucher.Amount.Replace(",", ""));
                voucher.VoucherDetails.Add(vodT);
            }

            queryResultN = new DAL.Finance.Voucher().Save(voucher);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResultN.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResultN;
        }

        public QueryResult SaveJournalVoucher(tVoucherMasters voucher)
        {
            QueryResult queryResultN = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, voucher.VoucherID);
            int userId = voucher.CreatedBy;

            if (voucher.VOMManualVoucherNo == null) voucher.VOMManualVoucherNo = "";
            //set voucher type to Receipt
            voucher.VOMVoucherType = "J";

            //update Transaction Type 
            decimal sumOfDebit = 0;
            decimal sumOfCredit = 0;
            foreach (tVoucherDetails vod in voucher.VoucherDetails)
            {
                if (vod.accountSide.ToLower() == "dr")
                {
                    vod.TransactionType = "T";
                    sumOfDebit += vod.amount;
                }
                else
                {
                    vod.TransactionType = "F";
                    sumOfCredit += vod.amount;
                }
            }
            if (sumOfDebit != sumOfCredit)
            {
                QueryResult queryResult = new QueryResult();
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = "Finance.BLL.Voucher.SaveJournalVoucher";
                queryResult.ErrorDesc = BOL.Resources.Messages.ErrorDebitCredit;
                return queryResult;
            }

            queryResultN = new DAL.Finance.Voucher().Save(voucher);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResultN.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResultN;
        }

        public DataSet GetDataForGrid(GridParram gridParram)
        {
            return new DAL.Finance.Voucher().GetDataForGrid(gridParram);
        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                DataSet oDs = new DAL.Finance.Voucher().GetDataById(Id);
                tVoucherMasters voucher = oDs.Tables[0].ToList<tVoucherMasters>()[0];
                if (voucher.VOMVoucherType == "P")
                {
                    prepareViewPV(ref voucher, oDs.Tables[1]);
                }
                else if (voucher.VOMVoucherType == "R")
                {
                    prepareViewRV(ref voucher, oDs.Tables[1]);
                }
                else if (voucher.VOMVoucherType == "J")
                {
                    prepareViewJV(ref voucher, oDs.Tables[1]);
                }
                queryResult.ErrorNo = 0;
                queryResult.OtherData = voucher;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " DAL.Finance.Finance.Division.GetDataById";
            }
            return queryResult;
        }

        public void prepareViewPV(ref tVoucherMasters voucher, DataTable oDt)
        {
            if (voucher.IsSigleEntryVoucher == 0)
            {
                int counter = 1;
                foreach (DataRow oDr in oDt.Rows)
                {
                    if (counter > 2) break;
                    if (oDr["TransactionType"].ToString() == "T")
                    {
                        voucher.voucherDetailIdTo = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerIdTo = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionIdTo = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchIdTo = Convert.ToInt32(oDr["BranchId"]);
                        voucher.Amount = Convert.ToDecimal(oDr["Debit"]).ToString();
                        voucher.VOMDescriptionTo = Convert.ToString(oDr["Description"]);
                    }
                    else
                    {
                        voucher.voucherDetailId = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerId = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.LedgerIdFrom = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionId = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchId = Convert.ToInt32(oDr["BranchId"]);
                        voucher.VOMDescription = Convert.ToString(oDr["Description"]);
                    }
                    counter += 1;
                }
            }
            else
            {
                voucher.VoucherDetails = new List<tVoucherDetails>();

                foreach (DataRow oDr in oDt.Rows)
                {
                    if (oDr["TransactionType"].ToString() == "T")
                    {
                        tVoucherDetails vod = new tVoucherDetails();
                        vod.voucherDetailId = Convert.ToInt32(oDr["VoucherDetailId"]);
                        vod.ledgerId = Convert.ToInt32(oDr["LedgerId"]);
                        vod.divisionId = Convert.ToInt32(oDr["DivisionId"]);
                        vod.branchId = Convert.ToInt32(oDr["BranchId"]);
                        vod.amount = Convert.ToDecimal(oDr["Debit"]);
                        vod.description = Convert.ToString(oDr["Description"]);
                        vod.EmployeeId = Convert.ToInt32(oDr["EmployeeId"]);
                        vod.VehicleId = Convert.ToInt32(oDr["VehicleId"]);
                        voucher.VoucherDetails.Add(vod);
                    }
                    else
                    {
                        voucher.voucherDetailId = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerId = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.LedgerIdFrom = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionId = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchId = Convert.ToInt32(oDr["BranchId"]);
                        voucher.VOMDescription = Convert.ToString(oDr["Description"]);
                        voucher.EmployeeId = Convert.ToInt32(oDr["EmployeeId"]);
                        voucher.VehicleId = Convert.ToInt32(oDr["VehicleId"]);
                    }
                }
            }
        }

        public void prepareViewRV(ref tVoucherMasters voucher, DataTable oDt)
        {
            if (voucher.IsSigleEntryVoucher == 0)
            {
                foreach (DataRow oDr in oDt.Rows)
                {
                    if (oDr["TransactionType"].ToString() == "T")
                    {
                        voucher.voucherDetailId = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.voucherDetailIdTo = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerId = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.LedgerIdFrom = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionId = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchId = Convert.ToInt32(oDr["BranchId"]);
                        voucher.VOMDescription = Convert.ToString(oDr["Description"]);
                    }
                    else
                    {
                        voucher.voucherDetailId = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerIdTo = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionIdTo = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchIdTo = Convert.ToInt32(oDr["BranchId"]);
                        voucher.Amount = Convert.ToDecimal(oDr["Credit"]).ToString();
                        voucher.VOMDescriptionTo = Convert.ToString(oDr["Description"]);
                    }
                }
            }
            else
            {
                voucher.VoucherDetails = new List<tVoucherDetails>();

                foreach (DataRow oDr in oDt.Rows)
                {
                    if (oDr["TransactionType"].ToString() == "T")
                    {
                        voucher.voucherDetailId = Convert.ToInt32(oDr["voucherDetailId"]);
                        voucher.LedgerId = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.LedgerIdFrom = Convert.ToInt32(oDr["LedgerId"]);
                        voucher.DivisionId = Convert.ToInt32(oDr["DivisionId"]);
                        voucher.BranchId = Convert.ToInt32(oDr["BranchId"]);
                        voucher.VOMDescription = Convert.ToString(oDr["Description"]);
                        voucher.EmployeeId = Convert.ToInt32(oDr["EmployeeId"]);
                        voucher.VehicleId = Convert.ToInt32(oDr["VehicleId"]);
                    }
                    else
                    {
                        tVoucherDetails vod = new tVoucherDetails();
                        vod.voucherDetailId = Convert.ToInt32(oDr["VoucherDetailId"]);
                        vod.ledgerId = Convert.ToInt32(oDr["LedgerId"]);
                        vod.divisionId = Convert.ToInt32(oDr["DivisionId"]);
                        vod.branchId = Convert.ToInt32(oDr["BranchId"]);
                        vod.amount = Convert.ToDecimal(oDr["Credit"]);
                        vod.description = Convert.ToString(oDr["Description"]);
                        vod.EmployeeId = Convert.ToInt32(oDr["EmployeeId"]);
                        vod.VehicleId = Convert.ToInt32(oDr["VehicleId"]);
                        voucher.VoucherDetails.Add(vod);
                    }
                }
            }
        }

        public void prepareViewJV(ref tVoucherMasters voucher, DataTable oDt)
        {
            voucher.IsSigleEntryVoucher = 1;
            voucher.VoucherDetails = new List<tVoucherDetails>();

            foreach (DataRow oDr in oDt.Rows)
            {
                tVoucherDetails vod = new tVoucherDetails();
                vod.voucherDetailId = Convert.ToInt32(oDr["VoucherDetailId"]);
                vod.ledgerId = Convert.ToInt32(oDr["LedgerId"]);
                vod.divisionId = Convert.ToInt32(oDr["DivisionId"]);
                vod.branchId = Convert.ToInt32(oDr["BranchId"]);
                vod.amount = Convert.ToInt32(oDr["Debit"]);
                vod.description = Convert.ToString(oDr["Description"]);
                vod.EmployeeId = Convert.ToInt32(oDr["EmployeeId"]);
                vod.VehicleId = Convert.ToInt32(oDr["VehicleId"]);
                voucher.VoucherDetails.Add(vod);
                if (oDr["TransactionType"].ToString() == "T")
                {
                    vod.amount = Convert.ToDecimal(oDr["Debit"]);
                    vod.accountSide = "dr";
                }
                else
                {
                    vod.amount = Convert.ToDecimal(oDr["Credit"]);
                    vod.accountSide = "cr";
                }
            }
        }

        public Boolean IsVoucherNumberMandatory(int companyId)
        {
            var customization = (tCustomization)new BLL.Finance.Customization().GetCustomization(companyId).OtherData;
            return customization.IsVoucherNoMandatory;
        }

        public QueryResult Post(int Id)
        {
            return new DAL.Finance.Voucher().Post(Id);
        }

        public QueryResult Post(VoucherPosting voucherPosting)
        {
            return new DAL.Finance.Voucher().Post(voucherPosting);
        }

        public QueryResult DeleteByIds(VoucherPosting voucherPosting)
        {
            return new DAL.Finance.Voucher().DeleteByIds(voucherPosting);
        }


        



        public QueryResult Delete(int Id,int userId)
        {
            QueryResult queryResultN = new QueryResult();
            DataSet oDsOld = new DAL.Admin.Account().GetTablesData(tables, Id);

            queryResultN = new DAL.Finance.Voucher().Delete(Id);

            DataSet oDsNew = new DAL.Admin.Account().GetTablesData(tables, queryResultN.RecordId);
            BLL.Admin.Account.AuditLog(tables, oDsOld, oDsNew, userId);
            return queryResultN;
        }

        public DataSet VoucherPDF(int voucherId, string voucherType)
        {
            return new DAL.Finance.Voucher().VoucherPDF(voucherId, voucherType);
        }
        public DataTable ChangeFinancialYear(int FinYearID)
        {
            return new DAL.Finance.Voucher().ChangeFinancialYear(FinYearID);
        }



    }
}
