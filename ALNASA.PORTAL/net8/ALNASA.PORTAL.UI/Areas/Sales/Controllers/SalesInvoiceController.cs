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
    public class SalesInvoiceController : BaseController
    {
        public ActionResult SalesInvoice()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "SalesInvoice").Single();
            ViewBag.Permissions =  userPrivilege.Permissions;

            var lstStatuses = new List<BOL.ComboData>();
            lstStatuses.Add(new BOL.ComboData() { id = "1", text = "Active" });
            lstStatuses.Add(new BOL.ComboData() { id = "0", text = "Inactive" });
            ViewBag.Statuses = JsonConvert.SerializeObject(lstStatuses);

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tSalesInvoices();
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
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            
            ViewBag.JSONAttachments = "[]";
            var salesInvoice = new tSalesInvoices();
            //gst details
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            salesInvoice.TDS = settings.TDS;
            salesInvoice.SalesInvoiceDate = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year;
            ViewData.Model = salesInvoice;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Sales/Views/SalesInvoice/AddEdit.cshtml");
        }

        [HttpPost]
        public string Save(tSalesInvoices salesInvoice)
        {
            if (salesInvoice.SalesInvoiceId == 0) salesInvoice.CreatedBy = this.UserId;
            else salesInvoice.ModifiedBy = this.UserId;
            salesInvoice.CompanyId = this.CompanyId;
            //Order.AgentId = this.AgentId; //To Do for Agent login 
            salesInvoice.SalesInvoiceDetails = JsonConvert.DeserializeObject<List<tSalesInvoiceDetails>>(salesInvoice.JSONSalesInvoiceDetails);
            SalesInvoice salesInvoiceBLL = new SalesInvoice();

            

            QueryResult queryResult = new QueryResult();
            //check for credit limit
            List<ComboData> lstItems = new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage);
            decimal total = 0;
            foreach (tSalesInvoiceDetails invoice in salesInvoice.SalesInvoiceDetails)
            {
                //if (lstItems.Where(q => q.id == invoice.ItemId.ToString()).FirstOrDefault().val1 == "1")
                total += invoice.NetTotal;
            }

            queryResult = new BLL.Sales.Customer().CheckCustomerCreditLimit(salesInvoice.CustomerId, total);
            if (total == 0) queryResult.OtherData = "1";
            if (queryResult.OtherData.ToString() == "1")
            {
                //check of avl quantity
                string itemIds = "";
                foreach (tSalesInvoiceDetails item in salesInvoice.SalesInvoiceDetails) {
                    itemIds += item.ItemId+",";
                }
                itemIds += "0";
                DataTable oDt = new BLL.Sales.Item().GetItemsAvlQTY(itemIds);
                string errorMessage = "";
                bool avlQtyValidation = true;
                foreach (DataRow oDr in oDt.Rows)
                {
                    tSalesInvoiceDetails item = salesInvoice.SalesInvoiceDetails.Where(w => w.ItemId == Convert.ToInt32(oDr["ItemId"])).Single();
                    if (item.Quantity > Convert.ToInt32(oDr["Quantity"]) && lstItems.Where(q => q.id == oDr["ItemId"].ToString()).FirstOrDefault().val1 == "1")
                    {
                        avlQtyValidation = false;
                        errorMessage += "Sales Quantity (" + item.Quantity + ") for " + item.ItemName + " has more than the available quantity("+ Convert.ToInt32(oDr["Quantity"]) + ")<br/>";
                    }
                }

                if (avlQtyValidation)
                {
                    queryResult = salesInvoiceBLL.Save(salesInvoice);

                    if (salesInvoice.QRText == null)
                    {
                        salesInvoice.SalesInvoiceId = queryResult.RecordId;
                        salesInvoice.QRText = this.DomainURL + "/QRCode/ExportSalesInvoiceToPDF/" + salesInvoice.SalesInvoiceId.ToString();

                        salesInvoice.QRData = ALNASA.PORTAL.Common.QRCodeHandler.GetQRCode(salesInvoice.QRText);
                        if (salesInvoice.SalesInvoiceId == 0) salesInvoice.CreatedBy = this.UserId;
                        else salesInvoice.ModifiedBy = this.UserId;
                        QueryResult queryResultN = salesInvoiceBLL.Save(salesInvoice);
                    }

                    salesInvoice.Attachments = JsonConvert.DeserializeObject<List<BOL.Admin.tAttachments>>(salesInvoice.JSONAttachments);
                    if (salesInvoice.Attachments.Count > 0)
                    {
                        foreach (BOL.Admin.tAttachments attachment in salesInvoice.Attachments.Where(q => q.New))
                        {
                            FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), attachment.FilePath));
                            string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "SalesInvoices");
                            string fileName = "Attachment_" + queryResult.RecordId + "_" + Common.Settings.GetUniqueRandomNumber() + "." + attachment.FilePath.Split('.')[1];
                            if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                            ofile.MoveTo(Path.Combine(destinationPath, fileName));
                            
                            attachment.FilePath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "SalesInvoices", fileName).Replace("~", "");
                        }

                        new SalesInvoice().SaveAttachments(salesInvoice.Attachments, queryResult.RecordId, this.UserId);
                    }
                }
                else {
                    queryResult.ErrorNo = -1;
                    queryResult.ErrorDesc = errorMessage;
                }
            }
            else {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = "Customer Credit Limit is crossed";
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.VatPercent = this.VatPercent;
            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.Customers = JsonConvert.SerializeObject(new BLL.Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            tSalesInvoices salesInvoice = (tSalesInvoices)new SalesInvoice().GetDataById(id).OtherData;
            salesInvoice.JSONSalesInvoiceDetails = JsonConvert.SerializeObject(salesInvoice.SalesInvoiceDetails);
            salesInvoice.JSONAttachments = JsonConvert.SerializeObject(salesInvoice.Attachments);
            ViewBag.JSONAttachments = salesInvoice.JSONAttachments;
            ViewData.Model = salesInvoice;
            ViewBag.CompanyStateId = this.StateId;
            return PartialView("~/Areas/Sales/Views/SalesInvoice/AddEdit.cshtml");
        }

        public string GetSalesOrderById(int id)
        {
            QueryResult queryResult = new SalesOrder().GetDataById(id);
            tSalesOrders salesOrders = (tSalesOrders)queryResult.OtherData;
            foreach (BOL.Admin.tAttachments attachment in salesOrders.Attachments)
            {
                FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("..") + attachment.FilePath));
                string destinationPath = Path.Combine(Server.MapPath("~/UserFiles"), "");
                string fileName = this.UserId + "_File_" + DateTime.Now.Month + "_" + DateTime.Now.Year + ofile.Extension;
                ofile.CopyTo(Path.Combine(destinationPath, fileName), true);
                attachment.FilePath = fileName;
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportSalesOrdersToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "SalesInvoices_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Sales.SalesInvoice().GetSalesInvoices(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_SalesOrders(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Sales Invoices", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Sales Invoices",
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

        public List<TableRow> GetTableRows_SalesOrders(DataTable oDt)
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
            oPDFColumn.DataField = "SalesInvoiceNo";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.InvoiceDate;
            oPDFColumn.DataField = "SalesInvoiceDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 160;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.CustomerName;
            oPDFColumn.DataField = "CustomerName";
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
                queryResult = new BLL.Sales.SalesInvoice().GetDataById(id);
                tSalesInvoices saleInvoice = (tSalesInvoices) queryResult.OtherData;
                if (this.UserId <= 0) this.CreateSessionforQRScan(saleInvoice.CreatedBy);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }
                queryResult = new BLL.Sales.Customer().GetDataById(saleInvoice.CustomerId);
                BOL.Sales.tCustomers customer = (BOL.Sales.tCustomers)queryResult.OtherData;

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tTermsAndConditions_SellAll](1,'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                string sortColumn = " SequenceNo asc";
                gridParram.OrderByColumn = sortColumn;
                gridParram.WhereColumn = "convert(nvarchar(20),IsActive)";
                gridParram.SearchValue = "1";
                gridParram.Flag = 1;

                DataTable oDt = new BLL.Admin.Account().GetDataForGrid(gridParram).Tables[0];

                List<TableRow> tableRows = new List<TableRow>();
                List<InfoRow> infoRows = GetInfoRows_Customer(saleInvoice, customer);
                infoRows = GetInfoRows_Invoice(ref infoRows, saleInvoice, oDt.Rows.Count);
                infoRows = GetInfoRows_SubTotal(ref infoRows, saleInvoice, customer);
                infoRows = GetInfoRows_Bottom(ref infoRows,  oDt, saleInvoice.QRData);
                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                string companyAddress = this.CompanyAddress.Split('~')[0]+"~"+ this.CompanyAddress.Split('~')[1]+ "~~"+"Tax Invoice";
                pdfGenerator.GeneratePDF(pdfPath,"Sales Invoice", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, companyAddress, "", "",
                   "",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Customer(tSalesInvoices salesInvoice, BOL.Sales.tCustomers customer)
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
            column.Text = salesInvoice.SalesInvoiceNo;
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
            column.Text = Convert.ToString(salesInvoice.SalesInvoiceDate);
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
            column.Text = Labels_Sales.CustomerNameAndAddress;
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
            column.Border = false;
            column.Fill = false;
            row.Columns.Add(column);
            rows.Add(row);


            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_Invoice(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tSalesInvoices salesInvoice, int termsCount)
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
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 300;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Item;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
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
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 70;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Price + "  (" + this.Currency + ")";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 85;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_Sales.Total+"  ("+this.Currency+")";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Center;
            row.Columns.Add(column);

            rows.Add(row);


            foreach (tSalesInvoiceDetails salesDetails in salesInvoice.SalesInvoiceDetails)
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
                column.Width = 300;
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
                column.Width = 85;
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
            int noOfRows = 14;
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
                column.Width = 300;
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
                column.Width = 85;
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetInfoRows_SubTotal(ref List<ALNASA.PORTAL.Common.InfoRow> rows, tSalesInvoices salesInvoice, BOL.Sales.tCustomers customer)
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
            foreach (tSalesInvoiceDetails pidetails in salesInvoice.SalesInvoiceDetails)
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
            column.Text = salesInvoice.Commission.ToString();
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
            column.Text = salesInvoice.TDSValue.ToString();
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
            column.Text = salesInvoice.ServiceFee.ToString();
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
            foreach (tSalesInvoiceDetails pidetails in salesInvoice.SalesInvoiceDetails)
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
            foreach (tSalesInvoiceDetails pidetails in salesInvoice.SalesInvoiceDetails)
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
            foreach (tSalesInvoiceDetails pidetails in salesInvoice.SalesInvoiceDetails)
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
            foreach (tSalesInvoiceDetails pidetails in salesInvoice.SalesInvoiceDetails)
            {
                totalAmountDue += pidetails.Total + pidetails.SGSTValue + pidetails.CGSTValue + pidetails.IGSTValue + salesInvoice.TDSValue - salesInvoice.Commission + salesInvoice.ServiceFee;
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
        public string ExportSalesOrdersToEXCEL()
        {
            Random random = new Random();
            string fileName = "SalesInvoices_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Sales.SalesInvoice().GetSalesInvoices(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceNo, "SalesInvoiceNo", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InvoiceDate, "SalesInvoiceDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.CustomerName, "CustomerName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.ReferenceNo, "ReferenceNo", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Total, "Total", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Discount, "Discount", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.VatPercent, "VatPercent", 10, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.VatValue, "VatValue", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.NetTotal, "NetTotal", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Sales Invoices List", "");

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

        public string ChangeStatus(int salesInvoiceId, int statusId)
        {
            return JsonConvert.SerializeObject(new BLL.Sales.SalesInvoice().ChangeStatus(salesInvoiceId, statusId));
        }
    }
}