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
    public class TicketBookingController : BaseController
    {
        public ActionResult TicketBooking()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "TicketBooking").Single();
            ViewBag.Permissions = "11111111";// userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;

            var lstSuppliers = new Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage);
            lstSuppliers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Suppliers = JsonConvert.SerializeObject(lstSuppliers);
            var lstCustomers = new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage);
            lstCustomers.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.All });
            ViewBag.Customers = JsonConvert.SerializeObject(lstCustomers);
            //ViewBag.PaxTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage));
            var lstJourneyTypes= new LookUps().GetSystemLookUpWithCodes("JourneyType", this.CurrentLanguage);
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
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            string today = DateTime.Now.ToString("dd/MM/yyyy");
            tTicketBookings ticketBooking = new tTicketBookings();
            ticketBooking.JourneyType = 2;
            ticketBooking.JSONTicketBookingDetails = "[]";
            ticketBooking.BookingDate = today;
            ViewData.Model = ticketBooking;
            ViewBag.VatPercent = this.VatPercent;

            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.SupplierTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("SupplierType", this.CurrentLanguage));
            ViewBag.BookingTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("tBookingType", this.CurrentLanguage));
            ViewBag.PaxTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage));
            ViewBag.JourneyTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("JourneyType", this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new BLL.Combos().GetAllLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.AirLines = JsonConvert.SerializeObject(new BLL.Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage));
            ViewBag.YesNos = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("YesNo", this.CurrentLanguage));
            var divisions = new Combos().GetDivisions(this.CompanyId);
            //divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.CostCenters = JsonConvert.SerializeObject(divisions);
            ViewBag.Staffs = JsonConvert.SerializeObject(new Combos().GetStaffs(this.CompanyId,this.CurrentLanguage));
            ViewBag.FlightClass = JsonConvert.SerializeObject(GetFlightClass());

            //gst details
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            ticketBooking.SGST = settings.Ticketing_SGST;
            ticketBooking.CGST = settings.Ticketing_CGST;
            ticketBooking.IGST = settings.Ticketing_IGST;
            ticketBooking.TDS = settings.TDS;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Travel/Views/TicketBooking/AddEdit.cshtml");
        }

        public List<ComboData> GetFlightClass()
        {
            List<ComboData> lstFlightClass = new List<ComboData>();
            lstFlightClass.Add(new ComboData { text = "A", id = "A" });
            lstFlightClass.Add(new ComboData { text = "B", id = "B" });
            lstFlightClass.Add(new ComboData { text = "C", id = "C" });
            lstFlightClass.Add(new ComboData { text = "D", id = "D" });
            lstFlightClass.Add(new ComboData { text = "E", id = "E" });
            lstFlightClass.Add(new ComboData { text = "F", id = "F" });
            lstFlightClass.Add(new ComboData { text = "G", id = "G" });
            lstFlightClass.Add(new ComboData { text = "H", id = "H" });
            lstFlightClass.Add(new ComboData { text = "I", id = "I" });
            lstFlightClass.Add(new ComboData { text = "J", id = "J" });
            lstFlightClass.Add(new ComboData { text = "K", id = "K" });
            lstFlightClass.Add(new ComboData { text = "L", id = "L" });
            lstFlightClass.Add(new ComboData { text = "M", id = "M" });
            lstFlightClass.Add(new ComboData { text = "N", id = "N" });
            lstFlightClass.Add(new ComboData { text = "O", id = "O" });
            lstFlightClass.Add(new ComboData { text = "P", id = "P" });
            lstFlightClass.Add(new ComboData { text = "Q", id = "Q" });
            lstFlightClass.Add(new ComboData { text = "R", id = "R" });
            lstFlightClass.Add(new ComboData { text = "S", id = "S" });
            lstFlightClass.Add(new ComboData { text = "T", id = "T" });
            lstFlightClass.Add(new ComboData { text = "U", id = "U" });
            lstFlightClass.Add(new ComboData { text = "V", id = "V" });
            lstFlightClass.Add(new ComboData { text = "W", id = "W" });
            lstFlightClass.Add(new ComboData { text = "X", id = "X" });
            lstFlightClass.Add(new ComboData { text = "Y", id = "Y" });
            lstFlightClass.Add(new ComboData { text = "Z", id = "Z" });
            return lstFlightClass;

        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tTicketBookings ticketBooking)
        {
            ticketBooking.CreatedBy = this.UserId;
            ticketBooking.CompanyId = this.CompanyId;
            ticketBooking.TicketBookingDetails = JsonConvert.DeserializeObject<List<tTicketBookingDetails>>(ticketBooking.JSONTicketBookingDetails);
            TicketBooking routeBLL = new TicketBooking();
            QueryResult queryResult = routeBLL.Save(ticketBooking);

            if (ticketBooking.PQRText == null)
            {
                ticketBooking.TBID = queryResult.RecordId;
                ticketBooking.PQRText = this.DomainURL + "/QRCode/ExportTicketPurchaseInvoiceToPDF/" + ticketBooking.TBID.ToString();
                ticketBooking.SQRText = this.DomainURL + "/QRCode/ExportTicketSalesInvoiceToPDF/" + ticketBooking.TBID.ToString();

                ticketBooking.PQRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(ticketBooking.PQRText);
                ticketBooking.SQRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(ticketBooking.SQRText);
                QueryResult queryResultQR = routeBLL.Save(ticketBooking);
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            tTicketBookings ticketBooking = (tTicketBookings)new TicketBooking().GetDataById(id).OtherData;
            ticketBooking.JSONTicketBookingDetails = JsonConvert.SerializeObject(ticketBooking.TicketBookingDetails);
            ViewData.Model = ticketBooking;
            ViewBag.VatPercent = this.VatPercent;

            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.SupplierTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("SupplierType", this.CurrentLanguage));
            ViewBag.BookingTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("tBookingType", this.CurrentLanguage));
            ViewBag.PaxTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("PaxType", this.CurrentLanguage));
            ViewBag.JourneyTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("JourneyType", this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new BLL.Combos().GetAllLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.AirLines = JsonConvert.SerializeObject(new BLL.Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage));
            ViewBag.YesNos = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("YesNo", this.CurrentLanguage));
            var divisions = new Combos().GetDivisions(this.CompanyId);
            //divisions.Insert(0, new ComboData() { id = "0", text = UI.Resources.Common.Select });
            ViewBag.CostCenters = JsonConvert.SerializeObject(divisions);
            ViewBag.Staffs = JsonConvert.SerializeObject(new Combos().GetStaffs(this.CompanyId, this.CurrentLanguage));
            ViewBag.FlightClass = JsonConvert.SerializeObject(GetFlightClass());

            ViewBag.CompanyStateId = this.StateId;

            return PartialView("~/Areas/Travel/Views/TicketBooking/AddEdit.cshtml");
        }

        public string ExportTicketBookingsToPDF(string _agentId, string _fromDate, string _toDate, string _supplierId, string _subAgent, string _journeyTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "TicketBookings_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                //oDs = new BLL.Travel.TicketBooking().GetTicketBookings(this.CompanyId, this.CurrentLanguage);
                if (_fromDate == "") _fromDate = "1901";
                if (_toDate == "") _toDate = "2100";
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "','" + _fromDate + "','" + _toDate + "',";
                query += _agentId + "," + _supplierId + "," + _journeyTypeId + "," + _costCenterId + "," + _staffId + "," + _airlineId;


                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Travel].[Fn_tTicketBookings_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new BLL.Admin.Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "TicketBookings", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "TicketBookings",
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
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.InvoiceNo;
            oPDFColumn.DataField = "InvoiceNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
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
            oPDFColumn.Value = BOL.Resources.Labels_Travel.BookingDate;
            oPDFColumn.DataField = "BookingDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 150;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Supplier;
            oPDFColumn.DataField = "SupplierName";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 150;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Agent;
            oPDFColumn.DataField = "CustomerName";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 110;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Sector;
            oPDFColumn.DataField = "Sector";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.PurchaseCost;
            oPDFColumn.DataField = "NetSupplierAmount";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.SellingCost;
            oPDFColumn.DataField = "NetSellingPrice";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportTicketBookingsToEXCEL()
        {
            Random random = new Random();
            string fileName = "TicketBooking_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Travel.TicketBooking().GetTicketBookings(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.BookingType, "BookingTypeText", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxType, "PaxTypeText", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PaxName, "PaxName", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Sector, "Sector", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PurchaseCost, "PNetTotal", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SellingCost, "SNetTotal", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Remarks, "Remarks", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "TicketBooking List", "");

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
                queryResult = new BLL.Travel.TicketBooking().GetDataById(id);
                tTicketBookings saleInvoice = (tTicketBookings)queryResult.OtherData;
                queryResult = new BLL.Sales.Customer().GetDataById(saleInvoice.AgentId);
                BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                pdfGenerator.ChangeBorderColor(PdfSharp.Drawing.XColor.FromArgb(255, 151, 148, 148));
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

               
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](6,'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                string sortColumn = " SequenceNo asc";
                gridParram.OrderByColumn = sortColumn;
                gridParram.WhereColumn = "convert(nvarchar(20),IsActive)";
                gridParram.SearchValue = "1";
                gridParram.Flag = 1;

                DataTable oDt = new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0];

                List<InfoRow> infoRows = GetInfoRows_Customer_S(saleInvoice, customer);
                infoRows = GetInfoRows_Invoice_S(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal_S(ref infoRows, saleInvoice,customer);
                infoRows = GetInfoRows_Bottom_S(ref infoRows, oDt, saleInvoice.SQRData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Sales Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Ticket Sales Invoice",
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
        public string ExportSalesInvoiceToPDF_Pax(int id, int tbdid)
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
                queryResult = new BLL.Travel.TicketBooking().GetDataById(id);
                tTicketBookings saleInvoice = (tTicketBookings)queryResult.OtherData;
                List<tTicketBookingDetails> tbDetails = new List<tTicketBookingDetails>();
                tTicketBookingDetails tbDetail = saleInvoice.TicketBookingDetails.Where(q => q.TBDID == tbdid).FirstOrDefault();
                tbDetails.Add(tbDetail);
                saleInvoice.TicketBookingDetails = tbDetails;
                saleInvoice.NetSellingPrice = tbDetail.SellingPrice;
                queryResult = new BLL.Sales.Customer().GetDataById(saleInvoice.AgentId);
                BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                pdfGenerator.ChangeBorderColor(PdfSharp.Drawing.XColor.FromArgb(255, 151, 148, 148));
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

                string qrText = this.DomainURL + "/QRCode/ExportTicketSalesInvoiceToPDF_Pax/" + id+"/"+tbdid;
                string qrData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(qrText);

                List<InfoRow> infoRows = GetInfoRows_Customer_S(saleInvoice, customer);
                infoRows = GetInfoRows_Invoice_S(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal_S(ref infoRows, saleInvoice,customer);
                infoRows = GetInfoRows_Bottom_S(ref infoRows, oDt, qrData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Sales Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Ticket Sales Invoice",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Customer_S(tTicketBookings ticketBooking, BOL.Sales.tCustomers customer)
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
            column.Text = ticketBooking.InvoiceNo;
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
            column.Text = Labels_Sales.InvoiceDateTime;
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
            column.Text = ticketBooking.InvoiceDate;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice_S(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tTicketBookings ticketBooking, int termsCount)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 30;
            column.Padding = 5;
            column.Text = "NO";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Sales.IssueDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 75;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.TicketNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.PassengerName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.Route;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.PaxType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.Total;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.TotalTax;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.NetTotal;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            int rowCounter = 0;
            foreach (tTicketBookingDetails tbDetails in ticketBooking.TicketBookingDetails)
            {
                rowCounter += 1;
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 25;
                column.Height = 18;
                column.Padding = 5;
                column.Text = rowCounter.ToString();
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
                column.Text = ticketBooking.CreatedDate;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 75;
                column.Height = 18;
                column.Padding = 5;
                column.Text = tbDetails.TicketNo;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 130;
                column.Height = 18;
                column.Padding = 5;
                column.Text = tbDetails.PaxName;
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
                column.Text = ticketBooking.Sector.ToString();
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
                column.Text = tbDetails.PaxType.ToString();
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
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SellingTotalAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SellingTotalChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SellingTotalInfant.ToString();
                }
                else if (ticketBooking.JourneyType == 2)
                {
                    //if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.SellingTotalAdult - ticketBooking.ServiceFee).ToString();
                    //else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.SellingTotalChild - ticketBooking.ServiceFee).ToString();
                    //else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.SellingTotalInfant - ticketBooking.ServiceFee).ToString();
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SellingTotalAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SellingTotalChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SellingTotalInfant.ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.Output_SGSTAdult+ ticketBooking.Output_CGSTAdult+ ticketBooking.Output_IGSTAdult + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.Output_SGSTChild + ticketBooking.Output_CGSTChild + ticketBooking.Output_IGSTChild + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.Output_SGSTInfant + ticketBooking.Output_CGSTInfant + ticketBooking.Output_IGSTInfant + ticketBooking.Output_TDS).ToString();
                }
                else if (ticketBooking.JourneyType == 2)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.Output_SGSTAdult + ticketBooking.Output_CGSTAdult + ticketBooking.Output_IGSTAdult + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.Output_SGSTChild + ticketBooking.Output_CGSTChild + ticketBooking.Output_IGSTChild + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.Output_SGSTInfant + ticketBooking.Output_CGSTInfant + ticketBooking.Output_IGSTInfant + ticketBooking.Output_TDS).ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.SellingTotalAdult + ticketBooking.Output_SGSTAdult + ticketBooking.Output_CGSTAdult + ticketBooking.Output_IGSTAdult + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.SellingTotalAdult + ticketBooking.Output_SGSTChild + ticketBooking.Output_CGSTChild + ticketBooking.Output_IGSTChild + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.SellingTotalAdult + ticketBooking.Output_SGSTInfant + ticketBooking.Output_CGSTInfant + ticketBooking.Output_IGSTInfant + ticketBooking.Output_TDS).ToString();
                }
                else
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.SellingTotalAdult + ticketBooking.Output_SGSTAdult + ticketBooking.Output_CGSTAdult + ticketBooking.Output_IGSTAdult + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.SellingTotalChild  + ticketBooking.Output_SGSTChild + ticketBooking.Output_CGSTChild + ticketBooking.Output_IGSTChild + ticketBooking.Output_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.SellingTotalInfant + ticketBooking.Output_SGSTInfant + ticketBooking.Output_CGSTInfant + ticketBooking.Output_IGSTInfant + ticketBooking.Output_TDS).ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                rows.Add(row);
            }

            //empty rows
            int noOfRows = 14 - rowCounter;
            if (termsCount > 5) noOfRows = noOfRows - (termsCount - 5);
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 25;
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
                column.Width = 75;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 130;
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

                rows.Add(row);

            }

            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Amount in Words : "+ Common.AmountInWords.ConvertNumberToWords(ticketBooking.NetSellingPrice.ToString());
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal_S(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tTicketBookings ticketBooking, BOL.Sales.tCustomers customer)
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
            if (ticketBooking.JourneyType == 1)
            {

                column.Text = "0.00";
            }
            else
            {
                decimal total = 0;
                foreach (tTicketBookingDetails tbdetails in ticketBooking.TicketBookingDetails)
                {
                    if (tbdetails.PaxTypeId == 1) total += (ticketBooking.SellingTotalAdult);
                    else if (tbdetails.PaxTypeId == 2) total += (ticketBooking.SellingTotalChild);
                    else if (tbdetails.PaxTypeId == 3) total += (ticketBooking.SellingTotalInfant);
                }
                column.Text = Common.Settings.ConvertTo2DecimalPlaces(total.ToString());
            }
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
            column.Text = ticketBooking.Output_STDCommission.ToString();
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
            column.Text = ticketBooking.Output_TDS.ToString();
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
            column.Text = ticketBooking.ServiceFee.ToString();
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
            decimal sgst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) sgst += ticketBooking.Output_SGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) sgst += ticketBooking.Output_SGSTChild;
                else if (ticketDetail.PaxTypeId == 3) sgst += ticketBooking.Output_SGSTInfant;
            }
            column.Text = sgst.ToString();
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
            decimal cgst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) cgst += ticketBooking.Output_CGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) cgst += ticketBooking.Output_CGSTChild;
                else if (ticketDetail.PaxTypeId == 3) cgst += ticketBooking.Output_CGSTInfant;
            }
            column.Text = cgst.ToString();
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
            decimal igst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) igst += ticketBooking.Output_IGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) igst += ticketBooking.Output_IGSTChild;
                else if (ticketDetail.PaxTypeId == 3) igst += ticketBooking.Output_IGSTInfant;
            }
            column.Text = igst.ToString();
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
            decimal totalAmountDue = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) totalAmountDue += ticketBooking.SellingTotalAdult+ ticketBooking.Output_SGSTAdult+ ticketBooking.Output_CGSTAdult + ticketBooking.Output_IGSTAdult + ticketBooking.Output_TDS;
                else if (ticketDetail.PaxTypeId == 2) totalAmountDue += ticketBooking.SellingTotalChild + ticketBooking.Output_SGSTChild + ticketBooking.Output_CGSTChild + ticketBooking.Output_IGSTChild + ticketBooking.Output_TDS;
                else if (ticketDetail.PaxTypeId == 3) totalAmountDue += ticketBooking.SellingTotalInfant + ticketBooking.Output_SGSTInfant + ticketBooking.Output_CGSTInfant + ticketBooking.Output_IGSTInfant + ticketBooking.Output_TDS;
            }
            column.Text = totalAmountDue.ToString();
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
                queryResult = new BLL.Travel.TicketBooking().GetDataById(id);
                tTicketBookings saleInvoice = (tTicketBookings)queryResult.OtherData;
                queryResult = new BLL.Sales.Supplier().GetDataById(saleInvoice.SupplierId);
                BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                pdfGenerator.ChangeBorderColor(PdfSharp.Drawing.XColor.FromArgb(255, 151, 148, 148));
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](7,'" + this.CurrentLanguage + "')";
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
                infoRows = GetInfoRows_SubTotal_P(ref infoRows, saleInvoice, supplier);
                infoRows = GetInfoRows_Bottom_P(ref infoRows, oDt, saleInvoice.PQRData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Ticket Purchase Invoice",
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

        public string ExportPurchaseInvoiceToPDF_Pax(int id,int tbdid)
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
                queryResult = new BLL.Travel.TicketBooking().GetDataById(id);
                tTicketBookings saleInvoice = (tTicketBookings)queryResult.OtherData;
                List<tTicketBookingDetails> tbDetails = new List<tTicketBookingDetails>();
                tTicketBookingDetails tbDetail = saleInvoice.TicketBookingDetails.Where(q => q.TBDID == tbdid).FirstOrDefault();
                tbDetails.Add(tbDetail);
                saleInvoice.TicketBookingDetails = tbDetails;
                saleInvoice.NetSupplierAmount = tbDetail.SupplierAmount;
                queryResult = new BLL.Sales.Supplier().GetDataById(saleInvoice.SupplierId);
                BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                pdfGenerator.ChangeBorderColor(PdfSharp.Drawing.XColor.FromArgb(255, 151, 148, 148));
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
                string qrText = this.DomainURL + "/QRCode/ExportTicketPurchaseInvoiceToPDF_Pax/" + id + "/" + tbdid;
                string qrData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(qrText);

                List<InfoRow> infoRows = GetInfoRows_Customer_P(saleInvoice, supplier);
                infoRows = GetInfoRows_Invoice_P(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal_P(ref infoRows, saleInvoice, supplier);
                infoRows = GetInfoRows_Bottom_P(ref infoRows,  oDt, qrData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Ticket Purchase Invoice",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Customer_P(tTicketBookings ticketBooking, BOL.Sales.tSuppliers supplier)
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
            column.Text = ticketBooking.InvoiceNo;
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
            column.Text = Labels_Sales.InvoiceDateTime;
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
            column.Text = ticketBooking.InvoiceDate;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tTicketBookings ticketBooking, int termsCount)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 25;
            column.Height = 30;
            column.Padding = 5;
            column.Text = "NO";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Sales.IssueDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 75;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.TicketNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 130;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.PassengerName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.Route;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.PaxType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.Total;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.TotalTax;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 30;
            column.Padding = 5;
            column.Text = Labels_Travel.NetTotal;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            int rowCounter = 0;
            foreach (tTicketBookingDetails tbDetails in ticketBooking.TicketBookingDetails)
            {
                rowCounter += 1;
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 25;
                column.Height = 18;
                column.Padding = 5;
                column.Text = rowCounter.ToString();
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
                column.Text = ticketBooking.CreatedDate;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 75;
                column.Height = 18;
                column.Padding = 5;
                column.Text = tbDetails.TicketNo;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 130;
                column.Height = 18;
                column.Padding = 5;
                column.Text = tbDetails.PaxName;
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
                column.Text = ticketBooking.Sector.ToString();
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
                column.Text = tbDetails.PaxType.ToString();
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
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SupplierTotalAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SupplierTotalChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SupplierTotalInfant.ToString();
                }
                else if (ticketBooking.JourneyType == 2) {
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SupplierTotalAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SupplierTotalChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SupplierTotalInfant.ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.Input_SGSTAdult+ ticketBooking.Input_CGSTAdult+ ticketBooking.Input_IGSTAdult + ticketBooking.Input_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.Input_SGSTChild + ticketBooking.Input_CGSTChild + ticketBooking.Input_IGSTChild + ticketBooking.Input_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.Input_SGSTInfant + ticketBooking.Input_CGSTInfant + ticketBooking.Input_IGSTInfant + ticketBooking.Input_TDS).ToString();
                }
                else if (ticketBooking.JourneyType == 2)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = (ticketBooking.Input_SGSTAdult + ticketBooking.Input_CGSTAdult + ticketBooking.Input_IGSTAdult + ticketBooking.Input_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = (ticketBooking.Input_SGSTChild + ticketBooking.Input_CGSTChild + ticketBooking.Input_IGSTChild + ticketBooking.Input_TDS).ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = (ticketBooking.Input_SGSTInfant + ticketBooking.Input_CGSTInfant + ticketBooking.Input_IGSTInfant + ticketBooking.Input_TDS).ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                if (ticketBooking.JourneyType == 1)
                {
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SupplierAmountAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SupplierAmountChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SupplierAmountInfant.ToString();
                }
                else {
                    if (tbDetails.PaxTypeId == 1) column.Text = ticketBooking.SupplierAmountAdult.ToString();
                    else if (tbDetails.PaxTypeId == 2) column.Text = ticketBooking.SupplierAmountChild.ToString();
                    else if (tbDetails.PaxTypeId == 3) column.Text = ticketBooking.SupplierAmountInfant.ToString();
                }
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                rows.Add(row);
            }

            //empty rows
            int noOfRows = 14- rowCounter;
            if (termsCount > 5) noOfRows = noOfRows - (termsCount - 5);
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 25;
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
                column.Width = 75;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 130;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tTicketBookings ticketBooking, BOL.Sales.tSuppliers supplier)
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
            if (ticketBooking.JourneyType == 1)
            {

                column.Text = "0.00";
            }
            else
            {
                decimal total = 0;
                foreach (tTicketBookingDetails tbdetails in ticketBooking.TicketBookingDetails)
                {
                    if (tbdetails.PaxTypeId == 1) total += (ticketBooking.SupplierTotalAdult);
                    else if (tbdetails.PaxTypeId == 2) total += (ticketBooking.SupplierTotalChild);
                    else if (tbdetails.PaxTypeId == 3) total += (ticketBooking.SupplierTotalInfant);
                }
                column.Text = Common.Settings.ConvertTo2DecimalPlaces(total.ToString());
            }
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
            column.Text = ticketBooking.STDCommission.ToString();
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
            column.Text = ticketBooking.Input_TDS.ToString();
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
            column.Text = ticketBooking.SupplierFee.ToString();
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
            decimal sgst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) sgst += ticketBooking.Input_SGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) sgst += ticketBooking.Input_SGSTChild;
                else if (ticketDetail.PaxTypeId == 3) sgst += ticketBooking.Input_SGSTInfant;
            }
            column.Text = sgst.ToString();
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
            decimal cgst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) cgst += ticketBooking.Input_CGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) cgst += ticketBooking.Input_CGSTChild;
                else if (ticketDetail.PaxTypeId == 3) cgst += ticketBooking.Input_CGSTInfant;
            }
            column.Text = cgst.ToString();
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
            decimal igst = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) igst += ticketBooking.Input_IGSTAdult;
                else if (ticketDetail.PaxTypeId == 2) igst += ticketBooking.Input_IGSTChild;
                else if (ticketDetail.PaxTypeId == 3) igst += ticketBooking.Input_IGSTInfant;
            }
            column.Text = igst.ToString();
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
            decimal totalAmountDue = 0;
            foreach (tTicketBookingDetails ticketDetail in ticketBooking.TicketBookingDetails)
            {
                if (ticketDetail.PaxTypeId == 1) totalAmountDue += ticketBooking.SupplierTotalAdult + ticketBooking.Input_SGSTAdult + ticketBooking.Input_CGSTAdult + ticketBooking.Input_IGSTAdult + ticketBooking.Input_TDS;
                else if (ticketDetail.PaxTypeId == 2) totalAmountDue += ticketBooking.SupplierTotalChild + ticketBooking.Input_SGSTChild + ticketBooking.Input_CGSTChild + ticketBooking.Input_IGSTChild + ticketBooking.Input_TDS;
                else if (ticketDetail.PaxTypeId == 3) totalAmountDue += ticketBooking.SupplierTotalInfant + ticketBooking.Input_SGSTInfant + ticketBooking.Input_CGSTInfant + ticketBooking.Input_IGSTInfant + ticketBooking.Input_TDS;
            }
            column.Text = totalAmountDue.ToString();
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Bottom_P(ref List<ALNASA.PORTAL.Common.InfoRow> rows, DataTable oDt, string qrData)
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

        public string ExportAgentTicketListToEXCEL(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            Random random = new Random();
            string fileName = "AgentAirTicketList_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                gridParram.FunctionDetails = "[Travel].[Fn_AgentStatement_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "convert(nvarchar(20),Tickets)";
                gridParram.SearchValue = "1";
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
                column = new ExcelColumn(Labels_Travel.FlightNo, "FlightNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CostCenter, "CostCenter", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.DueDate, "DueDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CreatedUser, "UserName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.JourneyType, "JourneyType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Agent Comission", "STDCommission", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.InputVat, "InputVat", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Debit, "Debit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Profit, "Profit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);

                if (_fromDate == "1901") _fromDate = "";
                if (_toDate == "2100") _toDate = "";
                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Agent Air Ticket : List", "From : " + _fromDate + " To : " + _toDate);


                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumOfOutputVat = 0;
                decimal _sumOfComission = 0;
                decimal _sumOfDebit = 0;
                decimal _profit = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumOfOutputVat += Convert.ToDecimal(oDr["InputVat"]);
                    _sumOfComission += Convert.ToDecimal(oDr["STDCommission"]);
                    _sumOfDebit += Convert.ToDecimal(oDr["Debit"]);
                    _profit += Convert.ToDecimal(oDr["Profit"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 22, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfComission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutputVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfDebit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_profit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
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

        public string ExportSupplierTicketListToEXCEL(string _fromDate, string _toDate, string _agentId, string _supplierId, string _journeyTypeId, string _paxTypeId, string _costCenterId, string _staffId, string _airlineId)
        {
            Random random = new Random();
            string fileName = "SupplierAirTicketList_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                gridParram.WhereColumn = "convert(nvarchar(20),Tickets)";
                gridParram.SearchValue = "1";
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
                column = new ExcelColumn("Supplier Name", "ClientName", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FlightNo, "FlightNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CostCenter, "CostCenter", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.DueDate, "DueDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.CreatedUser, "UserName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.JourneyType, "JourneyType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Supl Comission", "STDCommission", 25, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.OutputVat, "OutputVat", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn("Net Total", "Credit", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);

                if (_fromDate == "1901") _fromDate = "";
                if (_toDate == "2100") _toDate = "";
                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Agent Air Ticket : List", "From : " + _fromDate + " To : " + _toDate);


                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumOfOutputVat = 0;
                decimal _sumOfComission = 0;
                decimal _sumOfCredit = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumOfOutputVat += Convert.ToDecimal(oDr["OutputVat"]);
                    _sumOfComission += Convert.ToDecimal(oDr["STDCommission"]);
                    _sumOfCredit += Convert.ToDecimal(oDr["Credit"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 22, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfComission.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfOutputVat.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfCredit.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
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
    }
}