using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.Common;
using Newtonsoft.Json;
using ALNASA.PORTAL.BLL;
using System.IO;
using System.Text;
using ALNASA.PORTAL.BOL.Resources;


namespace ALNASA.PORTAL.UI.Areas.Travel.Controllers
{
    [Area("Travel")]
    public class ReportController : BaseController
    {
        #region =============SupplierVisa Report=====================================================
        public ActionResult SupplierVisaReport()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;

            List<ComboData> lstSupplier = new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage);
            lstSupplier.Insert(0, new ComboData() { id = "0", text = "All" });
            ViewBag.Suppliers = JsonConvert.SerializeObject(lstSupplier);

            return View();
        }

        public string ExportSupplierVisaToEXCEL(string _fromDate, string _toDate, int _supplierId)
        {
            Random random = new Random();
            string fileName = "SupplierVisaReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "'," + _supplierId+",0,0";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Supplier_Report](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "Supplier asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.SupplierName, "Supplier", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Location, "Location", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.City, "City", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Mofa No", "GLMofaNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupCode, "GroupCode", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupName, "GroupName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Hotel.Nationality, "Country", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultQuantity, "PAdultQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ChildQuantity, "PChildQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultRate, "PAdultRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SubTotal, "AdultSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantQuantity, "PInfantQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantRate, "PInfantRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SubTotal, "InfantSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Supplier Discount", "PDiscount", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.OutputVat, "PVatValue", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TotalVisa, "PTotalVisa", 15, ExcelColumn.TextAlignment.Right, "number");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Commission, "PCommission", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TDS, "PTDS", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Total, "PTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SGST, "PSGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CGST, "PCGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IGST, "PIGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Balance, "Balance", 15, ExcelColumn.TextAlignment.Right,"decimal");
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress,"Supplier : Umrah Visa Statement", "From : " + _fromDate + " To : " + _toDate);
                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumAdultQty = 0;
                decimal _sumChildQty = 0;
                decimal _SumOfSubTotal1 = 0;
                decimal _sumInfantQty = 0;
                decimal _SumOfSubTotal2 = 0;
                decimal _sumOfDiscount = 0;
                decimal _sumOfVat = 0;
                int _sumOfTotalVisa = 0;
                decimal _sumOfDebit = 0;
                decimal _sumOfCredit = 0;
                decimal _balance = 0;
                decimal _sumOfCommission = 0;
                decimal _sumOfTDS = 0;
                decimal _sumOfTotal = 0;
                decimal _sumOfSGST = 0;
                decimal _sumOfCGST = 0;
                decimal _sumOfIGST = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumAdultQty += Convert.ToDecimal(oDr["PAdultQuantity"]);
                    _sumChildQty += Convert.ToDecimal(oDr["PChildQuantity"]);
                    _sumInfantQty += Convert.ToDecimal(oDr["PInfantQuantity"]);
                    _SumOfSubTotal1 += Convert.ToDecimal(oDr["AdultSubTotal"]);
                    _SumOfSubTotal2 += Convert.ToDecimal(oDr["InfantSubTotal"]);
                    _sumOfDiscount += Convert.ToDecimal(oDr["PDiscount"]);
                    _sumOfVat += Convert.ToDecimal(oDr["PVatValue"]);
                    _sumOfTotalVisa += Convert.ToInt32(oDr["PTotalVisa"]);
                    _sumOfDebit += Convert.ToDecimal(oDr["Debit"]);
                    _sumOfCredit += Convert.ToDecimal(oDr["Credit"]);
                    _balance = Convert.ToDecimal(oDr["Balance"]);
                    _sumOfCommission += Convert.ToDecimal(oDr["PCommission"]);
                    _sumOfTDS += Convert.ToDecimal(oDr["PTDS"]);
                    _sumOfTotal += Convert.ToDecimal(oDr["PTotal"]);
                    _sumOfSGST += Convert.ToDecimal(oDr["PSGST"]);
                    _sumOfCGST += Convert.ToDecimal(oDr["PCGST"]);
                    _sumOfIGST += Convert.ToDecimal(oDr["PIGST"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 10, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumAdultQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumChildQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal1.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumInfantQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal2.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotalVisa.ToString(), 1, "number", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCommission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTDS.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotal.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfSGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfIGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDebit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCredit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_balance.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                ExcelFile.GenerateFooter(rowNo, FilePath, footerColumns);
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

        [HttpPost]
        public string ExportSupplierVisaToPDF(string _fromDate, string _toDate, int _supplierId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "SupplierReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "'," + _supplierId+",0,0";
                GridParram gridParram = new GridParram();
               //gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Supplier_Report](" + query + ")";
                gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Supplier_Report](" + query + ")";

                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "MGEID asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                string customerName = "";
                if (_supplierId != 0)
                {
                    queryResult = new BLL.Sales.Supplier().GetDataById(_supplierId);
                    BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                    customerName = supplier.SupplierNameEn;
                    if (this.CurrentLanguage == "ar") customerName = supplier.SupplierNameEn;
                }
                List<TableRow> tableRows = GetTableRows_SupplierVisa(oDs.Tables[0]);
                List<InfoRow> infoRows = GetFooterRow_SupplierVisa(oDs.Tables[0], customerName);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string pageTitle = "Ledger From " + _fromDate + " to " + _toDate;
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress + "~" + pageTitle, UI.Resources.Common_Travel.SupplierVisaReport, UI.Resources.Common_Travel.SupplierVisaReport,
                   "",
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0, showSummary: true, IsDetailedInvoice: true,IsSupplierInvoice:true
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

        public List<TableRow> GetTableRows_SupplierVisa(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceDate;
            oPDFColumn.DataField = "InvoiceDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceNo;
            oPDFColumn.DataField = "InvoiceNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.GroupCode;
            oPDFColumn.DataField = "GroupCode";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Hotel.Nationality;
            oPDFColumn.DataField = "Country";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AdultQuantity;
            oPDFColumn.DataField = "PAdultQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.ChildQuantity;
            oPDFColumn.DataField = "PChildQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //oPDFColumn.ShowPageTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AdultRate;
            oPDFColumn.DataField = "PAdultRate";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.SubTotal;
            oPDFColumn.DataField = "AdultSubTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InfantQuantity;
            oPDFColumn.DataField = "PInfantQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InfantRate;
            oPDFColumn.DataField = "PInfantRate";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.SubTotal;
            oPDFColumn.DataField = "InfantSubTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.TotalVisa;
            oPDFColumn.DataField = "PTotalVisa";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            
            
            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Balance;
            oPDFColumn.DataField = "Balance";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetFooterRow_SupplierVisa(DataTable oDt, string customerName)
        {
            int sumOfAdultQty = 0;
            int sumOfChildQty = 0;
            decimal sumOfSubTotal1 = 0;
            int sumOfInfantQty = 0;
            decimal sumOfSubTotal2 = 0;
            int sumOfTotalVisa = 0;
            decimal sumOfCredit = 0;
            decimal sumOfDebit = 0;
            
            decimal sumOfBalance = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                //if (Convert.ToString(oDr["isInvoice"]) == "1")
                //{
                    sumOfAdultQty += Convert.ToInt32(oDr["PAdultQuantity"]);
                    sumOfChildQty += Convert.ToInt32(oDr["PChildQuantity"]);
                    sumOfSubTotal1 += Convert.ToInt32(oDr["AdultSubTotal"]);
                    sumOfInfantQty += Convert.ToInt32(oDr["PInfantQuantity"]);
                    sumOfSubTotal2 += Convert.ToInt32(oDr["InfantSubTotal"]);
                    sumOfTotalVisa += Convert.ToInt32(oDr["PTotalVisa"]);
                    sumOfCredit += Convert.ToInt32(oDr["Credit"]);
                    //sumOfDebit += Convert.ToInt32(oDr["Debit"]);
                    sumOfBalance += Convert.ToInt32(oDr["Balance"]);
               // }
               // else
               // {
               // //    sumOfCredit += Convert.ToInt32(oDr["Credit"]);
               //     sumOfDebit += Convert.ToInt32(oDr["Debit"]);
               //}
                sumOfDebit += Convert.ToInt32(oDr["Debit"]);

            }

            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            //header customer name
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = false;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 832;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.Supplier + " : " + customerName;
            column.FontSize = 10;
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 240;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.Total;
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfAdultQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfChildQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfSubTotal1.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfInfantQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 52;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 52;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfSubTotal2.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 45;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfTotalVisa.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfCredit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfDebit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfBalance.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);
            return rows;
        }
        #endregion

        #region =============CustomerVisa Report=====================================================
        public ActionResult CustomerVisaReport()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;


            List<ComboData> lstCustomer = new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage);
            lstCustomer.Insert(0, new ComboData() { id = "0", text = "All" });
            ViewBag.Customers = JsonConvert.SerializeObject(lstCustomer);

            return View();
        }
        public string ExportCustomerVisaToEXCEL(string _fromDate, string _toDate, int _AgentId)
        {
            Random random = new Random();
            string fileName = "CustomerVisaReport_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',0," + _AgentId+",0";
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Customer_Report](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "Agent asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Agent Name", "Agent", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Location, "Location", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.City, "City", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Mofa No", "GLMofaNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupCode, "GroupCode", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupName, "GroupName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Hotel.Nationality, "Country", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultQuantity, "SAdultQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ChildQuantity, "SChildQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultRate, "SAdultRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SubTotal, "AdultSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantQuantity, "SInfantQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantRate, "SInfantRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SubTotal, "InfantSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Agent Discount", "SDiscount", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InputVat, "SVatValue", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TotalVisa, "STotalVisa", 15, ExcelColumn.TextAlignment.Right, "number");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Commission, "SCommission", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TDS, "STDS", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Total, "STotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SGST, "SSGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CGST, "SCGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IGST, "SIGST", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Balance, "Balance", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);


                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Agent : Umrah Visa Report", "From : " + _fromDate + " To : " + _toDate);
                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumAdultQty = 0;
                decimal _sumChildQty = 0;
                decimal _SumOfSubTotal1 = 0;
                decimal _sumInfantQty = 0;
                decimal _SumOfSubTotal2 = 0;
                decimal _sumOfDiscount = 0;
                decimal _sumOfVat = 0;
                int _sumOfTotalVisa = 0;
                decimal _sumOfDebit = 0;
                decimal _sumOfCredit = 0;
                decimal _balance = 0;
                decimal _sumOfCommission = 0;
                decimal _sumOfTDS = 0;
                decimal _sumOfTotal = 0;
                decimal _sumOfSGST = 0;
                decimal _sumOfCGST = 0;
                decimal _sumOfIGST = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumAdultQty += Convert.ToDecimal(oDr["SAdultQuantity"]);
                    _sumChildQty += Convert.ToDecimal(oDr["SChildQuantity"]);
                    _sumInfantQty += Convert.ToDecimal(oDr["SInfantQuantity"]);
                    _SumOfSubTotal1 += Convert.ToDecimal(oDr["AdultSubTotal"]);
                    _SumOfSubTotal2 += Convert.ToDecimal(oDr["InfantSubTotal"]);
                    _sumOfDiscount += Convert.ToDecimal(oDr["SDiscount"]);
                    _sumOfVat += Convert.ToDecimal(oDr["SVatValue"]);
                    _sumOfTotalVisa += Convert.ToInt32(oDr["STotalVisa"]);
                    _sumOfDebit += Convert.ToDecimal(oDr["Debit"]);
                    _sumOfCredit += Convert.ToDecimal(oDr["Credit"]);
                    _balance = Convert.ToDecimal(oDr["Balance"]);

                    _sumOfCommission += Convert.ToDecimal(oDr["SCommission"]);
                    _sumOfTDS += Convert.ToDecimal(oDr["STDS"]);
                    _sumOfTotal += Convert.ToDecimal(oDr["STotal"]);
                    _sumOfSGST += Convert.ToDecimal(oDr["SSGST"]);
                    _sumOfCGST += Convert.ToDecimal(oDr["SCGST"]);
                    _sumOfIGST += Convert.ToDecimal(oDr["SIGST"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 10, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumAdultQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumChildQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal1.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumInfantQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal2.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotalVisa.ToString(), 1, "number", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCommission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTDS.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotal.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfSGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfIGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDebit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCredit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_balance.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                ExcelFile.GenerateFooter(rowNo, FilePath, footerColumns);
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

        [HttpPost]
        public string ExportCustomerVisaToPDF(string _fromDate, string _toDate, int _AgentId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "AgentReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate +
                    "','" + _toDate + "'," + "0," + _AgentId + ",0"; 
                GridParram gridParram = new GridParram();
               // gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Customer_Report](" + query + ")";

               gridParram.FunctionDetails = "[Travel].[Fn_MofGroupEntry_Customer_Report](" + query + ")";
               //gridParram.FunctionDetails = "[Travel].[Fn_AgentMofa_ReportRR](" + query + ")";

                gridParram.StartIndex = 0;
                gridParram.EndIndex = 999999;
                gridParram.OrderByColumn = "MGEID asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = null;
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                string customerName = "";
                if (_AgentId != 0)
                {
                    queryResult = new BLL.Sales.Customer().GetDataById(_AgentId);
                    BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                    customerName = customer.CustomerNameEn;
                    if (this.CurrentLanguage == "ar") customerName = customer.CustomerNameAR;
                }
                List<TableRow> tableRows = GetTableRows_CustomerVisa(oDs.Tables[0]);

                List<InfoRow> infoRows = GetFooterRow_CustomerVisa(oDs.Tables[0], customerName);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string pageTitle = "Ledger From " + _fromDate + " to " + _toDate;
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress + "~" + pageTitle, UI.Resources.Common_Travel.AgentVisaReport, UI.Resources.Common_Travel.AgentVisaReport,
                   "",
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0, showSummary: true,IsDetailedInvoice:true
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

        public List<TableRow> GetTableRows_CustomerVisa(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();

            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceDate;
            oPDFColumn.DataField = "InvoiceDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceNo;
            oPDFColumn.DataField = "InvoiceNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.GroupCode;
            oPDFColumn.DataField = "GroupCode";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Hotel.Nationality;
            oPDFColumn.DataField = "Country";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AdultQuantity;
            oPDFColumn.DataField = "SAdultQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.ChildQuantity;
            oPDFColumn.DataField = "SChildQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //oPDFColumn.ShowPageTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AdultRate;
            oPDFColumn.DataField = "SAdultRate";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.SubTotal;
            oPDFColumn.DataField = "AdultSubTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InfantQuantity;
            oPDFColumn.DataField = "SInfantQuantity";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InfantRate;
            oPDFColumn.DataField = "SInfantRate";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.SubTotal;
            oPDFColumn.DataField = "InfantSubTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.TotalVisa;
            oPDFColumn.DataField = "STotalVisa";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Balance;
            oPDFColumn.DataField = "Balance";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetFooterRow_CustomerVisa(DataTable oDt, string customerName)
        {
            int sumOfAdultQty = 0;
            int sumOfChildQty = 0;
            decimal sumOfSubTotal1 = 0;
            int sumOfInfantQty = 0;
            decimal sumOfSubTotal2 = 0;
            int sumOfTotalVisa = 0;
            decimal sumOfDebit = 0;
            decimal sumOfCredit = 0;
            decimal sumOfBalance = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                //if (Convert.ToString(oDr["isInvoice"]) == "1")
                //{
                    sumOfAdultQty += Convert.ToInt32(oDr["SAdultQuantity"]);
                    sumOfChildQty += Convert.ToInt32(oDr["SChildQuantity"]);
                    sumOfSubTotal1 += Convert.ToInt32(oDr["AdultSubTotal"]);
                    sumOfInfantQty += Convert.ToInt32(oDr["SInfantQuantity"]);
                    sumOfSubTotal2 += Convert.ToInt32(oDr["InfantSubTotal"]);

                    sumOfTotalVisa += Convert.ToInt32(oDr["STotalVisa"]);
                    sumOfDebit += Convert.ToInt32(oDr["Debit"]);
                    //sumOfCredit += Convert.ToInt32(oDr["Credit"]);
                    sumOfBalance += Convert.ToInt32(oDr["Balance"]);
                //}
                //else
                //{
                //    sumOfCredit += Convert.ToInt32(oDr["Credit"]);
                //}
            }

            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            //header customer name
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = false;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 832;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.AgentName + " : " + customerName;
            column.FontSize = 10;
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 240;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.Total;
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfAdultQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfChildQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);


            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfSubTotal1.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfInfantQty.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 52;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 52;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfSubTotal2.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 45;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sumOfTotalVisa.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfDebit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfCredit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfBalance.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);
            return rows;
        }
        #endregion

        #region =============Agent Statement =====================================================
        public ActionResult AgentStatement()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;


            var lstSuppliers = new Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage);
            lstSuppliers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Suppliers = JsonConvert.SerializeObject(lstSuppliers);
            var lstCustomers = new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage);
            lstCustomers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Customers = JsonConvert.SerializeObject(lstCustomers);
            //ViewBag.PaxTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage));
            var lstJourneyTypes = new LookUps().GetSystemLookUpWithCodes("JourneyType", this.CurrentLanguage);
            lstJourneyTypes.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.JourneyTypes = JsonConvert.SerializeObject(lstJourneyTypes);
            var lstAirLines = new BLL.Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage);
            lstAirLines.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.AirLines = JsonConvert.SerializeObject(lstAirLines);
            var lstCostCenters = new Combos().GetDivisions(this.CompanyId);
            lstCostCenters.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.CostCenters = JsonConvert.SerializeObject(lstCostCenters);
            var lstStaffs = new Combos().GetStaffs(this.CompanyId, this.CurrentLanguage);
            lstStaffs.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Staffs = JsonConvert.SerializeObject(lstStaffs);
            var lstPaxTypes = new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage);
            lstPaxTypes.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.PaxTypes = JsonConvert.SerializeObject(lstPaxTypes);
            return View();
        }
        public string ExportAgentStatementToEXCEL(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            Random random = new Random();
            string fileName = "AgentStatement_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            if (_fromDate == "") _fromDate = "1901";
            if (_toDate == "") _toDate = "2100";
            try
            {
                string query = this.CompanyId + ",'" + this.CurrentLanguage+ "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_AgentStatement_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                decimal balance = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                    oDr["Balance"] = balance;
                }
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 25, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IssuedDate, "IssuedDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxType, "PaxType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxName, "PaxName", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Sector, "Sector", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.NoOfSegment, "NoOfSegment", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FareBasis, "FareBasis", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TourCode, "TourCode", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PCC, "PCC", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IATANO, "IATANO", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirLine, "AirLine", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirLineCode, "AirLineCode", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TicketNo, "TicketNo", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirPNR, "AirPNR", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.StaffSign, "StaffSign", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ClientName, "ClientName", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FlightClass, "FlightClass", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FlightNo, "FlightNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TravelDate, "TravelDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ReturnDate, "ReturnDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CostCenter, "CostCenter", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Remarks, "Remarks", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.DueDate, "DueDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CreatedUser, "UserName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.JourneyType, "JourneyType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Location, "LocationName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.MarketFare, "MarketFare", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Tax, "Tax", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Agent Discount", "Discount", 20, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ServiceFee, "ServiceFee", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("STD Comission", "Output_STDCommission", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TDS, "Output_TDS", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SGST, "Output_SGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CGST, "Output_CGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IGST, "Output_IGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Balance, "Balance", 15, ExcelColumn.TextAlignment.Right,"decimal");
                exportColumns.Add(column);

                if (_fromDate == "1901") _fromDate = "";
                if (_toDate == "2100") _toDate = "";
                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Agent Air Ticket  :  Statement", "From : " + _fromDate + " To : " + _toDate);


                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumOfMarketFare = 0;
                decimal _sumOfTax = 0;
                decimal _sumOfServiceFee = 0;
                decimal _sumOfOutput_TDS = 0;
                decimal _sumOfOutput_SGST = 0;
                decimal _sumOfOutput_CGST = 0;
                decimal _sumOfOutput_IGST = 0;
                decimal _sumOfComission = 0;
                decimal _sumOfDiscount = 0;
                decimal _sumOfSupFeesPlusVat = 0;
                decimal _sumOfDebit = 0;
                decimal _sumOfCredit = 0;
                decimal _balance = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumOfMarketFare += Convert.ToDecimal(oDr["MarketFare"]);
                    _sumOfTax += Convert.ToDecimal(oDr["Tax"]);
                    _sumOfServiceFee += Convert.ToDecimal(oDr["ServiceFee"]);
                    _sumOfOutput_SGST += Convert.ToDecimal(oDr["Output_SGST"]);
                    _sumOfOutput_CGST += Convert.ToDecimal(oDr["Output_CGST"]);
                    _sumOfOutput_IGST += Convert.ToDecimal(oDr["Output_IGST"]);
                    _sumOfComission += Convert.ToDecimal(oDr["Output_STDCommission"]);
                    _sumOfOutput_TDS += Convert.ToDecimal(oDr["Output_TDS"]);
                    _sumOfDiscount += Convert.ToDecimal(oDr["Discount"]);
                    _sumOfSupFeesPlusVat += Convert.ToDecimal(oDr["SupFeesPlusVat"]);
                    _sumOfDebit += Convert.ToDecimal(oDr["Debit"]);
                    _sumOfCredit += Convert.ToDecimal(oDr["Credit"]);
                    _balance = Convert.ToDecimal(oDr["Balance"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 28, "string", FooterColumn.TextAlignment.Right,System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfMarketFare.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTax.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfServiceFee.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfComission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutput_TDS.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutput_SGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutput_CGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutput_IGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDebit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCredit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_balance.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                ExcelFile.GenerateFooter(rowNo, FilePath, footerColumns);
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

        [HttpPost]
        public string ExportAgentStatementToPDF(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "AgentStatement_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_AgentStatement_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                DataTable oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                decimal balance = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                    oDr["Balance"] = balance;
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                string customerName = "";
                if (_agentId != "0")
                {
                    queryResult = new BLL.Sales.Customer().GetDataById(Convert.ToInt32( _agentId));
                    BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                    customerName = customer.CustomerNameEn;
                    if (this.CurrentLanguage == "ar") customerName = customer.CustomerNameAR;
                }
                List<TableRow> tableRows = GetTableRows_Agent(oDt);

                List<InfoRow> infoRows = GetFooterRow_Agent(oDt, customerName);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string pageTitle = "From " + _fromDate + " to " + _toDate;
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress + "~" + pageTitle, "Agent Air Ticket Statement", "Agent Air Ticket Statement",
                   "",
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0, showSummary: true, IsDetailedInvoice: true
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

        public List<TableRow> GetTableRows_Agent(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 30;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = "No";
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceNo;
            oPDFColumn.DataField = "InvoiceNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.ClientName;
            oPDFColumn.DataField = "ClientName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.IssuedDate;
            oPDFColumn.DataField = "IssuedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.PaxType;
            oPDFColumn.DataField = "PaxType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.JourneyType;
            oPDFColumn.DataField = "JourneyType";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.PaxName;
            oPDFColumn.DataField = "PaxName";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //oPDFColumn.ShowPageTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.Sector;
            oPDFColumn.DataField = "Sector";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            //oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            //oPDFColumn.Width = 40;
            //oPDFColumn.Height = 18;
            //oPDFColumn.Padding = 5;
            //oPDFColumn.Value = Labels_Travel.PCC;
            //oPDFColumn.DataField = "PCC";
            //oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AirLine;
            oPDFColumn.DataField = "AirLine";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 30;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = "Air Code";
            oPDFColumn.DataField = "AirLineCode";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 75;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.TicketNo;
            oPDFColumn.DataField = "TicketNo";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Balance;
            oPDFColumn.DataField = "Balance";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetFooterRow_Agent(DataTable oDt, string customerName)
        {
            decimal sumOfDebit = 0;
            decimal sumOfCredit = 0;
            decimal sumOfBalance = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                sumOfDebit += Convert.ToInt32(oDr["Debit"]);
                sumOfCredit += Convert.ToInt32(oDr["Credit"]);
                sumOfBalance = Convert.ToInt32(oDr["Balance"]);
            }

            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 515;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 680;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.Total;
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfDebit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfCredit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfBalance.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);
            return rows;
        }
        #endregion

        #region =============Supplier Statement =====================================================
        public ActionResult SupplierStatement()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;


            var lstSuppliers = new Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage);
            lstSuppliers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Suppliers = JsonConvert.SerializeObject(lstSuppliers);
            var lstCustomers = new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage);
            lstCustomers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Customers = JsonConvert.SerializeObject(lstCustomers);
            //ViewBag.PaxTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage));
            var lstJourneyTypes = new LookUps().GetSystemLookUpWithCodes("JourneyType", this.CurrentLanguage);
            lstJourneyTypes.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.JourneyTypes = JsonConvert.SerializeObject(lstJourneyTypes);
            var lstAirLines = new BLL.Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage);
            lstAirLines.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.AirLines = JsonConvert.SerializeObject(lstAirLines);
            var lstCostCenters = new Combos().GetDivisions(this.CompanyId);
            lstCostCenters.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.CostCenters = JsonConvert.SerializeObject(lstCostCenters);
            var lstStaffs = new Combos().GetStaffs(this.CompanyId, this.CurrentLanguage);
            lstStaffs.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Staffs = JsonConvert.SerializeObject(lstStaffs);
            var lstPaxTypes = new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage);
            lstPaxTypes.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.PaxTypes = JsonConvert.SerializeObject(lstPaxTypes);
            return View();
        }
        public string ExportSupplierStatementToEXCEL(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            Random random = new Random();
            string fileName = "SupplierStatement_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new DataTable();
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            if (_fromDate == "") _fromDate = "1901";
            if (_toDate == "") _toDate = "2100";
            try
            {
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_SupplierStatement_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                decimal balance = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                    oDr["Balance"] = balance;
                }
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 25, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IssuedDate, "IssuedDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxType, "PaxType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxName, "PaxName", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Sector, "Sector", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.NoOfSegment, "NoOfSegment", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FareBasis, "FareBasis", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TourCode, "TourCode", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PCC, "PCC", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IATANO, "IATANO", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirLine, "AirLine", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirLineCode, "AirLineCode", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TicketNo, "TicketNo", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirPNR, "AirPNR", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.StaffSign, "StaffSign", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Supplier, "ClientName", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FlightClass, "FlightClass", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FlightNo, "FlightNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TravelDate, "TravelDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ReturnDate, "ReturnDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CostCenter, "CostCenter", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Remarks, "Remarks", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.DueDate, "DueDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CreatedUser, "UserName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.JourneyType, "JourneyType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Location, "LocationName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.MarketFare, "MarketFare", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Tax, "Tax", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SupplierFee, "SupplierFee", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("STD Comission", "Input_STDCommission", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TDS, "Input_TDS", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SGST, "Input_SGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CGST, "Input_CGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.IGST, "Input_IGST", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Credit, "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Balance, "Balance", 15, ExcelColumn.TextAlignment.Right,"decimal");
                exportColumns.Add(column);

                if (_fromDate == "1901") _fromDate = "";
                if (_toDate == "2100") _toDate = "";
                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Supplier  Air Ticket  :  Statement", "From : " + _fromDate + " To : " + _toDate);

                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumOfMarketFare = 0;
                decimal _sumOfTax = 0;
                decimal _sumOfSupplierFee = 0;
                decimal _sumOfInput_TDS = 0;
                decimal _sumOfInput_SGST = 0;
                decimal _sumOfInput_CGST = 0;
                decimal _sumOfInput_IGST = 0;
                decimal _sumOfComission = 0;
                decimal _sumOfDiscount = 0;
                decimal _sumOfDebit = 0;
                decimal _sumOfCredit = 0;
                decimal _balance = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumOfMarketFare += Convert.ToDecimal(oDr["MarketFare"]);
                    _sumOfTax += Convert.ToDecimal(oDr["Tax"]);
                    _sumOfSupplierFee += Convert.ToDecimal(oDr["SupplierFee"]);
                    _sumOfInput_SGST += Convert.ToDecimal(oDr["Input_SGST"]);
                    _sumOfInput_CGST += Convert.ToDecimal(oDr["Input_CGST"]);
                    _sumOfInput_IGST += Convert.ToDecimal(oDr["Input_IGST"]);
                    _sumOfComission += Convert.ToDecimal(oDr["Input_STDCommission"]);
                    _sumOfInput_TDS += Convert.ToDecimal(oDr["Input_TDS"]);
                    _sumOfDebit += Convert.ToDecimal(oDr["Debit"]);
                    _sumOfCredit += Convert.ToDecimal(oDr["Credit"]);
                    _balance = Convert.ToDecimal(oDr["Balance"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 28, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfMarketFare.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTax.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfComission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfInput_TDS.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfInput_SGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfInput_CGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfInput_IGST.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDebit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCredit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_balance.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                ExcelFile.GenerateFooter(rowNo, FilePath, footerColumns);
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

        [HttpPost]
        public string ExportSupplierStatementToPDF(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "AgentStatement_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _paxTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_SupplierStatement_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                DataTable oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                decimal balance = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    balance = balance + Convert.ToDecimal(oDr["Debit"]) - Convert.ToDecimal(oDr["Credit"]);
                    oDr["Balance"] = balance;
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                string customerName = "";
                if (_agentId != "0")
                {
                    queryResult = new BLL.Sales.Customer().GetDataById(Convert.ToInt32(_agentId));
                    BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                    customerName = customer.CustomerNameEn;
                    if (this.CurrentLanguage == "ar") customerName = customer.CustomerNameAR;
                }
                List<TableRow> tableRows = GetTableRows_Supplier(oDt);

                List<InfoRow> infoRows = GetFooterRow_Supplier(oDt, customerName);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string pageTitle = "From " + _fromDate + " to " + _toDate;
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress + "~" + pageTitle, "Supplier Air Ticket Statement", "Supplier Air Ticket Statement",
                   "",
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0, showSummary: true, IsDetailedInvoice: true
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

        public List<TableRow> GetTableRows_Supplier(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 30;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = "No";
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.InvoiceNo;
            oPDFColumn.DataField = "InvoiceNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.Supplier;
            oPDFColumn.DataField = "ClientName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.IssuedDate;
            oPDFColumn.DataField = "IssuedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.PaxType;
            oPDFColumn.DataField = "PaxType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.JourneyType;
            oPDFColumn.DataField = "JourneyType";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.PaxName;
            oPDFColumn.DataField = "PaxName";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //oPDFColumn.ShowPageTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.Sector;
            oPDFColumn.DataField = "Sector";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            //oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            //oPDFColumn.Width = 40;
            //oPDFColumn.Height = 18;
            //oPDFColumn.Padding = 5;
            //oPDFColumn.Value = Labels_Travel.PCC;
            //oPDFColumn.DataField = "PCC";
            //oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AirLine;
            oPDFColumn.DataField = "AirLine";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 30;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = "Air Code";
            oPDFColumn.DataField = "AirLineCode";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 75;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.TicketNo;
            oPDFColumn.DataField = "TicketNo";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Debit;
            oPDFColumn.DataField = "Debit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Credit;
            oPDFColumn.DataField = "Credit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 50;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Finance.Balance;
            oPDFColumn.DataField = "Balance";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);


            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetFooterRow_Supplier(DataTable oDt, string customerName)
        {
            decimal sumOfDebit = 0;
            decimal sumOfCredit = 0;
            decimal sumOfBalance = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                sumOfDebit += Convert.ToInt32(oDr["Debit"]);
                sumOfCredit += Convert.ToInt32(oDr["Credit"]);
                sumOfBalance = Convert.ToInt32(oDr["Balance"]);
            }

            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 515;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 680;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.Total;
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfDebit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfCredit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfBalance.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);
            return rows;
        }
        #endregion
    }
}