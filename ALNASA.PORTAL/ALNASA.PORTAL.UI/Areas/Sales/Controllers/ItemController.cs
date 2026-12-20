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
    public class ItemController : BaseController
    {
        public ActionResult Item()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "Item").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tItems();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewData.Model = new tItems();
            ViewBag.InventoryTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("inventoryType", this.CurrentLanguage));
            ViewBag.ItemTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("itemtype", this.CurrentLanguage));
            ViewBag.ItemCategorys = JsonConvert.SerializeObject(new Combos().GetAllItemCategorys(this.CompanyId, this.CurrentLanguage));
            ViewBag.Units = JsonConvert.SerializeObject(new Combos().GetAllUnits(this.CompanyId, this.CurrentLanguage));
            return PartialView("~/Areas/Sales/Views/Item/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tItems item)
        {
            if (item.ItemId == 0) item.CreatedBy = this.UserId;
            else item.ModifiedBy = this.UserId;
            item.CompanyId = this.CompanyId;

            Item itemBLL = new Item();
            QueryResult queryResult = itemBLL.Save(item);

            if (item.UploadedImage != "" && item.UploadedImage != null)
            {
                string itemId = (queryResult.RecordId + "").Length < 10 ? ("0000000000"+ queryResult.RecordId).Right(10) : queryResult.RecordId + "";
                string originPath = Server.MapPath("~/UserFiles") + "/" + item.UploadedImage;
                string fileName = "Item_" + queryResult.RecordId +"_"+Common.Settings.GetUniqueRandomNumber()+ "." + item.UploadedImage.Split('.')[1];
                string destinationPath = Server.MapPath("~/CompanyFiles") + "/" + this.CompanyId+ "/Items";
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                destinationPath += "/" + fileName;
                FileInfo file = new FileInfo(originPath);
                file.CopyTo(destinationPath, true);
                item.ItemImage = "/CompanyFiles/" + this.CompanyId + "/Items/" + fileName;

                itemBLL.SaveImage(queryResult.RecordId,item.ItemImage, this.UserId);
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            tItems item = (tItems)new Item().GetDataById(id).OtherData;
            ViewData.Model = item;
            ViewBag.InventoryTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("inventoryType", this.CurrentLanguage));
            ViewBag.ItemTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("itemtype", this.CurrentLanguage));
            ViewBag.ItemCategorys = JsonConvert.SerializeObject(new Combos().GetAllItemCategorys(this.CompanyId, this.CurrentLanguage));
            ViewBag.Units = JsonConvert.SerializeObject(new Combos().GetAllUnits(this.CompanyId, this.CurrentLanguage));
            return PartialView("~/Areas/Sales/Views/Item/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new Item().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id,bool status)
        {
            QueryResult queryResult = new Item().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult OpeningStock()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "OpeningStock").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.Items = JsonConvert.SerializeObject(new BLL.Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.OpeningStocks = new OpeningStock().GetItemOpeningStock(this.CompanyId,this.CurrentLanguage).OtherData;
            return PartialView("~/Areas/Sales/Views/OpeningStock/OpeningStock.cshtml");
        }

        public string SaveItemOpeningStock(List<tItemsOpeningStock> openingStocks)
        {
            foreach (tItemsOpeningStock openingStock in openingStocks)
            {
                openingStock.CompanyId = this.CompanyId;
                openingStock.UserId = this.UserId;
            }
            QueryResult queryResult = new OpeningStock().SaveItemOpeningStock(openingStocks);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportItemsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Items_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Sales.Item().GetItems(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Items", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Items",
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
            oPDFColumn.Width = 205;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.ItemName;
            oPDFColumn.DataField = "ItemName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Unit;
            oPDFColumn.DataField = "Unit";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Price;
            oPDFColumn.DataField = "Price";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Discount;
            oPDFColumn.DataField = "Discount";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.InventoryType;
            oPDFColumn.DataField = "InventoryType";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.ItemType;
            oPDFColumn.DataField = "ItemType";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.ItemCategory;
            oPDFColumn.DataField = "ItemCategory";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.IsActive;
            oPDFColumn.DataField = "IsActive";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportOpeningStocksToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Items_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = (DataSet) new BLL.Sales.OpeningStock().GetItemOpeningStock(this.CompanyId, this.CurrentLanguage).OtherData1;
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_OpeningStock(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "OpeningStocks", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Opening Stocks",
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

        public List<TableRow> GetTableRows_OpeningStock(DataTable oDt)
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
            oPDFColumn.Width = 245;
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
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Quantity;
            oPDFColumn.DataField = "Quantity";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Price;
            oPDFColumn.DataField = "Price";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Sales.Total;
            oPDFColumn.DataField = "Total";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportItemsToEXCEL()
        {
            Random random = new Random();
            string fileName = "Item_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Sales.Item().GetItems(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.ItemName, "ItemName", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Unit, "Unit", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Price, "Price", 10, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Discount, "Discount", 10, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.InventoryType, "InventoryType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.ItemType, "ItemType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.ItemCategory, "ItemCategory", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Item List", "");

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

        public string ExportOpeningStocksToEXCEL()
        {
            Random random = new Random();
            string fileName = "OpeningStock_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                DataSet  oDs = (DataSet)new BLL.Sales.OpeningStock().GetItemOpeningStock(this.CompanyId, this.CurrentLanguage).OtherData1;
                oDt = oDs.Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Item, "ItemName", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Quantity, "Quantity", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Price, "Price", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Sales.Total, "Total", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Opening Stock List", "");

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