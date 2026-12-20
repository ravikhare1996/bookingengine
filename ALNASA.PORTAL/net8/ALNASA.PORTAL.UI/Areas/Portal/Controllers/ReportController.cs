using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using Newtonsoft.Json;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.Common;
using System.Data;
using System.IO;

namespace ALNASA.PORTAL.UI.Areas.Portal.Controllers
{
    [Area("Portal")]
    public class ReportController : BaseController
    {
        #region ============== Cash Ledger Report ================
        public ActionResult CashLedgerReport()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            List<ComboData> lstAgents = new Combos().GetAllAgents(this.CompanyId, this.CurrentLanguage);
            lstAgents.Insert(0, new ComboData() { id = "0", text = "All" });
            ViewBag.Agents = JsonConvert.SerializeObject(lstAgents);
            return View();
        }

        public string ExportCashLedgerToPDF(int agentId, string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "CashLedger_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_Report_Cash_Ledger](" + this.CompanyId + ",'" + this.CurrentLanguage + "',"+ agentId+",'" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "CreatedDate asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new BLL.Admin.Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_CashLedger(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Cash Ledger", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "Cash Ledger",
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

        public List<TableRow> GetTableRows_CashLedger(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Date;
            oPDFColumn.DataField = "CreatedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 215;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.AgentName;
            oPDFColumn.DataField = "AgentName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RequestType;
            oPDFColumn.DataField = "RequestTypeText";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Bank;
            oPDFColumn.DataField = "BankName";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Branch;
            oPDFColumn.DataField = "Branch";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);
            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.TransactionNo;
            oPDFColumn.DataField = "TransactionNo";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);
            
            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.CreditTowards;
            oPDFColumn.DataField = "CreditTowardsText";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Amount;
            oPDFColumn.DataField = "Amount";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);
            rows.Add(row);
            return rows;
        }

        public string ExportCashLedgerToEXCEL(int agentId, string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "CashLedger_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_Report_Cash_Ledger](" + this.CompanyId + ",'" + this.CurrentLanguage + "'," + agentId + ",'" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "CreatedDate asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(BOL.Resources.Labels_Portal.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Date, "CreatedDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.AgentName, "AgentName", 30, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.RequestType, "RequestTypeText", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Bank, "BankName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Branch, "Branch", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.TransactionNo, "TransactionNo", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.CreditTowards, "CreditTowardsText", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Amount, "Amount", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Arrival List", "From : " + fromDate + " To : " + toDate);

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
        #endregion

        #region ============== Credit Ledger Report ================
        public ActionResult CreditLedgerReport()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            List<ComboData> lstAgents = new Combos().GetAllAgents(this.CompanyId, this.CurrentLanguage);
            lstAgents.Insert(0, new ComboData() { id = "0", text = "All" });
            ViewBag.Agents = JsonConvert.SerializeObject(lstAgents);
            return View();
        }

        public string ExportCreditLedgerToPDF(int agentId, string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "CreditLedger_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_Report_Credit_Ledger](" + this.CompanyId + ",'" + this.CurrentLanguage + "'," + agentId + ",'" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "CreatedDate asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new BLL.Admin.Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_CreditLedger(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Credit Ledger", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "Credit Ledger",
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

        public List<TableRow> GetTableRows_CreditLedger(DataTable oDt)
        {
            List<TableRow> rows = new List<TableRow>();
            TableRow row = new TableRow();
            row = new TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;

            PDFColumn oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Date;
            oPDFColumn.DataField = "CreatedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 215;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.AgentName;
            oPDFColumn.DataField = "AgentName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.CreditTowards;
            oPDFColumn.DataField = "CreditTowardsText";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 115;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Description;
            oPDFColumn.DataField = "Description";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Amount;
            oPDFColumn.DataField = "CreditAmount";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);
            rows.Add(row);
            return rows;
        }

        public string ExportCreditLedgerToEXCEL(int agentId, string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "CreditLedger_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_Report_Credit_Ledger](" + this.CompanyId + ",'" + this.CurrentLanguage + "'," + agentId + ",'" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "CreatedDate asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(BOL.Resources.Labels_Portal.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Date, "CreatedDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.AgentName, "AgentName", 30, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.CreditTowards, "CreditTowardsText", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Description, "Description", 40, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels_Portal.Amount, "CreditAmount", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Arrival List", "From : " + fromDate + " To : " + toDate);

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
        #endregion
    }
}