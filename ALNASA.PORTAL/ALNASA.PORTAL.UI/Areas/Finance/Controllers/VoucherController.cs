using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.BOL.Resources;
using ALNASA.PORTAL.BOL;using ALNASA.PORTAL.BOL.Admin;using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;using ALNASA.PORTAL.BLL.Admin;using ALNASA.PORTAL.BLL.Finance;
using ALNASA.PORTAL.UI.Controllers;
using Newtonsoft.Json;
using System.Data;
using ALNASA.PORTAL.Common;

using System.IO;

namespace ALNASA.PORTAL.UI.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class VoucherController : BaseController
    {
        #region======= Payment Voucher ========
        public ActionResult PaymentVoucher()
        {
            string datenow = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "PaymentVoucher").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.VoucherType = "P";
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.FinYearId = this.FinYearId;
            if (DateTime.ParseExact(datenow, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")) > DateTime.ParseExact(this.FinEndDate, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")))
            {
                ViewBag.Date1 = this.FinStartDate;
                ViewBag.Date2 = this.FinEndDate;
            }
            else
            {
                ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
                ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            }
            //ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
            //ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            return View();
        }

        public ActionResult AddPaymentVoucher(int id)
        {

            ViewBag.IsVoucherNoMandatory = new Voucher().IsVoucherNumberMandatory(this.CompanyId);
            ViewBag.PaymentType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("paymentType", this.CurrentLanguage));
            ViewBag.BankType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("bankType", this.CurrentLanguage));
            var branches = new Combos().GetBranches(this.CompanyId,this.CurrentLanguage);
            branches.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            var divisions = new Combos().GetDivisions(this.CompanyId);
            divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Divisions = JsonConvert.SerializeObject(divisions);
            ViewBag.BankLedgers = JsonConvert.SerializeObject(new Combos().GetBankLedgers(this.CompanyId, this.FinYearId));
            ViewBag.CashLedgers = JsonConvert.SerializeObject(new Combos().GetCashLedgers(this.CompanyId, this.FinYearId));
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            var employees = new Combos().GetEmployees(this.CompanyId, this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            var voucher = new tVoucherMasters();
            voucher.VOMVoucherDate = GetVoucherDate();
            voucher.IsSigleEntryVoucher = id;
            ViewData.Model = voucher;
            voucher.PaymentDetails = new List<tPaymentDetails>();

            tCompanySettings settings = (tCompanySettings)new BLL.Admin.Company().GetSettings(this.CompanyId).OtherData;
            ViewBag.VatPercent = settings.VatPercent;
            ViewBag.VatLedgerId = 0;//settings.VatPurchaseAccount;

            return PartialView("~/Areas/Finance/Views/Voucher/AddPaymentVoucher.cshtml");
        }

        [ValidateAntiForgeryToken()]
        public string SavePaymentVoucher(tVoucherMasters voucher)
        {
            try
            {
                if (voucher.LedgerId == 0) throw new Exception("Invalid data");
                voucher.LedgerIdFrom = voucher.LedgerId;
                if (voucher.IsSigleEntryVoucher == 1)
                {
                    voucher.VoucherDetails = JsonConvert.DeserializeObject<List<tVoucherDetails>>(voucher.FromToLedgerDetails);
                }
                else {
                    voucher.PaymentDetails = JsonConvert.DeserializeObject<List<tPaymentDetails>>(voucher.JSONPaymentDetails);
                    //if (voucher.PaymentDetails.Count <= 0 && voucher.VoucherID > 0)
                    //{
                    //    voucher.PaymentDetails = new BLL.Agent.Itinerary().SelectedSuppliersData(this.CompanyId, voucher.VoucherID, this.CurrentLanguage).ToList<tPaymentDetails>();
                    //}
                }
                voucher.CompanyID = this.CompanyId;
                voucher.FinYearID = this.FinYearId;
                voucher.CreatedBy = this.UserId;
                QueryResult queryResult = new Voucher().SavePaymentVoucher(voucher);
                return JsonConvert.SerializeObject(queryResult);
            }
            catch (Exception ex)
            {
                QueryResult queryResult = new QueryResult();
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                queryResult.ErrorFunction = "ALNASA.PORTAL.UI.VoucherController.SavePaymentVoucher";
                return JsonConvert.SerializeObject(queryResult);
            }

        }
        #endregion

        #region======= Receipt Voucher ========
        public ActionResult ReceiptVoucher()
        {
            string datenow = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "ReceiptVoucher").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.VoucherType = "R";
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.FinYearId = this.FinYearId;
            if (DateTime.ParseExact(datenow, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")) > DateTime.ParseExact(this.FinEndDate, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")))
            {
                ViewBag.Date1 = this.FinStartDate;
                ViewBag.Date2 = this.FinEndDate;
            }
            else
            {
                ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
                ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            }
            //ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
            //ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            return View();
        }

        public ActionResult AddReceiptVoucher(int id)
        {
            ViewBag.IsVoucherNoMandatory = new Voucher().IsVoucherNumberMandatory(this.CompanyId);
            ViewBag.PaymentType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("paymentType", this.CurrentLanguage));
            ViewBag.BankType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("bankType", this.CurrentLanguage));
            var branches = new Combos().GetBranches(this.CompanyId,this.CurrentLanguage);
            branches.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            var divisions = new Combos().GetDivisions(this.CompanyId);
            divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Divisions = JsonConvert.SerializeObject(divisions);
            ViewBag.BankLedgers = JsonConvert.SerializeObject(new Combos().GetBankLedgers(this.CompanyId, this.FinYearId));
            ViewBag.CashLedgers = JsonConvert.SerializeObject(new Combos().GetCashLedgers(this.CompanyId, this.FinYearId));
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            var employees = new Combos().GetEmployees(this.CompanyId, this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            var voucher = new tVoucherMasters();
            voucher.VOMVoucherDate = GetVoucherDate();
            voucher.IsSigleEntryVoucher = id;
            ViewData.Model = voucher;
            voucher.PaymentDetails = new List<tPaymentDetails>();

            tCompanySettings settings = (tCompanySettings)new BLL.Admin.Company().GetSettings(this.CompanyId).OtherData;
            ViewBag.VatPercent = settings.VatPercent;
            ViewBag.VatLedgerId = 0;//settings.VatSaleAccount;

            return PartialView("~/Areas/Finance/Views/Voucher/AddReceiptVoucher.cshtml");
        }

        [ValidateAntiForgeryToken()]
        public string SaveReceiptVoucher(tVoucherMasters voucher)
        {
            try
            {
                if (voucher.LedgerId == 0) throw new Exception("Invalid data");
                voucher.LedgerIdFrom = voucher.LedgerId;
                if (voucher.IsSigleEntryVoucher == 1)
                {
                    voucher.VoucherDetails = JsonConvert.DeserializeObject<List<tVoucherDetails>>(voucher.FromToLedgerDetails);
                }
                else
                {
                    voucher.PaymentDetails = JsonConvert.DeserializeObject<List<tPaymentDetails>>(voucher.JSONPaymentDetails);
                    //if (voucher.PaymentDetails.Count <= 0 && voucher.VoucherID>0)
                    //{
                    //    voucher.PaymentDetails = new BLL.Agent.Itinerary().SelectedAgentsData(this.CompanyId, voucher.VoucherID, this.CurrentLanguage).ToList<tPaymentDetails>();
                    //}
                }
                voucher.CompanyID = this.CompanyId;
                voucher.FinYearID = this.FinYearId;
                voucher.CreatedBy = this.UserId;
                QueryResult queryResult = new Voucher().SaveReceiptVoucher(voucher);
                return JsonConvert.SerializeObject(queryResult);
            }
            catch (Exception ex)
            {
                QueryResult queryResult = new QueryResult();
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                queryResult.ErrorFunction = "ALNASA.PORTAL.UI.VoucherController.SaveReceiptVoucher";
                return JsonConvert.SerializeObject(queryResult);
            }

        }
        #endregion

        #region======= Journal Voucher ========
        public ActionResult JournalVoucher()
        {
            string datenow = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "JournalVoucher").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.VoucherType = "J";
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.FinYearId = this.FinYearId;
            if (DateTime.ParseExact(datenow, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")) > DateTime.ParseExact(this.FinEndDate, "dd/MM/yyyy", new System.Globalization.CultureInfo("en")))
            {
                ViewBag.Date1 = this.FinStartDate;
                ViewBag.Date2 = this.FinEndDate;
            }
            else
            {
                ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
                ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            }
            //ViewBag.Date1 = "01/" + DateTime.Now.Month + "/" + (DateTime.Now.Year);
            //ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));
            return View();
        }

        public ActionResult AddJournalVoucher(int id)
        {
            tCompanySettings settings = (tCompanySettings)new BLL.Admin.Company().GetSettings(this.CompanyId).OtherData;
            ViewBag.VatPercent = settings.VatPercent;
            ViewBag.VatLedgerIdP = 0;// settings.VatPurchaseAccount;
            ViewBag.VatLedgerIdS = 0;// settings.VatSaleAccount;

            ViewBag.IsVoucherNoMandatory = new Voucher().IsVoucherNumberMandatory(this.CompanyId);
            var branches = new Combos().GetBranches(this.CompanyId,this.CurrentLanguage);
            branches.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            var divisions = new Combos().GetDivisions(this.CompanyId);
            divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Divisions = JsonConvert.SerializeObject(divisions);
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            ViewBag.AccountTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("accountType", this.CurrentLanguage));
            var employees = new Combos().GetEmployees(this.CompanyId,this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            var voucher = new tVoucherMasters();
            voucher.VOMVoucherDate = GetVoucherDate();
            voucher.IsSigleEntryVoucher = id;
            ViewData.Model = voucher;

            
            return PartialView("~/Areas/Finance/Views/Voucher/AddJournalVoucher.cshtml");
        }

        [ValidateAntiForgeryToken()]
        public string SaveJournalVoucher(tVoucherMasters voucher)
        {
            try
            {
                voucher.VoucherDetails = JsonConvert.DeserializeObject<List<tVoucherDetails>>(voucher.FromToLedgerDetails);
                voucher.CompanyID = this.CompanyId;
                voucher.FinYearID = this.FinYearId;
                voucher.CreatedBy = this.UserId;
                QueryResult queryResult = new Voucher().SaveJournalVoucher(voucher);
                return JsonConvert.SerializeObject(queryResult);
            }
            catch (Exception ex)
            {
                QueryResult queryResult = new QueryResult();
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                queryResult.ErrorFunction = "ALNASA.PORTAL.UI.VoucherController.SaveJournalVoucher";
                return JsonConvert.SerializeObject(queryResult);
            }

        }
        #endregion

        public ActionResult View(int id)
        {

            ViewBag.PaymentType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("paymentType", this.CurrentLanguage));
            ViewBag.BankType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("bankType", this.CurrentLanguage));
            var branches = new Combos().GetBranches(this.CompanyId,this.CurrentLanguage);
            branches.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            var divisions = new Combos().GetDivisions(this.CompanyId);
            divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Divisions = JsonConvert.SerializeObject(divisions);
            ViewBag.BankLedgers = JsonConvert.SerializeObject(new Combos().GetBankLedgers(this.CompanyId, this.FinYearId));
            ViewBag.CashLedgers = JsonConvert.SerializeObject(new Combos().GetCashLedgers(this.CompanyId, this.FinYearId));
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            ViewBag.AccountTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("accountType", this.CurrentLanguage));
            var employees = new Combos().GetEmployees(this.CompanyId, this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            tVoucherMasters voucher = (tVoucherMasters)new Voucher().GetDataById(id).OtherData;
            ViewData.Model = voucher;
            tCustomization tCustomization = (tCustomization)new Customization().GetCustomization(this.CompanyId).OtherData;
            ViewBag.PostingType = tCustomization.PostingType;

            tCompanySettings settings = (tCompanySettings)new BLL.Admin.Company().GetSettings(this.CompanyId).OtherData;
            ViewBag.VatPercent = settings.VatPercent;
            

            if (voucher.IsSigleEntryVoucher == 1)
            {
                voucher.FromToLedgerDetails = JsonConvert.SerializeObject(voucher.VoucherDetails);
            }
            //int companyId
            if (voucher.VOMVoucherType == "P")
            {
                ViewBag.VatLedgerId = 0;//settings.VatPurchaseAccount;
                voucher.JSONPaymentDetails = "[]";//JsonConvert.SerializeObject(new BLL.Agent.Itinerary().SelectedSuppliersData(this.CompanyId, voucher.VoucherID, this.CurrentLanguage));
                return PartialView("~/Areas/Finance/Views/Voucher/AddPaymentVoucher.cshtml");
            }
            else if (voucher.VOMVoucherType == "R")
            {
                ViewBag.VatLedgerId = 0;//settings.VatSaleAccount;
                voucher.JSONPaymentDetails = "[]";//JsonConvert.SerializeObject(new BLL.Agent.Itinerary().SelectedAgentsData(this.CompanyId, voucher.VoucherID, this.CurrentLanguage));
                return PartialView("~/Areas/Finance/Views/Voucher/AddReceiptVoucher.cshtml");
            }
            else if (voucher.VOMVoucherType == "J")
            {
                ViewBag.VatLedgerIdP = 0;//settings.VatPurchaseAccount;
                ViewBag.VatLedgerIdS = 0;//settings.VatSaleAccount;
                return PartialView("~/Areas/Finance/Views/Voucher/AddJournalVoucher.cshtml");
            }
            return null;
        }

        public ActionResult Copy(int id)
        {
            ViewBag.PaymentType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("paymentType", this.CurrentLanguage));
            ViewBag.BankType = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("bankType", this.CurrentLanguage));
            var branches = new Combos().GetBranches(this.CompanyId,this.CurrentLanguage);
            branches.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            var divisions = new Combos().GetDivisions(this.CompanyId);
            divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.Divisions = JsonConvert.SerializeObject(divisions);
            ViewBag.BankLedgers = JsonConvert.SerializeObject(new Combos().GetBankLedgers(this.CompanyId, this.FinYearId));
            ViewBag.CashLedgers = JsonConvert.SerializeObject(new Combos().GetCashLedgers(this.CompanyId, this.FinYearId));
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            ViewBag.AccountTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("accountType", this.CurrentLanguage));
            tVoucherMasters voucher = (tVoucherMasters)new Voucher().GetDataById(id).OtherData;
            ViewData.Model = voucher;
            tCustomization tCustomization = (tCustomization)new Customization().GetCustomization(this.CompanyId).OtherData;
            ViewBag.PostingType = tCustomization.PostingType;
            voucher.VoucherID = 0;
            ViewBag.Copy = true;
            if (voucher.IsSigleEntryVoucher == 1)
            {
                foreach (tVoucherDetails vod in voucher.VoucherDetails)
                {
                    vod.voucherDetailId = 0;
                }
                voucher.FromToLedgerDetails = JsonConvert.SerializeObject(voucher.VoucherDetails);
            }
            //int companyId
            if (voucher.VOMVoucherType == "P")
            {
                return PartialView("~/Areas/Finance/Views/Voucher/AddPaymentVoucher.cshtml");
            }
            else if (voucher.VOMVoucherType == "R")
            {
                return PartialView("~/Areas/Finance/Views/Voucher/AddReceiptVoucher.cshtml");
            }
            else if (voucher.VOMVoucherType == "J")
            {
                return PartialView("~/Areas/Finance/Views/Voucher/AddJournalVoucher.cshtml");
            }
            return null;
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Post(int id)
        {
            QueryResult queryResult = new Voucher().Post(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult VoucherPosting()
        {
            ViewBag.VoucherTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("voucherTypes", this.CurrentLanguage));
            ViewData.Model = new VoucherPosting();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string PostByDate(VoucherPosting voucherPosting)
        {
            voucherPosting.Vouchers = JsonConvert.DeserializeObject<List<tVoucherMasters>>(voucherPosting.JSONVouchers);
            QueryResult queryResult = new Voucher().Post(voucherPosting);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string DeleteByDate(VoucherPosting voucherPosting)
        {
            voucherPosting.Vouchers = JsonConvert.DeserializeObject<List<tVoucherMasters>>(voucherPosting.JSONVouchers);
            QueryResult queryResult = new Voucher().DeleteByIds(voucherPosting);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new Voucher().Delete(id,this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult VoucherPostingData(VoucherPosting voucherPosting)
        {
            ViewBag.VoucherType = voucherPosting.VoucherType;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.FinYearId = this.FinYearId;
            if (voucherPosting.VoucherFromDate == null)
            {
                voucherPosting.VoucherFromDate = "01/01/2000";
            }
            if (voucherPosting.VoucherToDate == null)
            {
                voucherPosting.VoucherToDate = "01/01/3000";
            }
            ViewBag.FromDate = voucherPosting.VoucherFromDate;
            ViewBag.ToDate = voucherPosting.VoucherToDate;
            return View();
        }

        [HttpPost]
        public string ExportVoucherToPDF(int voucherId, string voucherType,string type="invoice")
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = voucherType + "_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                tVoucherMasters voucher = (tVoucherMasters)new Voucher().GetDataById(voucherId).OtherData;
                if (voucher.VOMVoucherType == "J") voucherType = "Journal";
                else if (voucher.VOMVoucherType == "P") voucherType = "Payment";
                else if (voucher.VOMVoucherType == "R") voucherType = "Receipt";

                oDs = new Voucher().VoucherPDF(voucherId, voucherType);
                DataTable oDtH = oDs.Tables[0];
                DataTable oDtD = oDs.Tables[1];
                
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string strHeader = "";
                if (this.CurrentLanguage == "en")
                {
                    if (voucherType == "Receipt") strHeader = "Receipt Voucher";
                    if (voucherType == "Payment") strHeader = "Payment Voucher";
                    if (voucherType == "Journal")
                    {
                        if (type == "invoice") strHeader = "Journal Voucher";
                        else if (type == "creditnote") strHeader = "Credit Note";
                        else if (type == "debitnote") strHeader = "Debit Note";
                    }
                }
                else
                {
                    if (voucherType == "Receipt") strHeader = "سند قبض";
                    if (voucherType == "Payment") strHeader = "سند صرف";
                    if (voucherType == "Journal") strHeader = "سند قيد";
                    if (voucherType == "Journal")
                    {
                        if (type == "invoice") strHeader = "قيد اليومية";
                        else if (type == "creditnote") strHeader = "إشعار دائن";
                        else if (type == "debitnote") strHeader = "إشعار مدين";
                    }
                    
                }
                List<ALNASA.PORTAL.Common.PDFColumn> pdfColumns = new List<PDFColumn>();
                List<InfoRow> infoRows = new List<InfoRow>();
                if (voucherType == "Receipt")
                {
                    pdfColumns = GetReceiptVoucherColumns();
                    infoRows = GetInfoRows_ReceiptVoucher(oDtH);
                }
                if (voucherType == "Payment")
                {
                    pdfColumns = GetPaymentVoucherColumns();
                    infoRows = GetInfoRows_PaymentVoucher(oDtH);
                }
                if (voucherType == "Journal")
                {
                    pdfColumns = GetJournalVoucherColumns();
                    infoRows = GetInfoRows_JournalVoucher(oDtH);
                }

                pdfGenerator.GenerateVoucherPDF(pdfPath, "Data", PDFGenerator.PageFormat.Potrait, logoPath,
                   strHeader, "", "",
                   "", "",pdfColumns,infoRows,
                  oDtD,
                   datetimeNow, this.CompanyAddress,0,
                    voucherType);
                queryResult.ErrorNo = 0;
                queryResult.OtherData = fileName;
            }
            catch (Exception Ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = Ex.Message.ToString();

                new BLL.Admin.Account().ErrorLog("Voucher", "GeneratePDF", Ex.Message.ToString(), Ex.StackTrace.ToString());
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public List<ALNASA.PORTAL.Common.PDFColumn> GetReceiptVoucherColumns()
        {
            List<ALNASA.PORTAL.Common.PDFColumn> pdfColumns = new List<ALNASA.PORTAL.Common.PDFColumn>();
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 250;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.ReceivedFrom;
            oPDFColumn.DataField = "AccountNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.BranchName;
            oPDFColumn.DataField = "BranchName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.CostCenter;
            oPDFColumn.DataField = "CostCenter";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 75;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Amount;
            oPDFColumn.DataField = "Amount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            pdfColumns.Add(oPDFColumn);
            return pdfColumns;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_ReceiptVoucher(DataTable oDt)
        {
            DataRow oDr = oDt.Rows[0];
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 250;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherNo"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 155;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherDate"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CreatedBy;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["CreatedBy"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.ReceiptType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["TranType"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.ReceivedBy;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["AccountNo"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //5th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.BranchName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 250;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["BranchName"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CostCenter;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 155;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["CostCenter"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //6th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["Description"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.PDFColumn> GetPaymentVoucherColumns()
        {
            List<ALNASA.PORTAL.Common.PDFColumn> pdfColumns = new List<ALNASA.PORTAL.Common.PDFColumn>();
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 250;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.PayedTo;
            oPDFColumn.DataField = "AccountNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.BranchName;
            oPDFColumn.DataField = "BranchName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.CostCenter;
            oPDFColumn.DataField = "CostCenter";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 75;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Amount;
            oPDFColumn.DataField = "Amount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            pdfColumns.Add(oPDFColumn);
            return pdfColumns;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_PaymentVoucher(DataTable oDt)
        {
            DataRow oDr = oDt.Rows[0];
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 250;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherNo"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 155;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherDate"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CreatedBy;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["CreatedBy"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.PaymentType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["TranType"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.PayFrom;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["AccountNo"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //5th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.BranchName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 250;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["BranchName"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CostCenter;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 155;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["CostCenter"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //6th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["Description"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.PDFColumn> GetJournalVoucherColumns()
        {
            List<ALNASA.PORTAL.Common.PDFColumn> pdfColumns = new List<ALNASA.PORTAL.Common.PDFColumn>();
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 205;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.LedgerName;
            oPDFColumn.DataField = "AccountNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.BranchName;
            oPDFColumn.DataField = "BranchName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.CostCenter;
            oPDFColumn.DataField = "CostCenter";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            pdfColumns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            pdfColumns.Add(oPDFColumn);
            return pdfColumns;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_JournalVoucher(DataTable oDt)
        {
            DataRow oDr = oDt.Rows[0];
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 250;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherNo"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.VoucherDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 155;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["VoucherDate"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CreatedBy;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["CreatedBy"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 495;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDr["Description"].ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public string GetVoucherDate() {
            if (Session["lang"].ToString() == "ar")
            {
                Common.Settings.ChangeCulture("en");
            }
            string voucherDate = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            if (Session["lang"].ToString() == "ar")
            {
                Common.Settings.ChangeCulture("ar");
            }
            return voucherDate;
        }

        public string ExportJournalVoucherToPDF(string fromDate,string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "User_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'J','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_JournalVoucher(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Journal Vouchers", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : "+fromDate+" To : "+toDate, "Journal Vouchers",
                   BOL.Resources.Labels_Finance.VatNo + " : " + this.VatNo,
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0
                    );
                queryResult.ErrorNo = 0;
                queryResult.OtherData = fileName;
            }
            catch (Exception Ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = Ex.Message.ToString();
            }
            return JsonConvert.SerializeObject(queryResult);

        }

        public List<TableRow> GetTableRows_JournalVoucher(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 95;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VOMVoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherDate;
            oPDFColumn.DataField = "VOMVoucherDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 250;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Description;
            oPDFColumn.DataField = "VOMDescription";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Deleted;
            oPDFColumn.DataField = "DeletedText";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Amount;
            oPDFColumn.DataField = "Amount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            rows.Add(row);
            return rows;
        }


        public string ExportPaymentVoucherToPDF(string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "User_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'P','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_PaymentVoucher(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Payment Vouchers", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "Payment Vouchers",
                   BOL.Resources.Labels_Finance.VatNo + " : " + this.VatNo,
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0
                    );
                queryResult.ErrorNo = 0;
                queryResult.OtherData = fileName;
            }
            catch (Exception Ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = Ex.Message.ToString();
            }
            return JsonConvert.SerializeObject(queryResult);

        }

        public List<TableRow> GetTableRows_PaymentVoucher(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 85;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VOMVoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherDate;
            oPDFColumn.DataField = "VOMVoucherDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 225;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Description;
            oPDFColumn.DataField = "VOMDescription";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Deleted;
            oPDFColumn.DataField = "DeletedText";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Amount;
            oPDFColumn.DataField = "Amount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.PaymentType;
            oPDFColumn.DataField = "PaymentType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.PayFrom;
            oPDFColumn.DataField = "PayFrom";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Branch;
            oPDFColumn.DataField = "Branch";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.CostCenter;
            oPDFColumn.DataField = "CostCentre";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportReceiptVoucherToPDF(string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "User_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'R','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_PaymentVoucher(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Receipt Vouchers", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "Receipt Vouchers",
                   BOL.Resources.Labels_Finance.VatNo + " : " + this.VatNo,
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0
                    );
                queryResult.ErrorNo = 0;
                queryResult.OtherData = fileName;
            }
            catch (Exception Ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = Ex.Message.ToString();
            }
            return JsonConvert.SerializeObject(queryResult);

        }

        public List<TableRow> GetTableRows_ReceiptVoucher(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 85;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VOMVoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherDate;
            oPDFColumn.DataField = "VOMVoucherDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 225;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Description;
            oPDFColumn.DataField = "VOMDescription";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Deleted;
            oPDFColumn.DataField = "DeletedText";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Amount;
            oPDFColumn.DataField = "Amount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.PaymentType;
            oPDFColumn.DataField = "PaymentType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.PayTo;
            oPDFColumn.DataField = "PayTo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Branch;
            oPDFColumn.DataField = "Branch";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.CostCenter;
            oPDFColumn.DataField = "CostCentre";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportJournalVouchersToEXCEL(string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "JV_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'J','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Finance.VoucherNo, "VOMVoucherNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherDate, "VOMVoucherDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Description, "VOMDescription", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Deleted, "Deleted", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Amount, "Amount", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Journal Voucher List", "");

                queryResult.ErrorNo = 0;

            }
            catch (Exception ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportPaymentVouchersToEXCEL(string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "PV_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'P','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Finance.VoucherNo, "VOMVoucherNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherDate, "VOMVoucherDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Description, "VOMDescription", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Deleted, "Deleted", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Amount, "Amount", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.PaymentType, "PaymentType", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.PayFrom, "PayFrom", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Branch, "Branch", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CostCenter, "CostCentre", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Payment Voucher List", "");

                queryResult.ErrorNo = 0;

            }
            catch (Exception ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportReceiptVouchersToEXCEL(string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "RV_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            try
            {
                string voucherInfo = this.CompanyId + "," + this.FinYearId + ",'R','','" + fromDate + "','" + toDate + "'";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_tVoucherMasters_SellAll](" + voucherInfo + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 10000;
                gridParram.OrderByColumn = " VoucherId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Finance.VoucherNo, "VOMVoucherNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherDate, "VOMVoucherDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Description, "VOMDescription", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Deleted, "Deleted", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Amount, "Amount", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.PaymentType, "PaymentType", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.PayTo, "PayTo", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Branch, "Branch", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CostCenter, "CostCentre", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Receipt Voucher List", "");

                queryResult.ErrorNo = 0;

            }
            catch (Exception ex)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }
    }
}