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
using ALNASA.PORTAL.BOL.Sales;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Sales;
using System.Threading;
using System.IO;
using System.Data;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Sales.Controllers
{
    [Area("Sales")]
    public class PurchaseInvoiceController : BaseController
    {
        public ActionResult PurchaseInvoice()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "PurchaseInvoice").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            var lstStatuses = new List<BOL.ComboData>();
            lstStatuses.Add(new BOL.ComboData() { id = "1", text = "Active" });
            lstStatuses.Add(new BOL.ComboData() { id = "0", text = "Inactive" });
            ViewBag.Statuses = JsonConvert.SerializeObject(lstStatuses);

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tPurchaseInvoices();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewBag.VatPercent = this.VatPercent;
            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.JSONAttachments = "[]";
            var purchaseInvoice = new tPurchaseInvoices();
            //gst details
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            purchaseInvoice.TDS = settings.TDS;
            ViewData.Model = purchaseInvoice;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Sales/Views/PurchaseInvoice/AddEdit.cshtml");
        }

        [HttpPost]
        public string Save(tPurchaseInvoices purchaseInvoice)
        {
            if (purchaseInvoice.PurchaseInvoiceId == 0) purchaseInvoice.CreatedBy = this.UserId;
            else purchaseInvoice.ModifiedBy = this.UserId;
            purchaseInvoice.CompanyId = this.CompanyId;
            //Order.AgentId = this.AgentId; //To Do for Agent login 
            purchaseInvoice.PurchaseInvoiceDetails = JsonConvert.DeserializeObject<List<tPurchaseInvoiceDetails>>(purchaseInvoice.JSONPurchaseInvoiceDetails);
            purchaseInvoice.Attachments = JsonConvert.DeserializeObject<List<tAttachments>>(purchaseInvoice.JSONAttachments);
            PurchaseInvoice purchaseInvoiceBLL = new PurchaseInvoice();

            

            //Order.AgentCommission = GetAgentCommission(Order);
            QueryResult queryResult = purchaseInvoiceBLL.Save(purchaseInvoice);

            if (queryResult.ErrorNo==0 && purchaseInvoice.QRText == null)
            {
                purchaseInvoice.PurchaseInvoiceId = queryResult.RecordId;
                purchaseInvoice.QRText = this.DomainURL + "/QRCode/ExportPurchaseInvoiceToPDF/" + purchaseInvoice.PurchaseInvoiceId.ToString();

                purchaseInvoice.QRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(purchaseInvoice.QRText);
                if (purchaseInvoice.PurchaseInvoiceId == 0) purchaseInvoice.CreatedBy = this.UserId;
                else purchaseInvoice.ModifiedBy = this.UserId;
                QueryResult queryResultN = purchaseInvoiceBLL.Save(purchaseInvoice);
            }

            purchaseInvoice.Attachments = JsonConvert.DeserializeObject<List<BOL.Admin.tAttachments>>(purchaseInvoice.JSONAttachments);
            if (purchaseInvoice.Attachments.Count > 0)
            {
                foreach (BOL.Admin.tAttachments attachment in purchaseInvoice.Attachments.Where(q => q.New))
                {
                    FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), attachment.FilePath));
                    string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "PurchaseInvoices");
                    string fileName = "Attachment_" + queryResult.RecordId + "_" + Common.Settings.GetUniqueRandomNumber() + "." + attachment.FilePath.Split('.')[1];
                    if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                    ofile.MoveTo(Path.Combine(destinationPath, fileName));
                    attachment.FilePath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "PurchaseInvoices", fileName).Replace("~", "");
                }

                new PurchaseInvoice().SaveAttachments(purchaseInvoice.Attachments, queryResult.RecordId, this.UserId);
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.VatPercent = this.VatPercent;
            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            tPurchaseInvoices purchaseInvoice = (tPurchaseInvoices)new PurchaseInvoice().GetDataById(id).OtherData;
            purchaseInvoice.JSONPurchaseInvoiceDetails = JsonConvert.SerializeObject(purchaseInvoice.PurchaseInvoiceDetails);
            purchaseInvoice.JSONAttachments = JsonConvert.SerializeObject(purchaseInvoice.Attachments);
            ViewBag.JSONAttachments = purchaseInvoice.JSONAttachments;
            ViewData.Model = purchaseInvoice;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Sales/Views/PurchaseInvoice/AddEdit.cshtml");
        }

        public string GetPurchaseOrderById(int id)
        {
            QueryResult queryResult = new PurchaseOrder().GetDataById(id);
            tPurchaseOrders purchaseOrders =(tPurchaseOrders) queryResult.OtherData;
            foreach (BOL.Admin.tAttachments attachment in purchaseOrders.Attachments)
            {
                FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("..")+ attachment.FilePath));
                string destinationPath = Path.Combine(Server.MapPath("~/UserFiles"), "");
                string fileName = this.UserId + "_File_" + DateTime.Now.Month + "_" + DateTime.Now.Year  + ofile.Extension;
                ofile.CopyTo(Path.Combine(destinationPath, fileName),true);
                attachment.FilePath = fileName;
            }
            return JsonConvert.SerializeObject(queryResult);
        }
        public string ExportPurchaseInvoicesToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "PurchaseInvoices_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Sales.PurchaseInvoice().GetPurchaseInvoices(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_PurchaseInvoices(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Invoices", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Purchase Invoices",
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

        public List<TableRow> GetTableRows_PurchaseInvoices(DataTable oDt)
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
            oPDFColumn.Value = BOL.Resources.Labels_Sales.InvoiceNo;
            oPDFColumn.DataField = "PurchaseInvoiceNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.InvoiceDate;
            oPDFColumn.DataField = "PurchaseInvoiceDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 160;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.SupplierName;
            oPDFColumn.DataField = "SupplierName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.ReferenceNo;
            oPDFColumn.DataField = "ReferenceNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.SGST;
            oPDFColumn.DataField = "SGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.CGST;
            oPDFColumn.DataField = "CGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.IGST;
            oPDFColumn.DataField = "IGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.NetTotal;
            oPDFColumn.DataField = "NetTotal";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportInvoiceToPDF(int id)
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
                queryResult = new BLL.Sales.PurchaseInvoice().GetDataById(id);
                tPurchaseInvoices saleInvoice = (tPurchaseInvoices)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                queryResult = new BLL.Sales.Supplier().GetDataById(saleInvoice.SupplierId);
                BOL.Sales.tSuppliers supplier = (BOL.Sales.tSuppliers)queryResult.OtherData;
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);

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

                List<TableRow> tableRows = new List<TableRow>();
                List<InfoRow> infoRows = GetInfoRows_Supplier(saleInvoice, supplier);
                infoRows = GetInfoRows_Invoice(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal(ref infoRows, saleInvoice, supplier);
                infoRows = GetInfoRows_Bottom(ref infoRows, oDt, saleInvoice.QRData);

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Purchase Invoice",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Supplier(tPurchaseInvoices purchaseInvoice, BOL.Sales.tSuppliers supplier)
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
            column.Text = purchaseInvoice.PurchaseInvoiceNo;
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
            column.Text = purchaseInvoice.PurchaseInvoiceDate;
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
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);


            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tPurchaseInvoices purchaseInvoice, int termsCount)
        {
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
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
            column.Width = 315;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Item;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Quantity;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Price;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Total;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);


            foreach (tPurchaseInvoiceDetails salesDetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 60;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salesDetails.SLNO.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 315;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salesDetails.ItemName.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salesDetails.Quantity.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salesDetails.Price.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salesDetails.Total.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                rows.Add(row);
            }
            //empty rows
            int noOfRows = 12;
            if (termsCount > 5) noOfRows = noOfRows - (termsCount - 5);
            for (int i = 0; i < noOfRows; i++)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 60;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 315;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
                column.Height = 18;
                column.Padding = 5;
                column.Text = "";
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 70;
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
            column.Text = "Amount in Words : " + Common.AmountInWords.ConvertNumberToWords(purchaseInvoice.NetTotal.ToString()); ;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tPurchaseInvoices purchaseInvoice, BOL.Sales.tSuppliers supplier)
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
            decimal total = 0;
            foreach (tPurchaseInvoiceDetails pidetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                total += (pidetails.Total);
            }
            column.Text = Common.Settings.ConvertTo2DecimalPlaces(total.ToString());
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
            column.Text = purchaseInvoice.Commission.ToString();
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
            column.Text = purchaseInvoice.TDSValue.ToString();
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
            column.Text = purchaseInvoice.SupplierFee.ToString();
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
            foreach (tPurchaseInvoiceDetails pidetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                sgst += (pidetails.SGSTValue);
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
            foreach (tPurchaseInvoiceDetails pidetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                cgst += (pidetails.SGSTValue);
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
            foreach (tPurchaseInvoiceDetails pidetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                igst += (pidetails.IGSTValue);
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
            foreach (tPurchaseInvoiceDetails pidetails in purchaseInvoice.PurchaseInvoiceDetails)
            {
                totalAmountDue += pidetails.Total + pidetails.SGSTValue + pidetails.CGSTValue + pidetails.IGSTValue + purchaseInvoice.TDSValue - purchaseInvoice.Commission+ purchaseInvoice.SupplierFee;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Bottom(ref List<ALNASA.PORTAL.Common.InfoRow> rows, DataTable oDt, string qrData)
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

        public string ExportPurchaseInvoicesToEXCEL()
        {
            Random random = new Random();
            string fileName = "PurchaseInvoices_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Sales.PurchaseInvoice().GetPurchaseInvoices(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceNo, "PurchaseInvoiceNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceDate, "PurchaseInvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.SupplierName, "SupplierName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.ReferenceNo, "ReferenceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Total, "Total", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.SGST, "SGSTValue", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.CGST, "CGSTValue", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.IGST, "IGSTValue", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.NetTotal, "NetTotal", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Purchase Invoices List", "");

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

        public string ChangeStatus(int purchaseInvoiceId, int statusId)
        {
            return JsonConvert.SerializeObject(new BLL.Sales.PurchaseInvoice().ChangeStatus(purchaseInvoiceId, statusId));
        }
    }
}