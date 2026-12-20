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
using ALNASA.PORTAL.BOL.Portal;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Portal;
using System.Threading;
using System.Data;
using ALNASA.PORTAL.Common;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Portal.Controllers
{
    [Area("Portal")]
    public class RoomMarkUpController : BaseController
    {
        public ActionResult RoomMarkUp()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "RoomMarkUp").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tRoomMarkUps();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomTypes(this.CompanyId, this.CurrentLanguage));
            List<ComboData> lstMarkTypes = new List<ComboData>();
            lstMarkTypes.Add(new ComboData() { id="1",text="Percentage"});
            lstMarkTypes.Add(new ComboData() { id = "2", text = "Value" });
            ViewBag.MarkTypes = JsonConvert.SerializeObject(lstMarkTypes);
            ViewData.Model = new tRoomMarkUps();
            return PartialView("~/Areas/Portal/Views/RoomMarkUp/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tRoomMarkUps route)
        {
            route.UserId = this.UserId;
            route.CompanyId = this.CompanyId;
            RoomMarkUp routeBLL = new RoomMarkUp();
            QueryResult queryResult = routeBLL.Save(route);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomTypes(this.CompanyId, this.CurrentLanguage));
            List<ComboData> lstMarkTypes = new List<ComboData>();
            lstMarkTypes.Add(new ComboData() { id = "1", text = "Percentage" });
            lstMarkTypes.Add(new ComboData() { id = "2", text = "Value" });
            ViewBag.MarkTypes = JsonConvert.SerializeObject(lstMarkTypes);
            tRoomMarkUps route = (tRoomMarkUps)new RoomMarkUp().GetDataById(id).OtherData;
            ViewData.Model = route;
            return PartialView("~/Areas/Portal/Views/RoomMarkUp/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new RoomMarkUp().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new RoomMarkUp().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportRoomMarkUpsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "RoomMarkUps_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.RoomMarkUp().GetRoomMarkUps(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "RoomMarkUps", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Room Types",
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
            oPDFColumn.Width = 160;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.HotelName;
            oPDFColumn.DataField = "HotelName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RoomType;
            oPDFColumn.DataField = "RoomType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.MarkUpType;
            oPDFColumn.DataField = "MarkUpType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 90;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RoomPrice;
            oPDFColumn.DataField = "RoomPrice";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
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

        public string ExportRoomMarkUpsToEXCEL()
        {
            Random random = new Random();
            string fileName = "RoomMarkUp_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.RoomMarkUp().GetRoomMarkUps(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelName, "HotelName", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomType, "RoomType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.MarkUpType, "MarkUpType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomPrice, "RoomPrice", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Room Type List", "");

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