using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using ALNASA.PORTAL.BOL;using ALNASA.PORTAL.BOL.Admin;using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;using ALNASA.PORTAL.BLL.Admin;using ALNASA.PORTAL.BLL.Finance;
using Newtonsoft.Json;
using System.Data;
using ALNASA.PORTAL.Common;
using System.Reflection;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class ChartController : BaseController
    {
        // GET: Chart
        public ActionResult Chart()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "Chart").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Type = "1";
            ViewBag.CompanyChartLevel = this.ChartLevel;

            QueryResult result = new ChartOfAccount().getChartByCode(ViewBag.CompanyId, ViewBag.Type);
            ViewBag.TypeId = ((tChartOfAccounts)result.OtherData).ChartId;
            List<ChartTree> ChartsData = new ChartOfAccount().getChartListByCode(ViewBag.CompanyId, ViewBag.TypeId);
            int count = ChartsData.GroupBy(p => p.Level).Count();
            ViewBag.ChartsData = ChartsData;
            ViewBag.Ledgers = new ChartOfAccount().getLedgersByParentGroup(this.CompanyId, ViewBag.TypeId);
            ViewBag.Charts = new ChartOfAccount().getSubChartById(this.CompanyId, ViewBag.TypeId);
            return View();
        }

        public ActionResult ChartTree(string type)
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "Chart").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Type = type;
            ViewBag.CompanyChartLevel = this.ChartLevel;

            QueryResult result = new ChartOfAccount().getChartByCode(ViewBag.CompanyId, ViewBag.Type);
            ViewBag.TypeId = ((tChartOfAccounts)result.OtherData).ChartId;
            List<ChartTree> ChartsData = new ChartOfAccount().getChartListByCode(ViewBag.CompanyId, ViewBag.TypeId);
            int count = ChartsData.GroupBy(p => p.Level).Count();
            ViewBag.ChartsData = ChartsData;
            ViewBag.Ledgers = new ChartOfAccount().getLedgersByParentGroup(this.CompanyId, ViewBag.TypeId);
            ViewBag.Charts = new ChartOfAccount().getSubChartById(this.CompanyId, ViewBag.TypeId);
            return PartialView("~/Areas/Finance/Views/Chart/ChartTree.cshtml");
        }

        public ActionResult ChartAll()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "Chart").Single();
            ViewBag.Permissions = "111111";//userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Type = "0";
            ViewBag.CompanyChartLevel = this.ChartLevel;

           
            List<ChartTree> ChartsData = new ChartOfAccount().getChartListByCode(ViewBag.CompanyId, 0);
            int count = ChartsData.GroupBy(p => p.Level).Count();
            ViewBag.ChartsData = ChartsData;
            ViewBag.Ledgers = new ChartOfAccount().getLedgersByParentGroup(this.CompanyId, 0);
            ViewBag.Charts = new ChartOfAccount().getSubChartById(this.CompanyId, 0);
            return PartialView("~/Areas/Finance/Views/Chart/ChartAll.cshtml");
        }

        public string SaveGroup(string companyId, string parentId,string chartId, string sChartName)
        {
            tChartOfAccounts chart = new tChartOfAccounts();
            chart.ChartId = Convert.ToInt32(chartId);
            chart.CompanyID = Convert.ToInt32(companyId);
            chart.COAChartName = sChartName;
            chart.ParentChartID = Convert.ToInt32(parentId);
            if (chart.ChartId == 0) chart.CreatedBy = this.UserId;
            else chart.ModifiedBy = this.UserId;
            return JsonConvert.SerializeObject(new ChartOfAccount().SaveGroup(chart)); 
        }

        [HttpPost]
        public string DeleteGroup(int id)
        {
            QueryResult queryResult = new ChartOfAccount().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string SaveLedger(int parentId, int LedgerId, string sLedgerName,string sLedgerAlias,int isCostCenter,string ledgerCode)
        {
            tLedgers ledger = new tLedgers();
            ledger.LedgerId = LedgerId;
            ledger.ChartId = parentId;
            ledger.CompanyID = this.CompanyId;
            ledger.FinYearID = this.FinYearId;
            ledger.LEDLedgerName = sLedgerName;
            ledger.LEDLedgerAlias = sLedgerAlias;
            ledger.LedgerCode = ledgerCode;
            if (isCostCenter==1) ledger.LEDCostCentreApplied = true;
            else ledger.LEDCostCentreApplied = false;
            //if (accountSide == 1) ledger.LEDAccountSide = true;
            //else ledger.LEDAccountSide = false;
            if (ledger.LedgerId == 0) ledger.CreatedBy = this.UserId;
            else ledger.ModifiedBy = this.UserId;
            QueryResult queryResult = new Ledger().SaveLedger(ledger);
            if (queryResult.RecordId != 0) queryResult.RecordId = queryResult.RecordId + ALNASA.PORTAL.Common.Settings.contantNumber;
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string DeleteLedger(int id)
        {
            QueryResult queryResult = new Ledger().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportChartsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Charts_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                List<BOL.Finance.ChartTree> charts = new ChartOfAccount().getChartListByCode(this.CompanyId, 0);
                DataTable oDt  = ToDataTable(charts);
                int counter = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    counter += 1;
                    oDr["ID"] = counter;
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Chart Of Account", PDFGenerator.PageFormat.Potrait, logoPath,
                    this.CompanyName, this.CompanyAddress, "", "Chart Of Accounts",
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

        public List<TableRow> GetTableRows(DataTable oDt)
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
            oPDFColumn.DataField = "ID";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 200;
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
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.LedgerName;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        public string ExportChartsToEXCEL()
        {
            Random random = new Random();
            string fileName = "Chart_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                List<BOL.Finance.ChartTree> charts = new ChartOfAccount().getChartListByCode(this.CompanyId, 0);
                oDt = ToDataTable(charts);
                int counter = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    counter += 1;
                    oDr["ID"] = counter;
                }
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "ID", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Code, "Code", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.LedgerName, "Name", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Chart List", "");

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