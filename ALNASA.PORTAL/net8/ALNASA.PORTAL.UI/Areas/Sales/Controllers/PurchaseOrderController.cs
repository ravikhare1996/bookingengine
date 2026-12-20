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
    public class PurchaseOrderController : BaseController
    {
        public ActionResult PurchaseOrder()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "PurchaseOrder").Single();
            ViewBag.Permissions =  userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tPurchaseOrders();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.VatPercent = this.VatPercent;
            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
           
            ViewBag.JSONAttachments = "[]";
            var purchaseOrder = new tPurchaseOrders();
            //gst details
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            purchaseOrder.TDS = settings.TDS;
            ViewData.Model = purchaseOrder;
            ViewBag.CompanyStateId = this.StateId;

            return PartialView("~/Areas/Sales/Views/PurchaseOrder/AddEdit.cshtml");
        }

        [HttpPost]
        public string Save(tPurchaseOrders purchaseOrder)
        {
            if (purchaseOrder.PurchaseOrderId == 0) purchaseOrder.CreatedBy = this.UserId;
            else purchaseOrder.ModifiedBy = this.UserId;
            purchaseOrder.CompanyId = this.CompanyId;
            //Order.AgentId = this.AgentId; //To Do for Agent login 
            purchaseOrder.PurchaseOrderDetails = JsonConvert.DeserializeObject<List<tPurchaseOrderDetails>>(purchaseOrder.JSONPurchaseOrderDetails);
            PurchaseOrder purchaseOrderBLL = new PurchaseOrder();

            //Order.AgentCommission = GetAgentCommission(Order);
            QueryResult queryResult = purchaseOrderBLL.Save(purchaseOrder);

            purchaseOrder.Attachments = JsonConvert.DeserializeObject<List<BOL.Admin.tAttachments>>(purchaseOrder.JSONAttachments);
            if (purchaseOrder.Attachments.Count > 0)
            {
                foreach (BOL.Admin.tAttachments attachment in purchaseOrder.Attachments.Where(q => q.New))
                {
                    FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), attachment.FilePath));
                    string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "PurchaseOrders");
                    string fileName = "Attachment_" + queryResult.RecordId + "_" + Common.Settings.GetUniqueRandomNumber() + "." + attachment.FilePath.Split('.')[1];
                    if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                    ofile.MoveTo(Path.Combine(destinationPath, fileName));
                    attachment.FilePath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "PurchaseOrders", fileName).Replace("~", "");
                }

                new PurchaseOrder().SaveAttachments(purchaseOrder.Attachments, queryResult.RecordId, this.UserId);
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.VatPercent = this.VatPercent;
            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.Suppliers = JsonConvert.SerializeObject(new BLL.Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            tPurchaseOrders purchaseOrder = (tPurchaseOrders)new PurchaseOrder().GetDataById(id).OtherData;
            purchaseOrder.JSONPurchaseOrderDetails = JsonConvert.SerializeObject(purchaseOrder.PurchaseOrderDetails);
            purchaseOrder.JSONAttachments = JsonConvert.SerializeObject(purchaseOrder.Attachments);
            //ViewBag.VatPercent = purchaseOrder.VATPercent;
            ViewBag.JSONAttachments = purchaseOrder.JSONAttachments;
            ViewData.Model = purchaseOrder;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Sales/Views/PurchaseOrder/AddEdit.cshtml");
        }
        public string ExportPurchaseOrdersToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "PurchaseOrders_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Sales.PurchaseOrder().GetPurchaseOrders(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_SalesOrder(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "PurchaseOrders", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Purchase Orders",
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

        public List<TableRow> GetTableRows_SalesOrder(DataTable oDt)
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
            oPDFColumn.Value = BOL.Resources.Labels_Sales.OrderNo;
            oPDFColumn.DataField = "PurchaseOrderNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.PurchaseDate;
            oPDFColumn.DataField = "PurchaseOrderDate";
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
            oPDFColumn.ShowReportTotal = true;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.CGST;
            oPDFColumn.DataField = "CGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = true;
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
                queryResult = new BLL.Sales.PurchaseOrder().GetDataById(id);
                tPurchaseOrders saleInvoice = (tPurchaseOrders)queryResult.OtherData;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                DataTable oDt = BuildInvoiceDataForPDF(saleInvoice.PurchaseOrderDetails.ToDataTable<tPurchaseOrderDetails>());
                List<TableRow> tableRows = GetTableRows_Invoice(oDt);
                List<InfoRow> infoRows = GetInfoRows_Invoice(saleInvoice);

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Purchase Order", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Purchase Order",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice(tPurchaseOrders purchaseOrder)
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
            column.Text = purchaseOrder.PurchaseOrderNo;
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
            column.Text = purchaseOrder.PurchaseOrderDate;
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
            column.Text = purchaseOrder.SupplierName;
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
            column.Text = purchaseOrder.Address;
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
            column.Text = purchaseOrder.CRNumber;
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
            column.Text = purchaseOrder.VATNumber;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //bottom summary rows

            rows.Add(AddInvoiceTotalRow(purchaseOrder.PurchaseOrderDetails.ToDataTable<tPurchaseOrderDetails>()));
            //1th row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 65;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Description;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 400;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "   " + (purchaseOrder.Description != null ? purchaseOrder.Description : "");
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);


            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.SubTotal;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = purchaseOrder.SubTotal.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 465;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Discount;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "0";
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 465;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Total;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = purchaseOrder.Total.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 100;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Amount In Words";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 365;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "   " + Common.AmountInWords.ConvertNumberToWords(purchaseOrder.NetTotal.ToString());
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.VatPercent;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = purchaseOrder.SGSTValue.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 465;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.VatValue;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = purchaseOrder.CGSTValue.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //6nd row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 465;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "   ";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.NetTotal;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 60;
            column.Height = 18;
            column.Padding = 5;
            column.Text = purchaseOrder.NetTotal.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 50;
            column.Padding = 5;
            column.Text = "   ";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);

            rows.Add(row);

            //7th row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 195;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Receiver's Signature";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 195;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 195;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Authorised Signatory";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public ALNASA.PORTAL.Common.InfoRow AddInvoiceTotalRow(DataTable oDt)
        {

            decimal tQuantity = 0;
            decimal tTotal = 0;
            decimal sgstValue = 0;
            decimal cgstValue = 0;
            decimal igstValue = 0;
            decimal tNetTotal = 0;
            foreach (DataRow oDr in oDt.Rows)
            {
                tQuantity += Convert.ToDecimal(oDr["Quantity"]);
                tTotal += Convert.ToDecimal(oDr["Total"]);
                igstValue = Convert.ToDecimal(oDr["igstValue"]);
                cgstValue += Convert.ToDecimal(oDr["cgstValue"]);
                igstValue += Convert.ToDecimal(oDr["igstValue"]);
                tNetTotal += Convert.ToDecimal(oDr["NetTotal"]);
            }
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();
            row.Bottom = true;

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 40;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 160;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Total";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = tQuantity.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = tTotal.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = sgstValue.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = cgstValue.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = igstValue.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 55;
            column.Height = 18;
            column.Padding = 5;
            column.Text = tNetTotal.ToString();
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            return row;
        }

        public List<TableRow> GetTableRows_Invoice(DataTable oDt)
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
            oPDFColumn.Width = 160;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Item;
            oPDFColumn.DataField = "ItemName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Quantity;
            oPDFColumn.DataField = "Quantity";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Price;
            oPDFColumn.DataField = "Price";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.SGST;
            oPDFColumn.DataField = "SGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.CGST;
            oPDFColumn.DataField = "CGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.IGST;
            oPDFColumn.DataField = "IGSTValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.NetTotal;
            oPDFColumn.DataField = "NetTotal";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);

            return rows;
        }

        public DataTable BuildInvoiceDataForPDF(DataTable oDt)
        {
            DataTable oDtN = new DataTable();

            foreach (DataColumn oDc in oDt.Columns)
            {
                oDtN.Columns.Add(new DataColumn(oDc.ColumnName));
            }


            foreach (DataRow oDr in oDt.Rows)
            {
                DataRow oDrN = oDtN.NewRow();
                foreach (DataColumn oDc in oDt.Columns)
                {
                    oDrN[oDc.ColumnName] = oDr[oDc.ColumnName].ToString();
                }
                oDtN.Rows.Add(oDrN);
            }


            //empty Rows
            for (int r = 0; r < 22; r++)
            {
                DataRow oDrN = oDtN.NewRow();
                foreach (DataColumn oDc in oDt.Columns)
                {
                    oDrN[oDc.ColumnName] = "";
                }
                oDtN.Rows.Add(oDrN);
            }

            return oDtN;
        }

        public string ExportPurchaseOrdersToEXCEL()
        {
            Random random = new Random();
            string fileName = "PurchaseOrder_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Sales.PurchaseOrder().GetPurchaseOrders(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.OrderNo, "PurchaseOrderNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.PurchaseDate, "PurchaseOrderDate", 15, ExcelColumn.TextAlignment.Center);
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

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Purchase Order List", "");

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