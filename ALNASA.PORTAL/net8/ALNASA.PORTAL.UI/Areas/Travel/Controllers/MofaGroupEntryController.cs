using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Models;
using Newtonsoft.Json;
using ALNASA.PORTAL.UI.Controllers;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Travel;
using System.Threading;
using System.Data;
using ALNASA.PORTAL.Common;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Travel.Controllers
{
    [Area("Travel")]
    public class MofaGroupEntryController : BaseController
    {
        public ActionResult MofaGroupEntry()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "MofaGroupEntry").Single();
            ViewBag.Permissions = "11111111";// userPrivilege.Permissions;
            ViewBag.UserType = this.UserType;
            ViewBag.AgentId = 0;
            if (this.UserType == "Agent")
                ViewBag.AgentId = Convert.ToInt16(this.ReferenceId);

            List<ComboData> lstCustomer = new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage);
            lstCustomer.Insert(0, new ComboData() { id = "0", text = "All" });
            List<ComboData> lstSupplier = new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage);
            lstSupplier.Insert(0, new ComboData() { id = "0", text = "All" });
            List<ComboData> lstSubAgents = new Combos().GetAllSubAgents(this.CompanyId, this.CurrentLanguage,0);
            lstSubAgents.Insert(0, new ComboData() { id = "0", text = "All" });
            ViewBag.SubAgents = JsonConvert.SerializeObject(lstSubAgents);
            ViewBag.Customers = JsonConvert.SerializeObject(lstCustomer);
            ViewBag.Suppliers = JsonConvert.SerializeObject(lstSupplier);

            var lstStatuses = new List<BOL.ComboData>();
            lstStatuses.Add(new BOL.ComboData() { id = "1", text = "Active" });
            lstStatuses.Add(new BOL.ComboData() { id = "0", text = "Inactive" });
            ViewBag.Statuses = JsonConvert.SerializeObject(lstStatuses);

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tMofaGroupEntrys();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            string today = DateTime.Now.ToString("dd/MM/yyyy");
            tMofaGroupEntrys mofaGroupEntry = new tMofaGroupEntrys();
            mofaGroupEntry.InvoiceDate = today;
            ViewData.Model = mofaGroupEntry;
            ViewBag.VatPercent = this.VatPercent;

            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new BLL.Combos().GetAllUmrahLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.SubAgents = JsonConvert.SerializeObject(new BLL.Combos().GetAllSubAgents(this.CompanyId, this.CurrentLanguage,0));
            ViewBag.Countries = JsonConvert.SerializeObject(new BLL.Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.Cities = JsonConvert.SerializeObject(new BLL.Combos().GetCities(0, this.CompanyId, this.CurrentLanguage));
            List<ComboData> discountTypes = new List<ComboData>();
            discountTypes.Add(new ComboData() { id = "1", text = "Value" });
            discountTypes.Add(new ComboData() { id = "2", text = "Percent" });
            ViewBag.DiscountTypes = JsonConvert.SerializeObject(discountTypes);

            //get gst details
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            mofaGroupEntry.SGST = settings.Mofa_SGST;
            mofaGroupEntry.CGST = settings.Mofa_CGST;
            mofaGroupEntry.IGST = settings.Mofa_IGST;
            mofaGroupEntry.TDS = settings.TDS;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Travel/Views/MofaGroupEntry/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tMofaGroupEntrys mofaGroupEntry)
        {
            mofaGroupEntry.CreatedBy = this.UserId;
            mofaGroupEntry.CompanyId = this.CompanyId;
            
            MofaGroupEntry routeBLL = new MofaGroupEntry();
            QueryResult queryResult = routeBLL.Save(mofaGroupEntry);

            if (mofaGroupEntry.PQRText == null)
            {
                mofaGroupEntry.MGEID = queryResult.RecordId;
                mofaGroupEntry.PQRText = this.DomainURL + "/QRCode/ExportMofaPurchaseInvoiceToPDF/" + mofaGroupEntry.MGEID.ToString();
                mofaGroupEntry.SQRText = this.DomainURL + "/QRCode/ExportMofaSalesInvoiceToPDF/" + mofaGroupEntry.MGEID.ToString();

                mofaGroupEntry.PQRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(mofaGroupEntry.PQRText);
                mofaGroupEntry.SQRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(mofaGroupEntry.SQRText);
                QueryResult queryResultQR = routeBLL.Save(mofaGroupEntry);
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            tMofaGroupEntrys mofaGroupEntry = (tMofaGroupEntrys)new MofaGroupEntry().GetDataById(id).OtherData;
            ViewData.Model = mofaGroupEntry;
            ViewBag.VatPercent = this.VatPercent;

            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new BLL.Combos().GetAllUmrahLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.SubAgents = JsonConvert.SerializeObject(new BLL.Combos().GetAllSubAgents(this.CompanyId, this.CurrentLanguage, mofaGroupEntry.AgentId));
            ViewBag.Countries = JsonConvert.SerializeObject(new BLL.Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.Cities = JsonConvert.SerializeObject(new BLL.Combos().GetCities(mofaGroupEntry.CountryId, this.CompanyId, this.CurrentLanguage));

            List<ComboData> discountTypes = new List<ComboData>();
            discountTypes.Add(new ComboData() { id = "1", text = "Value" });
            discountTypes.Add(new ComboData() { id = "2", text = "Percent" });
            ViewBag.DiscountTypes = JsonConvert.SerializeObject(discountTypes);
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Travel/Views/MofaGroupEntry/AddEdit.cshtml");
        }

        public string ExportMofaGroupEntrysToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "MofaGroupEntrys_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Travel.MofaGroupEntry().GetMofaGroupEntrys(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "MofaGroupEntrys", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "MofaGroupEntrys",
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
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.BookingType;
            oPDFColumn.DataField = "BookingTypeText";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.PaxType;
            oPDFColumn.DataField = "PaxTypeText";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 150;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.PaxName;
            oPDFColumn.DataField = "PaxName";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 150;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Sector;
            oPDFColumn.DataField = "Sector";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.NetTotal;
            oPDFColumn.DataField = "PNetTotal";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.SellingCost;
            oPDFColumn.DataField = "SNetTotal";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 155;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Remarks;
            oPDFColumn.DataField = "Remarks";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportMofaGroupEntrysToEXCEL(string _fromDate, string _toDate, int _agentId,int _supplierId, int _subAgent)
        {
            Random random = new Random();
            string fileName = "MofaGroupEntry_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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

                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";

                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _subAgent + "," + _supplierId;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_tMofaGroupEntrys_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " Agent asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;
                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Agent, "Agent", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.MofaDate, "MofaDate", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupCode, "GroupCode", 20, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupName, "GroupName", 25, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Country, "Country", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultRate, "SAdultRate", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultQuantity, "SAdultQuantity", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantQuantity, "SInfantQuantity", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TotalVisa, "SInfantRate", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.NetTotal, "SNetTotal", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Profit, "Profit", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "MofaGroupEntry List", "");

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

        public string ExportAgentMofaGroupEntryToEXCEL(string _fromDate, string _toDate, int _agentId, int _supplierId, int _subAgent)
        {
            Random random = new Random();
            string fileName = "AgentMofaGroupEntry_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";

                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',"+ _supplierId + "," + _agentId + ","+ _subAgent;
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
                column = new ExcelColumn(Labels_Travel.MofaDate, "MofaDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupCode, "GroupCode", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupName, "GroupName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Hotel.Nationality, "Country", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultRate, "SAdultRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultQuantity, "SAdultQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ChildQuantity, "SChildQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Total Adt & CHD", "AdultSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantRate, "SInfantRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantQuantity, "SInfantQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Total Infant", "InfantSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Agent Discount", "SDiscount", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InputVat, "SVatValue", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TotalVisa, "STotalVisa", 15, ExcelColumn.TextAlignment.Right, "number");
                exportColumns.Add(column);
                column = new ExcelColumn("Net Total", "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Profit, "Profit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Agent : Umrah Visa Group Mofa Entry List", "From : " + _fromDate + " To : " + _toDate);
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
                decimal _sumNetTotal = 0;
                decimal _sumOfprofit = 0;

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
                    _sumNetTotal += Convert.ToDecimal(oDr["Debit"]);
                    _sumOfprofit = Convert.ToDecimal(oDr["Profit"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 9, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumAdultQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumChildQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal1.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumInfantQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal2.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotalVisa.ToString(), 1, "number", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumNetTotal.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfprofit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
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

        public string ExportSupplierMofaGroupEntryToEXCEL(string _fromDate, string _toDate, int _agentId, int _supplierId, int _subAgent)
        {
            Random random = new Random();
            string fileName = "SupplierMofaGroupEntry_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";

                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "'," + _supplierId + "," + _agentId + "," + _subAgent;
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

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Supplier Name", "Supplier", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InvoiceNo, "InvoiceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceDate, "InvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.MofaDate, "MofaDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupCode, "GroupCode", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GroupName, "GroupName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Hotel.Nationality, "Country", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultRate, "PAdultRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AdultQuantity, "PAdultQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ChildQuantity, "PChildQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Total Adt & CHD", "AdultSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantRate, "PInfantRate", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InfantQuantity, "PInfantQuantity", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Total Infant", "InfantSubTotal", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Supplier Discount", "PDiscount", 20, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.OutputVat, "PVatValue", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.TotalVisa, "PTotalVisa", 15, ExcelColumn.TextAlignment.Right, "number");
                exportColumns.Add(column);
                column = new ExcelColumn("Net Total", "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Supplier : Umrah Visa Group Mofa Entry List", "From : " + _fromDate + " To : " + _toDate);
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
                decimal _sumNetTotal = 0;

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
                    _sumNetTotal += Convert.ToDecimal(oDr["Credit"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 9, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumAdultQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumChildQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal1.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumInfantQty.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_SumOfSubTotal2.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDiscount.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotalVisa.ToString(), 1, "number", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumNetTotal.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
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

        #region =========== Sales Invoice ======================
        public string ExportSalesInvoiceToPDF(int id)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Invoice_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
           
            QueryResult queryResult = new QueryResult();
            try
            {
                queryResult = new BLL.Travel.MofaGroupEntry().GetDataById(id);
                tMofaGroupEntrys saleInvoice = (tMofaGroupEntrys)queryResult.OtherData;
                queryResult = new BLL.Sales.Customer().GetDataById(saleInvoice.AgentId);
                BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](4,'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                string sortColumn = " SequenceNo asc";
                gridParram.OrderByColumn = sortColumn;
                gridParram.WhereColumn = "convert(nvarchar(20),IsActive)";
                gridParram.SearchValue = "1";
                gridParram.Flag = 1;

                DataTable oDt = new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0];



                List<InfoRow> infoRows = GetInfoRows_Customer_S(saleInvoice,customer);
                infoRows = GetInfoRows_Invoice_S(ref infoRows,saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal_S(ref infoRows, saleInvoice,customer);
                infoRows = GetInfoRows_Bottom_S(ref infoRows, oDt, saleInvoice.SQRData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Sales Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Sales Invoice",
                   BOL.Resources.Labels_Finance.VatNo + " : " + this.VatNo,
                   new List<TableRow>(), infoRows,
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Customer_S(tMofaGroupEntrys mofaGroupEntry, BOL.Sales.tCustomers customer)
        {
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.InvoiceNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 205;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.InvoiceNo;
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
            column.Text = Labels_Sales.InvoiceDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.InvoiceDate;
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
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Customer Name & Billinng Address";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd Row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.CustomerName;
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
            column.Text = customer.CustomerNameEn;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4rd Row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Address;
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
            column.Text = customer.Address;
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
            column.Text = Labels_Sales.CRNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 205;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.CRNumber;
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
            column.Text = Labels_Sales.VATNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.VATNumber;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            row = new InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);


            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice_S(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tMofaGroupEntrys mofaGroupEntry,int termsCount)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.SLNO;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Type";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.GroupCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Rate A";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Qty A";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Qty CHD";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Rate Inf";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "QTY Inf";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Visa";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "1";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Umrah";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.GroupCode;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Umrah Visa";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SAdultRate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SAdultQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SChildQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SInfantRate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SInfantQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.STotalVisa.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //empty rows
            int noOfRows = 12;
            if (termsCount > 5) noOfRows = noOfRows - (termsCount - 5);
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 40;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 55;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 90;
                column.Height = 18;
                column.Padding = 5;
                column.Text ="";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 100;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                rows.Add(row);

            }

            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            row.Columns.Add(column);

            rows.Add(row);

            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 10;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal_S(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tMofaGroupEntrys mofaGroupEntry, BOL.Sales.tCustomers customer)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new InfoColumn();

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 285;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Bank Details";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.FontSize = 10;
            column.ForeColor = PdfSharp.Drawing.XBrushes.Red;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 80;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "HSN/SAC";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Taxable Amount ";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(mofaGroupEntry.STotal.ToString());
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.AccountName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.AccountHolderName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 80;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "9985";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.Commission;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SCommission.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.BankName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.BankName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.TDS;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.STDS.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.AccountNo;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.AccountNo;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "MF";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "0.00";
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Branch";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.Branch;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.SGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SSGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "IFSC Code";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = customer.IFSCCode;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.CGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SCGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.SwiftCode;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.IGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SIGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //8th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 415;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Note: * Voidation & Refund as per fare rules.";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Amount Due";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            
            column.Text = mofaGroupEntry.SNetTotal.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Bottom_S(ref List<ALNASA.PORTAL.Common.InfoRow> rows, DataTable oDt, string qrData)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 2;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 450;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Terms and Conditions";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.FontSize = 10;
            column.ForeColor = PdfSharp.Drawing.XBrushes.Red;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 135;
            column.Height = 18;
            column.Padding = 5;
            column.Text = qrData;
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.QR = true;
            column.QRWidth = 100;
            column.QRHeight = 100;

            row.Columns.Add(column);
            rows.Add(row);

            int minRows = 5;
            int maxRows = oDt.Rows.Count;
            int noOfRows = minRows;
            if (maxRows > minRows) noOfRows = maxRows;
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 450;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDt.Rows.Count > i ? oDt.Rows[i]["TermsAndCondition"].ToString() : "";
                column.Header = true;
                column.Border = false;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                rows.Add(row);
            }

            return rows;
        }
        #endregion

        #region =========== Purchase Invoice ======================
        public string ExportPurchaseInvoiceToPDF(int id)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Invoice_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                queryResult = new BLL.Travel.MofaGroupEntry().GetDataById(id);
                tMofaGroupEntrys saleInvoice = (tMofaGroupEntrys)queryResult.OtherData;
                queryResult = new BLL.Sales.Supplier().GetDataById(saleInvoice.SupplierId);
                BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](5,'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                string sortColumn = " SequenceNo asc";
                gridParram.OrderByColumn = sortColumn;
                gridParram.WhereColumn = "convert(nvarchar(20),IsActive)";
                gridParram.SearchValue = "1";
                gridParram.Flag = 1;

                DataTable oDt = new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0];

                List<InfoRow> infoRows = GetInfoRows_Customer_P(saleInvoice, supplier);
                infoRows = GetInfoRows_Invoice_P(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal_P(ref infoRows, saleInvoice,supplier);
                infoRows = GetInfoRows_Bottom_P(ref infoRows, oDt, saleInvoice.PQRData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Purchase Invoice",
                   BOL.Resources.Labels_Finance.VatNo + " : " + this.VatNo,
                   new List<TableRow>(), infoRows,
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Customer_P(tMofaGroupEntrys mofaGroupEntry, BOL.Sales.tSuppliers supplier)
        {
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.InvoiceNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 205;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.InvoiceNo;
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
            column.Text = Labels_Sales.InvoiceDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.InvoiceDate;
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
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Supplier Name & Billinng Address";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd Row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.SupplierName;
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
            column.Text = supplier.SupplierNameEn;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4rd Row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Address;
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
            column.Text = supplier.Address;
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
            column.Text = Labels_Sales.CRNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 205;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.CRNumber;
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
            column.Text = Labels_Sales.VATNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.VATNumber;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            row = new InfoRow();
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);


            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tMofaGroupEntrys mofaGroupEntry, int termsCount)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.SLNO;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Type";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.GroupCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Rate A";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Qty A";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Qty CHD";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Rate Inf";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "QTY Inf";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Visa";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "1";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Umrah";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.GroupCode;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Umrah Visa";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PAdultRate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PAdultQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PChildQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PInfantRate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PInfantQuantity.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PTotalVisa.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //empty rows
            int noOfRows = 12;
            if (termsCount > 5) noOfRows = noOfRows - (termsCount - 5);
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 40;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 55;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 90;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 100;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                rows.Add(row);

            }

            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            row.Columns.Add(column);

            rows.Add(row);

            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 10;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tMofaGroupEntrys mofaGroupEntry, BOL.Sales.tSuppliers supplier)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 285;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Bank Details";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.FontSize = 10;
            column.ForeColor = PdfSharp.Drawing.XBrushes.Red;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 80;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "HSN/SAC";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Taxable Amount ";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(mofaGroupEntry.PTotal.ToString());
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.AccountName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.AccountHolderName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 80;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "9985";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.Commission;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PCommission.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.BankName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.BankName;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.TDS;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PTDS.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.AccountNo;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.AccountNo;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "MF";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.SupplierFee.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Branch";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.Branch;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.SGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PSGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "IFSC Code";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = supplier.IFSCCode;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.CGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PCGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Umrah.SwiftCode;
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 185;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Travel.IGST;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PIGST.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //8th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 415;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Note: * Voidation & Refund as per fare rules.";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 120;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total Amount Due";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(245, 245, 245);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = mofaGroupEntry.PNetTotal.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 255, 255);
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Bottom_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, DataTable oDt,string qrData)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 2;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 450;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Terms and Conditions";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.FontSize = 10;
            column.ForeColor = PdfSharp.Drawing.XBrushes.Red;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 135;
            column.Height = 18;
            column.Padding = 5;
            column.Text = qrData;
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            column.QR = true;
            column.QRWidth = 100;
            column.QRHeight = 100;

            row.Columns.Add(column);
            rows.Add(row);

            int minRows = 5;
            int maxRows = oDt.Rows.Count;
            int noOfRows = minRows;
            if (maxRows > minRows) noOfRows = maxRows;
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 450;
                column.Height = 18;
                column.Padding = 5;
                column.Text = oDt.Rows.Count > i ? oDt.Rows[i]["TermsAndCondition"].ToString() : "";
                column.Header = true;
                column.Border = false;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                rows.Add(row);
            }

            return rows;
        }
        #endregion

        public string SaveMofaPayment(tMofaPayments mofaPayment)
        {
            mofaPayment.UserId = this.UserId;
            return JsonConvert.SerializeObject(new BLL.Travel.MofaGroupEntry().SaveMofaPayment(mofaPayment));
        }

        public ActionResult PaymentList(int id, int type)
        {
            QueryResult queryResult = new BLL.Travel.MofaGroupEntry().GetPaymentListData(id);
            ViewBag.PaymentData = queryResult.OtherData1;
            ViewBag.Type = type;

            decimal total = 0;
            if (type == 1)
            {
                foreach (DataRow oDr in ((DataTable)queryResult.OtherData1).Rows)
                {
                    total += Convert.ToDecimal(oDr["Amount"]);
                }
            }
            else
            {
                foreach (DataRow oDr in ((DataTable)queryResult.OtherData2).Rows)
                {
                    total += Convert.ToDecimal(oDr["Amount"]);
                }
            }
            ViewBag.Balance = Settings.ConvertTo2DecimalPlaces(total.ToString());
            return View();
        }

        public string SaveMofaReceipt(tMofaReceipts mofaReceipt)
        {
            mofaReceipt.UserId = this.UserId;
            return JsonConvert.SerializeObject(new BLL.Travel.MofaGroupEntry().SaveMofaReceipt(mofaReceipt));
        }

        public ActionResult ReceiptList(int id, int type)
        {
            QueryResult queryResult = new BLL.Travel.MofaGroupEntry().GetReceiptListData(id);
            ViewBag.ReceiptData = queryResult.OtherData1;
            ViewBag.Type = type;

            decimal total = 0;
            if (type == 1)
            {
                foreach (DataRow oDr in ((DataTable)queryResult.OtherData1).Rows)
                {
                    total += Convert.ToDecimal(oDr["Amount"]);
                }
            }
            else
            {
                foreach (DataRow oDr in ((DataTable)queryResult.OtherData2).Rows)
                {
                    total += Convert.ToDecimal(oDr["Amount"]);
                }
            }
            ViewBag.Balance = Settings.ConvertTo2DecimalPlaces(total.ToString());
            return View();
        }

        public string ChangeStatus(int mgeid, int statusId)
        {
            return JsonConvert.SerializeObject(new BLL.Travel.MofaGroupEntry().ChangeStatus(mgeid, statusId));
        }


        [HttpPost]
        public string ExportMofaGroupEntryListToPDF(string _fromDate, string _toDate, int _agentId, int _supplierId, int _subAgent)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "MofaEntryReport_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";

                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _subAgent + "," + _supplierId;
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_tMofaGroupEntrys_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " Agent asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;
                oDs = new Company().GetDataForGrid(gridParram);

                string customerName = "";
                if (_agentId != 0)
                {
                    queryResult = new BLL.Sales.Customer().GetDataById(_agentId);
                    BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                    customerName = Labels_Umrah.AgentName +" : " + customer.CustomerNameEn;
                    if (this.CurrentLanguage == "ar") customerName = Labels_Umrah.AgentName + " : " + customer.CustomerNameAR;
                }

                if (_supplierId != 0)
                {
                    queryResult = new BLL.Sales.Supplier().GetDataById(_supplierId);
                    BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                    if (customerName != "")
                    {
                        customerName +=", "+Labels_Umrah.Supplier+" : "+ supplier.SupplierNameEn;
                        if (this.CurrentLanguage == "ar") customerName += ", " + Labels_Umrah.Supplier + " : " + supplier.SupplierNameEn;
                    }
                    else {
                        customerName += Labels_Umrah.Supplier + " : " + supplier.SupplierNameEn;
                        if (this.CurrentLanguage == "ar") customerName += Labels_Umrah.Supplier + " : " + supplier.SupplierNameEn;
                    }
                }

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_MofaEntry(oDs.Tables[0]);

                List<InfoRow> infoRows = GetFooterRow_MofaEntry(oDs.Tables[0], customerName);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string pageTitle = "";
                pdfGenerator.GeneratePDF(pdfPath, "Data", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress + "~" + pageTitle, "Mofa Group Entry", "Mofa Group Entry",
                   "",
                   tableRows, infoRows,
                   datetimeNow, this.UserName, 0, showSummary: true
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

        public List<TableRow> GetTableRows_MofaEntry(DataTable oDt)
        {
            List<ALNASA.PORTAL.Common.TableRow> rows = new List<ALNASA.PORTAL.Common.TableRow>();
            ALNASA.PORTAL.Common.TableRow row = new ALNASA.PORTAL.Common.TableRow();
            row = new ALNASA.PORTAL.Common.TableRow();
            row.DataTable = oDt;
            row.Title = "";
            row.ShowTitle = false;
            ALNASA.PORTAL.Common.PDFColumn oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 40;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Umrah.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 106;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.Agent;
            oPDFColumn.DataField = "Agent";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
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
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Umrah.GroupCode;
            oPDFColumn.DataField = "GroupCode";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Hotel.Nationality;
            oPDFColumn.DataField = "Country";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            //oPDFColumn.ShowPageTotal = true;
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
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.AdultRate;
            oPDFColumn.DataField = "SAdultRate";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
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
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.SubTotal;
            oPDFColumn.DataField = "InfantSubTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.TotalVisa;
            oPDFColumn.DataField = "STotalVisa";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.NetTotal;
            oPDFColumn.DataField = "SNetTotal";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new ALNASA.PORTAL.Common.PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 5;
            oPDFColumn.Value = Labels_Travel.Profit;
            oPDFColumn.DataField = "Profit";
            oPDFColumn.Alignment = ALNASA.PORTAL.Common.PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetFooterRow_MofaEntry(DataTable oDt,string customerName)
        {
            int sumOfAdultQty = 0;
            int sumOfChildQty = 0;
            decimal sumOfSubTotal1 = 0;
            int sumOfInfantQty = 0;
            decimal sumOfSubTotal2 = 0;
            int sumOfTotalVisa = 0;
            decimal sumOfNetTotal = 0;
            decimal sumOfProfit = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                sumOfAdultQty += Convert.ToInt32(oDr["SAdultQuantity"]);
                sumOfChildQty += Convert.ToInt32(oDr["SChildQuantity"]);
                sumOfSubTotal1 += Convert.ToInt32(oDr["AdultSubTotal"]);
                sumOfInfantQty += Convert.ToInt32(oDr["SInfantQuantity"]);
                sumOfSubTotal2 += Convert.ToInt32(oDr["InfantSubTotal"]);

                sumOfTotalVisa += Convert.ToInt32(oDr["STotalVisa"]);
                sumOfNetTotal += Convert.ToInt32(oDr["SNetTotal"]);
                sumOfProfit += Convert.ToInt32(oDr["Profit"]);
            }

            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();

            if (customerName != "")
            {
                //header customer name
                row = new ALNASA.PORTAL.Common.InfoRow();
                row.Bottom = false;

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 832;
                column.Height = 18;
                column.Padding = 5;
                column.Text = customerName;
                column.FontSize = 10;
                column.Header = true;
                column.Border = false;
                column.Fill = false;
                column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                row.Columns.Add(column);

                rows.Add(row);
            }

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
            column.Width = 318;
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
            column.Width = 60;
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
            column.Width = 60;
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
            column.Width = 52;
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
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfNetTotal.ToString());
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
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(sumOfProfit.ToString());
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.SetFillColor(255, 192, 0);
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);
            return rows;
        }
    }
}