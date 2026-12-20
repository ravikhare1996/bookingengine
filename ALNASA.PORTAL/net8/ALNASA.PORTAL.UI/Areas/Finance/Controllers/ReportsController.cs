using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Finance;
using Newtonsoft.Json;
using ALNASA.PORTAL.Common;
using System.Data;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class ReportsController : BaseController
    {
        public ActionResult TrailBalance()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "TrailBalance").Single();
            ViewBag.Permissions = "1111111";// userPrivilege.Permissions;
            ViewBag.Language = this.CurrentLanguage;

            //tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            chartLevels.Add(new ComboData() { id = "0", text = "All" });
            for (int i = 1; i < this.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            ViewBag.Level = 0;
            ViewBag.Date1 = this.FinStartDate;
            ViewBag.Date2 = this.FinEndDate;
            ViewBag.ChartsBalance = new BLL.Finance.Reports().getTrailBalanceByCharts(this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate);
            return PartialView("~/Areas/Finance/Views/Reports/TrailBalance.cshtml");
        }

        public ActionResult TrailBalanceByLevel(string fromdate, string toDate, int level)
        {
            ViewBag.ChartsBalance = new BLL.Finance.Reports().getTrailBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, fromdate, toDate);
            ViewBag.Level = level;
            return PartialView("~/Areas/Finance/Views/Reports/TrailBalanceByChartsN.cshtml");
        }
        public ActionResult TrailBalanceByDates(string fromdate, string toDate, int level)
        {
            ViewBag.ChartsBalance = new BLL.Finance.Reports().getTrailBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, fromdate, toDate);
            return PartialView("~/Areas/Finance/Views/Reports/TrailBalanceByChartsN.cshtml");
        }

        [HttpPost]
        public string ExportTrailBalanceToExcel(string fromdate, string toDate, int level)
        {
            Random random = new Random();
            string fileName = "TrailBalance_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new BLL.Finance.Reports().getTrailBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, fromdate, toDate).ToDataTable<tChartBalances>();
            foreach (DataRow oDr in oDt.Rows)
            {
                oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
            }
            string logoPath = this.GetLogoPath();
            logoPath = System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/" + this.CompanyId + "_logo.jpg";
            try
            {
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Finance.Code, "Code", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                column = new ExcelColumn(Labels_Finance.Name, "Name", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBDebit, "OBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBCredit, "OBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBDebit, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBCredit, "CBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Trail Balance", "");
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult TrailBalanceByLedgers()
        {
            //ALNASA.PORTAL.UI.RPTs.Reports.LedgersDataTable
            ViewBag.ChartsBalance = new BLL.Finance.Reports().getTrailBalanceByLedgers(this.CompanyId, this.FinYearId, this.FinStartDate, this.FinEndDate);
            return PartialView("~/Areas/Finance/Views/Reports/TrailBalanceByLedgersN.cshtml");
        }

        public ActionResult CostCenterBalance()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "CostCenterBalance").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            chartLevels.Add(new ComboData() { id = "0", text = "All" });
            for (int i = 1; i <= company.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            ViewBag.Level = 0;
            //ViewBag.ChartsBalance = new BLL.Finance.Reports().GetCostCenterBalances(this.CompanyId, this.FinYearId, 0,this.UserId);

            ViewBag.ChartsBalance = new BLL.Finance.Reports().getCostCenterBalanceByCharts(this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage);
            //return View();
            return PartialView("~/Areas/Finance/Views/Reports/CostCenterBalance.cshtml");
        }

        public ActionResult CostCenterBalanceByLevel(int level)
        {
            ViewBag.ChartsBalance = new BLL.Finance.Reports().getCostCenterBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage);
            ViewBag.Level = level;
            return PartialView("~/Areas/Finance/Views/Reports/CostCenterBalanceByLevel.cshtml");
        }

        [HttpPost]
        public string ExportCostCenterBalanceToExcel(int level)
        {
            Random random = new Random();
            string fileName = "CostCenterBalance_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new BLL.Finance.Reports().getCostCenterBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage).ToDataTable<tChartBalances>();
            foreach (DataRow oDr in oDt.Rows)
            {
                oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
            }
            try
            {
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.Name, "Name", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Balance, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Type, "Code", 5, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.DataTableToExcel(oDt, FilePath, exportColumns);
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult LedgerRPT()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "LedgerRPT").Single();
            ViewBag.Permissions = "11111";// userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            var branches = new Combos().GetBranches(this.CompanyId, this.CurrentLanguage);
            var Divisions = new Combos().GetDivisions(this.CompanyId);
            branches.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Divisions.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            ViewBag.Divisions = JsonConvert.SerializeObject(Divisions);
            var employees = new Combos().GetEmployees(this.CompanyId, this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            ViewBag.Date1 = this.FinStartDate;
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));

            //clear table 
            new BLL.Finance.Reports().LedgerRPT(this.UserId, this.FinYearId, 0, 0, 0, "01/01/1901", "01/01/1901", 1, 0, 0);

            return PartialView("~/Areas/Finance/Views/Reports/LedgerRPT.cshtml");
        }

        public ActionResult DayBookRPT()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            return PartialView("~/Areas/Finance/Views/Reports/DayBookRPT.cshtml");
        }

        public ActionResult VATRPT()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            return PartialView("~/Areas/Finance/Views/Reports/VATRPT.cshtml");
        }

        [HttpPost]
        public string LedgerReport(int ledgerId, int branchId, int divisionId, string fromDate, string toDate, int withPreviousBalance, int employeeId, int vehicleId)
        {
            new BLL.Finance.Reports().LedgerRPT(this.UserId, this.FinYearId, ledgerId, branchId, divisionId, fromDate, toDate, withPreviousBalance, employeeId, vehicleId);
            return "1";
        }

        [HttpPost]
        public string ExportLedgerReportToPDF(int ledgerId, int branchId, int divisionId, string fromDate, string toDate, int withPreviousBalance, int employeeId, int vehicleId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "LedgerReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                new BLL.Finance.Reports().LedgerRPT(this.UserId, this.FinYearId, ledgerId, branchId, divisionId, fromDate, toDate, withPreviousBalance, employeeId, vehicleId);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];
                foreach (DataRow oDr in oDt.Rows)
                {
                    if (oDr["SLNO"].ToString() == "99999999" && oDr["Description"].ToString() == "Total")
                    {
                        oDr.Delete();
                        break;
                    }
                }
                oDt.AcceptChanges();

                List<TableRow> tableRows = GetTableRows_Ledger(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, oDs.Tables[0].Rows[0]["LedgerName"].ToString()+", From : "+fromDate+" To : "+toDate, "Ledger Report",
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

        [HttpPost]
        public string ExportLedgerReportToExcel(int ledgerId, int branchId, int divisionId, string fromDate, string toDate, int withPreviousBalance, int employeeId, int vehicleId)
        {
            Random random = new Random();
            string fileName = "LedgerReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            try
            {
                new BLL.Finance.Reports().LedgerRPT(this.UserId, this.FinYearId, ledgerId, branchId, divisionId, fromDate, toDate, withPreviousBalance, employeeId, vehicleId);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                DataSet oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];
                oDt.Select("SLNO=99999999")[0]["VoucherDate"] = "";
                oDt.Select("SLNO=99999999")[0]["SLNO"] = "0";

                oDt.AcceptChanges();
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherNo, "VoucherNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherDate, "VoucherDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Description, "Description", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.ClosingBalance, "CB", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Type, "CBType", 5, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Ledger Report", "");
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public List<TableRow> GetTableRows_Ledger(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.VoucherDate;
            oPDFColumn.DataField = "VoucherDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 350;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Description;
            oPDFColumn.DataField = "Description";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            //oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            //oPDFColumn.Width = 50;
            //oPDFColumn.Height = 18;
            //oPDFColumn.Padding = 5;
            //oPDFColumn.Value = Labels_Finance.Branch;
            //oPDFColumn.DataField = "BranchCode";
            //if (this.CurrentLanguage == "en")
            //    oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            //else
            //    oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            //row.Columns.Add(oPDFColumn);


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
            //oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            //oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.ClosingBalance;
            oPDFColumn.DataField = "CB";
            oPDFColumn.ShowLastRowValue = true;
            oPDFColumn.IsCurrency = true;
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Type;
            oPDFColumn.DataField = "CBType";
            oPDFColumn.ShowLastRowValue = true;
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);
            rows.Add(row);
            return rows;
        }

        public ActionResult DimensionRPT()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "DimensionRPT").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            var branches = new Combos().GetBranches(this.CompanyId, this.CurrentLanguage);
            var Divisions = new Combos().GetDivisions(this.CompanyId);
            branches.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Divisions.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Branches = JsonConvert.SerializeObject(branches);
            ViewBag.Divisions = JsonConvert.SerializeObject(Divisions);
            var employees = new Combos().GetEmployees(this.CompanyId, this.CurrentLanguage);
            employees.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Employees = JsonConvert.SerializeObject(employees);
            var vehicles = new Combos().GetVehicles(this.CompanyId, this.CurrentLanguage);
            vehicles.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Vehicles = JsonConvert.SerializeObject(vehicles);
            ViewBag.Date1 = this.FinStartDate;
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));

            return PartialView("~/Areas/Finance/Views/Reports/DimensionRPT.cshtml");
        }

        [HttpPost]
        public string ExportDimensionRPTToPDF(int branchId, int divisionId, int employeeId, int vehicleId, string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "DimensionReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_Dimension_RPT](" + this.CompanyId + "," + branchId + ",'" + divisionId + "'," + employeeId + ",'" + vehicleId + "','" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                DataTable oDtD = new BLL.Finance.Reports().GetDimensionNames(branchId, divisionId, employeeId, vehicleId);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];
                List<TableRow> tableRows = GetTableRows_DimensionRPT(oDt);
                List<InfoRow> infoRows = GetInfoRows_DimensionRPT(oDtD);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " +fromDate+" To : "+toDate, "Dimension Report",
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

        [HttpPost]
        public string ExportDimensionRPTToExcel(int branchId, int divisionId, int employeeId, int vehicleId, string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "DimensionReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_Dimension_RPT](" + this.CompanyId + "," + branchId + ",'" + divisionId + "'," + employeeId + ",'" + vehicleId + "','" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                DataSet oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];

                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherNo, "VoucherNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherDate, "VoucherDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Description, "Description", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "LedgerName", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.DataTableToExcel(oDt, FilePath, exportColumns);
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public List<TableRow> GetTableRows_DimensionRPT(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.VoucherDate;
            oPDFColumn.DataField = "VoucherDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 250;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Description;
            oPDFColumn.DataField = "Description";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 230;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.LedgerName;
            oPDFColumn.DataField = "LedgerName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            //oPDFColumn.ShowPageTotal = true;
            //oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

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
            //oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            //oPDFColumn.ShowPageTotal = true;
            oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_DimensionRPT(DataTable oDt)
        {
            DataRow oDr = oDt.Rows[0];
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            row = new ALNASA.PORTAL.Common.InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.BranchName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 140;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["BranchName"].ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.CostCenter;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 140;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["CostCenter"].ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 80;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.EmployeeName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 140;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["EmployeeName"].ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Finance.Vehicle;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["VehicleName"].ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);


            return rows;
        }
        public ActionResult LedgerBranchRPT()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "LedgerBranchRPT").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.AllLedgers = JsonConvert.SerializeObject(new Combos().GetLedgersAll(this.CompanyId, this.FinYearId));
            ViewBag.Branches = JsonConvert.SerializeObject(new Combos().GetBranches(this.CompanyId, this.CurrentLanguage));
            ViewBag.Date1 = this.FinStartDate;
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            return PartialView("~/Areas/Finance/Views/Reports/LedgerBranchRPT.cshtml");
        }

        public ActionResult LedgerCompleteReport()
        {
            var charts = new Combos().GetCompleteChart(this.CompanyId);
            var Branches = new Combos().GetBranches(this.CompanyId, this.CurrentLanguage);
            var Divisions = new Combos().GetDivisions(this.CompanyId);
            charts.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Branches.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Divisions.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Charts = JsonConvert.SerializeObject(charts);
            ViewBag.Branches = JsonConvert.SerializeObject(Branches);
            ViewBag.Divisions = JsonConvert.SerializeObject(Divisions);
            ViewBag.Date1 = this.FinStartDate;
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            return PartialView("~/Areas/Finance/Views/Reports/LedgerCompleteRPT.cshtml");
        }

        public ActionResult LedgerBalanceRPT()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "LedgerBalanceRPT").Single();
            ViewBag.Permissions = "11111";// userPrivilege.Permissions;

            var charts = new Combos().GetCompleteChart(this.CompanyId);
            var Branches = new Combos().GetBranches(this.CompanyId, this.CurrentLanguage);
            var Divisions = new Combos().GetDivisions(this.CompanyId);
            var Agents = new List<ComboData>();//new BLL.Combos().GetSalesAgents(this.CompanyId, this.CurrentLanguage);
            Agents.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            charts.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Branches.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Divisions.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Charts = JsonConvert.SerializeObject(charts);
            ViewBag.Branches = JsonConvert.SerializeObject(Branches);
            ViewBag.Divisions = JsonConvert.SerializeObject(Divisions);
            ViewBag.Agents = JsonConvert.SerializeObject(Agents);
            ViewBag.UserId = this.UserId;
            ViewBag.Date1 = this.FinStartDate;
            //ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));

            //clear table 
            new BLL.Finance.Reports().LedgerCompleteRPT(this.UserId, this.FinYearId, 0, 0, 0, "01/01/1901", "01/01/1901");

            return PartialView("~/Areas/Finance/Views/Reports/LedgerBalanceRPT.cshtml");
        }

        [HttpPost]
        public string LedgerBalanceReport(int chartId, int branchId, int divisionId, string fromDate, string toDate)
        {
            new BLL.Finance.Reports().LedgerCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate);
            return "1";
        }

        [HttpPost]
        public string ExportLedgerBalanceReportToPDF(int chartId, int branchId, int divisionId, string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "LedgerReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                new BLL.Finance.Reports().LedgerCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                tChartOfAccounts chart = (tChartOfAccounts)new ChartOfAccount().GetDataById(chartId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                string chartName = "";
                if (chart != null) chartName = chart.COAChartCode + "" + chart.COAChartName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerBalanceReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                DataTable oDt = oDs.Tables[0];
                List<TableRow> tableRows = GetTableRows_LedgerBalance(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "Ledger Balance Report",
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

        [HttpPost]
        public string ExportLedgerBalanceReportToExcel(int chartId, int branchId, int divisionId, string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "LedgerBalanceReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            try
            {
                new BLL.Finance.Reports().LedgerCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                tChartOfAccounts chart = (tChartOfAccounts)new ChartOfAccount().GetDataById(chartId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                string chartName = "";
                if (chart != null) chartName = chart.COAChartCode + "" + chart.COAChartName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerBalanceReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                DataSet oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];

                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "LedgerName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBDebit, "OBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBCredit, "OBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBDebit, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBCredit, "CBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Ledger Balance Report", "");
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public List<TableRow> GetTableRows_LedgerBalance(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 360;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.LedgerName;
            oPDFColumn.DataField = "LedgerName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.OBDebit;
            oPDFColumn.DataField = "OBDebit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.OBCredit;
            oPDFColumn.DataField = "OBCredit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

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
            //oPDFColumn.ShowPageTotal = true;
            //oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            //oPDFColumn.ShowPageTotal = true;
            //oPDFColumn.ShowReportTotal = true;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.CBDebit;
            oPDFColumn.DataField = "CBDebit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.OBCredit;
            oPDFColumn.DataField = "CBCredit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            oPDFColumn.IsCurrency = true;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }
        public ActionResult BalanceSheetRPT()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "BalanceSheetRPT").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            for (int i = 1; i <= company.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            return PartialView("~/Areas/Finance/Views/Reports/BalanceSheetRPT.cshtml");
        }

        [HttpPost]
        public string BalanceSheetReport(int level)
        {
            int companyId = this.CompanyId;
            int finYearId = this.FinYearId;
            string lang = this.CurrentLanguage;
            new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, companyId, finYearId, level, lang);
            return "1";
        }

        [HttpPost]
        public string ExportBalanceSheetReportToPDF(int level)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "BalanceSheet_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, this.CompanyId, this.FinYearId, level, this.CurrentLanguage);
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                DataTable oDt = oDs.Tables[0];
                foreach (DataRow oDr in oDt.Rows)
                {
                    oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
                }
                List<TableRow> tableRows = GetTableRows_BalanceSheet(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();
                if (oDt.Select("VoucherNo=6").Length > 0)
                {
                    oDt.Select("VoucherNo=6")[0]["VoucherNo"] = "";
                    oDt.Select("VoucherNo=7")[0]["VoucherNo"] = "";
                }
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Balance Sheet",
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

        public ActionResult IncomeSheetRPT()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "IncomeSheetRPT").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            for (int i = 1; i <= company.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            return PartialView("~/Areas/Finance/Views/Reports/IncomeSheetRPT.cshtml");
        }

        [HttpPost]
        public string IncomeSheetReport(int level, bool hasZeroTrans)
        {
            int companyId = this.CompanyId;
            int finYearId = this.FinYearId;
            string lang = this.CurrentLanguage;
            new BLL.Finance.Reports().IncomeSheetRPT(this.UserId, companyId, finYearId, level, lang, hasZeroTrans);
            return "1";
        }

        [HttpPost]
        public string ExportIncomeSheetReportToPDF(int level, bool hasZeroTrans)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "IncomeSheet_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                new BLL.Finance.Reports().IncomeSheetRPT(this.UserId, this.CompanyId, this.FinYearId, level, this.CurrentLanguage, hasZeroTrans);
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                DataTable oDt = oDs.Tables[0];
                foreach (DataRow oDr in oDt.Rows)
                {
                    oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
                }
                List<TableRow> tableRows = GetTableRows_BalanceSheet(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                if (oDt.Select("VoucherNo=6").Length > 0)
                {
                    oDt.Select("VoucherNo=6")[0]["VoucherNo"] = "";
                }
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Income Statement",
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

        public List<TableRow> GetTableRows_BalanceSheet(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            List<TableRow> pdfColumns = new List<TableRow>();
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Code;
            oPDFColumn.DataField = "VoucherNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 375;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Name;
            oPDFColumn.DataField = "LedgerName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Balance;
            oPDFColumn.DataField = "OB";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Type;
            oPDFColumn.DataField = "OBType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public ActionResult BalanceSheet()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "BalanceSheet").Single();
            ViewBag.Permissions = "111111"; //userPrivilege.Permissions;

            //tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            chartLevels.Add(new ComboData() { id = "0", text = "All" });
            for (int i = 1; i < this.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            ViewBag.Level = 0;
            QueryResult queryResult = new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate);
            ViewBag.ChartsBalanceLiabilities = queryResult.OtherData1;
            ViewBag.ChartsBalanceAssets = queryResult.OtherData2;
            return PartialView("~/Areas/Finance/Views/Reports/BalanceSheet.cshtml");
        }

        public ActionResult BalanceSheetByLevel(string date)
        {
            QueryResult queryResult = new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, date);
            ViewBag.ChartsBalanceLiabilities = queryResult.OtherData1;
            ViewBag.ChartsBalanceAssets = queryResult.OtherData2;
            return PartialView("~/Areas/Finance/Views/Reports/BalanceSheetByCharts.cshtml");
        }

        [HttpPost]
        public string ExportBalanceSheetToExcel(string date)
        {
            Random random = new Random();
            string fileName = "BalanceSheet_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();//new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate).ToDataTable<tChartBalances>();
            foreach (DataRow oDr in oDt.Rows)
            {
                oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
            }
            try
            {
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.Name, "Name", 100, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBDebit, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBCredit, "CBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.DataTableToExcel(oDt, FilePath, exportColumns);
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult IncomeStatement()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "IncomeStatement").Single();
            ViewBag.Permissions = "11111";// userPrivilege.Permissions;

            //tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            chartLevels.Add(new ComboData() { id = "0", text = "All" });
            for (int i = 1; i < this.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            ViewBag.Level = 0;
            ViewBag.ChartsBalance = new BLL.Finance.Reports().IncomeStatementRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate);
            return PartialView("~/Areas/Finance/Views/Reports/IncomeStatement.cshtml");
        }

        public ActionResult IncomeStatementByLevel(int level)
        {
            ViewBag.ChartsBalance = new BLL.Finance.Reports().IncomeStatementRPT(this.UserId, this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate);
            ViewBag.Level = level;
            return PartialView("~/Areas/Finance/Views/Reports/IncomeStatementByCharts.cshtml");
        }

        [HttpPost]
        public string ExportIncomeStatementToExcel(int level)
        {
            Random random = new Random();
            string fileName = "IncomeStatement_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new BLL.Finance.Reports().IncomeStatementRPT(this.UserId, this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate).ToDataTable<tChartBalances>();
            foreach (DataRow oDr in oDt.Rows)
            {
                oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
            }
            try
            {
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.Name, "Name", 100, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBDebit, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBCredit, "CBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.DataTableToExcel(oDt, FilePath, exportColumns);
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public string GetSpaceByLevel(int level)
        {
            string spaces = "    ";
            string result = "";
            for (int i = 1; i < level; i++)
            {
                result += spaces;
            }
            return result;
        }

        public ActionResult LedgerBalanceAgentRPT()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "LedgerBalanceAgentRPT").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            var charts = new Combos().GetCompleteChart(this.CompanyId);
            var Branches = new Combos().GetBranches(this.CompanyId, this.CurrentLanguage);
            var Divisions = new Combos().GetDivisions(this.CompanyId);
            var Agents = new List<ComboData>();// new BLL.Combos().GetSalesAgents(this.CompanyId, this.CurrentLanguage);
            Agents.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            charts.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Branches.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            Divisions.Insert(0, new ComboData() { id = "0", text = Labels_Finance.All });
            ViewBag.Charts = JsonConvert.SerializeObject(charts);
            ViewBag.Branches = JsonConvert.SerializeObject(Branches);
            ViewBag.Divisions = JsonConvert.SerializeObject(Divisions);
            ViewBag.Agents = JsonConvert.SerializeObject(Agents);
            ViewBag.UserId = this.UserId;
            ViewBag.Date1 = this.FinStartDate;
            //ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat);
            ViewBag.Date2 = DateTime.Today.ToString(ALNASA.PORTAL.Common.Settings.dateFormat, new System.Globalization.CultureInfo("en"));

            //clear table 
            new BLL.Finance.Reports().LedgerCompleteRPT(this.UserId, this.FinYearId, 0, 0, 0, "01/01/1901", "01/01/1901");

            return PartialView("~/Areas/Finance/Views/Reports/LedgerBalanceAgentRPT.cshtml");
        }
        [HttpPost]
        public string LedgerBalanceAgentReport(int chartId, int branchId, int divisionId, string fromDate, string toDate, int AgentId)
        {
            new BLL.Finance.Reports().LedgerAgentCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate, AgentId);
            return "1";
        }
        [HttpPost]
        public string ExportLedgerBalanceAgentReportToExcel(int chartId, int branchId, int divisionId, string fromDate, string toDate, int AgentId)
        {
            Random random = new Random();
            string fileName = "LedgerBalanceReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            try
            {
                new BLL.Finance.Reports().LedgerAgentCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate, AgentId);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                tChartOfAccounts chart = (tChartOfAccounts)new ChartOfAccount().GetDataById(chartId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                string chartName = "";
                if (chart != null) chartName = chart.COAChartCode + "" + chart.COAChartName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerBalanceReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                DataSet oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = oDs.Tables[0];

                List<ExcelColumn> exportColumns = new List<ExcelColumn>();
                ExcelColumn column = new ExcelColumn(Labels_Finance.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "LedgerName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBDebit, "OBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.OBCredit, "OBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBDebit, "CBDebit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.CBCredit, "CBCredit", 15, ExcelColumn.TextAlignment.Right, true);
                exportColumns.Add(column);

                ExcelFile.DataTableToExcel(oDt, FilePath, exportColumns);
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }
        [HttpPost]
        public string ExportLedgerBalanceAgentReportToPDF(int chartId, int branchId, int divisionId, string fromDate, string toDate, int AgentId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "LedgerReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                new BLL.Finance.Reports().LedgerAgentCompleteRPT(this.UserId, this.FinYearId, chartId, branchId, divisionId, fromDate, toDate, AgentId);
                tBranches branch = (tBranches)new Company().GetDataById(branchId).OtherData;
                tChartOfAccounts chart = (tChartOfAccounts)new ChartOfAccount().GetDataById(chartId).OtherData;
                string branchName = "";
                if (branch != null) branchName = branch.BranchName;
                string chartName = "";
                if (chart != null) chartName = chart.COAChartCode + "" + chart.COAChartName;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Finance].[Fn_LedgerBalanceReport_SellAll](" + this.UserId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                DataTable oDt = oDs.Tables[0];
                List<TableRow> tableRows = GetTableRows_LedgerBalance(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : "+fromDate+" To : "+toDate, "Ledger Balance Report",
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

        public ActionResult ProfitLossStatement()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "IncomeStatement").Single();
            ViewBag.Permissions = "11111";// userPrivilege.Permissions;

            //tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            List<ComboData> chartLevels = new List<ComboData>();
            chartLevels.Add(new ComboData() { id = "0", text = "All" });
            for (int i = 1; i < this.NoOfChartLevels; i++)
            {
                chartLevels.Add(new ComboData() { id = i.ToString(), text = i.ToString() });
            }
            ViewBag.ChartLevels = JsonConvert.SerializeObject(chartLevels);
            ViewBag.Level = 0;
            QueryResult queryResult = new BLL.Finance.Reports().ProfitLossRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, this.FinEndDate);
            ViewBag.ChartsBalanceExpense = queryResult.OtherData1;
            ViewBag.ChartsBalanceIncome = queryResult.OtherData2;
            ViewBag.ChartsBalanceExpense2 = queryResult.OtherData3;
            ViewBag.ChartsBalanceIncome2 = queryResult.OtherData4;
            return PartialView("~/Areas/Finance/Views/Reports/ProfitLossStatement.cshtml");
        }

        public ActionResult ProfitLossStatementByLevel(string date)
        {
            QueryResult queryResult = new BLL.Finance.Reports().ProfitLossRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, date);
            ViewBag.ChartsBalanceExpense = queryResult.OtherData1;
            ViewBag.ChartsBalanceIncome = queryResult.OtherData2;
            ViewBag.ChartsBalanceExpense2 = queryResult.OtherData3;
            ViewBag.ChartsBalanceIncome2 = queryResult.OtherData4;
            return PartialView("~/Areas/Finance/Views/Reports/ProfitLossStatementByCharts.cshtml");
        }
        public string ExportVAtReportsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "VATReports_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Finance.Reports().GetVATReport(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = new List<TableRow>();
                List<InfoRow> infoRows = GetInfoRow_VATReport(oDs.Tables[0]);

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "VAT Report", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "VAT Report",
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

        public List<TableRow> GetTableRows_VATReport(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 215;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.LedgerName;
            oPDFColumn.DataField = "LedgerName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherType;
            oPDFColumn.DataField = "VoucherType";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VoucherNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRow_VATReport(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            row = new ALNASA.PORTAL.Common.InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "SLNO";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if(this.CurrentLanguage=="en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 150;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Ledger Name";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en")
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Voucher Type";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 75;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Voucher Date";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Voucher No";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 72;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Debit";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 73;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Credit";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            decimal totalDebit = 0;
            decimal totalCredit = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                totalDebit += Convert.ToDecimal(oDr["Debit"]);
                totalCredit += Convert.ToDecimal(oDr["Credit"]);
                row = new ALNASA.PORTAL.Common.InfoRow();
                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["SLNO"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en")
                    column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else
                    column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 150;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["LedgerName"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en")
                    column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else
                    column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["VoucherType"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 75;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["VoucherDate"].ToString() ;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 95;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["VoucherNo"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 72;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["Debit"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 73;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDr["Credit"].ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                rows.Add(row);
            }


            row = new ALNASA.PORTAL.Common.InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 280;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 160;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 72;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(totalDebit.ToString());
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 72;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(totalCredit.ToString());
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            row = new ALNASA.PORTAL.Common.InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 280;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 160;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Vat Refundable";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 72;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(Math.Abs(totalDebit-totalCredit).ToString());
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            

            rows.Add(row);

            return rows;
        }
        public string ExportDayBooksToPDF(string voucherDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "VATReports_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Finance.Reports().GetDayBook(this.CompanyId, this.CurrentLanguage, voucherDate);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_DayBook(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Day Book", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "As on date "+voucherDate, "Day Book",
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

        public List<TableRow> GetTableRows_DayBook(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 215;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.LedgerName;
            oPDFColumn.DataField = "LedgerName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherType;
            oPDFColumn.DataField = "VoucherType";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.VoucherNo;
            oPDFColumn.DataField = "VoucherNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportTrailBalanceToPDF(int level,string fromDate,string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "TrailBalance_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                DataTable oDt = new BLL.Finance.Reports().getTrailBalanceByCharts(this.CompanyId, this.FinYearId, level, this.NoOfChartLevels, this.CurrentLanguage, fromDate, toDate).ToDataTable<tChartBalances>();
                oDt.Columns.Add("OpeningBalance");
                oDt.Columns.Add("ClosingBalance");
                foreach (DataRow oDr in oDt.Rows)
                {
                    oDr["Name"] = GetSpaceByLevel(Convert.ToInt32(oDr["ChartLevel"])) + oDr["Name"].ToString();
                    decimal OBCredit = Convert.ToDecimal(oDr["OBCredit"]);
                    decimal OBDebit = Convert.ToDecimal(oDr["OBDebit"]);
                    decimal CBCredit = Convert.ToDecimal(oDr["CBCredit"]);
                    decimal CBDebit = Convert.ToDecimal(oDr["CBDebit"]);
                    oDr["OpeningBalance"] = OBCredit == 0 ? Settings.ConvertToCurrency(OBDebit.ToString()) + " DR" : Settings.ConvertToCurrency(OBCredit.ToString()) + " CR";
                    oDr["ClosingBalance"] = CBCredit == 0 ? Settings.ConvertToCurrency(CBDebit.ToString()) + " DR" : Settings.ConvertToCurrency(CBCredit.ToString()) + " CR";
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_TrailBalance(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Trial Balance", PDFGenerator.PageFormat.Landscape, logoPath,
                  this.CompanyName, this.CompanyAddress, "From : "+fromDate+" To : "+toDate , "Trail Balance",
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

        public List<TableRow> GetTableRows_TrailBalance(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 170;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Code;
            oPDFColumn.DataField = "Code";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 300;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.OpeningBalance;
            oPDFColumn.DataField = "OpeningBalance";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.ClosingBalance;
            oPDFColumn.DataField = "ClosingBalance";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportBalanceSheetToPDF(string date)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "BalanceSheet_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                queryResult = new BLL.Finance.Reports().BalanceSheetRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, date);
                DataTable oDt1 = new DataTable();
                oDt1.Columns.Add(new DataColumn("Name"));
                oDt1.Columns.Add(new DataColumn("Total"));
                foreach (tChartBalances chart in (List<tChartBalances>)queryResult.OtherData1)
                {
                    DataRow oDr = oDt1.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBCredit.ToString());
                    oDt1.Rows.Add(oDr);
                }

                DataTable oDt2 = new DataTable();
                oDt2.Columns.Add(new DataColumn("Name"));
                oDt2.Columns.Add(new DataColumn("Total"));
                foreach (tChartBalances chart in (List<tChartBalances>)queryResult.OtherData2)
                {
                    DataRow oDr = oDt2.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBDebit.ToString());
                    oDt2.Rows.Add(oDr);
                }

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_BalanceSheet(oDt1, oDt2);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDFTwo(pdfPath, "Balance Sheet", PDFGenerator.PageFormat.Landscape, logoPath,
                  this.CompanyName, this.CompanyAddress, "", "Balance Sheet",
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

        public List<TableRow> GetTableRows_BalanceSheet(DataTable oDt1,DataTable oDt2)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt1;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 300;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);

            row = new TableRow();
            row.DataTable = oDt2;
            row.Title = "";
            row.ShowTitle = false;

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 300;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportProfitLossToPDF(string date)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "ProfitLoss_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                queryResult = new BLL.Finance.Reports().ProfitLossRPT(this.UserId, this.CompanyId, this.FinYearId, 0, this.NoOfChartLevels, this.CurrentLanguage, this.FinStartDate, date);
                List<tChartBalances> expenses = (List<tChartBalances>)queryResult.OtherData1;
                List<tChartBalances> income = (List<tChartBalances>)queryResult.OtherData2;
                DataTable oDt1 = new DataTable();
                oDt1.Columns.Add(new DataColumn("Name"));
                oDt1.Columns.Add(new DataColumn("Total"));
                foreach (tChartBalances chart in expenses)
                {
                    DataRow oDr = oDt1.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBDebit.ToString());
                    oDt1.Rows.Add(oDr);
                }

                for (int i = 0; i < ((income.Count - expenses.Count)>0? (income.Count - expenses.Count):0 + 2); i++)
                {
                    DataRow oDr = oDt1.NewRow();
                    oDr["Name"] = "";
                    oDr["Total"] = "";
                    oDt1.Rows.Add(oDr);
                }

                foreach (tChartBalances chart in (List<tChartBalances>)queryResult.OtherData3)
                {
                    DataRow oDr = oDt1.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBDebit.ToString());
                    oDt1.Rows.Add(oDr);
                }

                DataTable oDt2 = new DataTable();
                oDt2.Columns.Add(new DataColumn("Name"));
                oDt2.Columns.Add(new DataColumn("Total"));
                foreach (tChartBalances chart in income)
                {
                    DataRow oDr = oDt2.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBCredit.ToString());
                    oDt2.Rows.Add(oDr);
                }

                for (int i = 0; i < ((expenses.Count - income.Count) > 0 ? (income.Count - expenses.Count) : 0 + 2); i++)
                {
                    DataRow oDr = oDt2.NewRow();
                    oDr["Name"] = "";
                    oDr["Total"] = "";
                    oDt2.Rows.Add(oDr);
                }

                foreach (tChartBalances chart in (List<tChartBalances>)queryResult.OtherData4)
                {
                    DataRow oDr = oDt2.NewRow();
                    oDr["Name"] = GetSpaceByLevel(chart.ChartLevel) + chart.Name;
                    oDr["Total"] = Settings.ConvertToCurrency(chart.CBCredit.ToString());
                    oDt2.Rows.Add(oDr);
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_ProfitLoss(oDt1, oDt2);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDFTwo(pdfPath, "Profit/Loss Statement", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Income Statement",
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

        public List<TableRow> GetTableRows_ProfitLoss(DataTable oDt1, DataTable oDt2)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt1;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 300;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);

            row = new TableRow();
            row.DataTable = oDt2;
            row.Title = "";
            row.ShowTitle = false;

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 300;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportDayBooksToEXCEL(string voucherDate)
        {
            Random random = new Random();
            string fileName = "DayBook_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Finance.Reports().GetDayBook(this.CompanyId, this.CurrentLanguage, voucherDate).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "LedgerName", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherType, "VoucherType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherNo, "VoucherNo", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Day Book Report", "");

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

        public string ExportVatReportToEXCEL(string voucherDate)
        {
            Random random = new Random();
            string fileName = "VatReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Finance.Reports().GetVATReport(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "LedgerName", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherType, "VoucherType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.VoucherNo, "VoucherNo", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "VAT Report", "");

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
