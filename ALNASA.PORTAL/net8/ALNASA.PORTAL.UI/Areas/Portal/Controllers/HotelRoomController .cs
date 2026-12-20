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
    public class HotelRoomController : BaseController
    {
        public ActionResult HotelRoom()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "HotelRoom").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tHotelRooms();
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
            ViewBag.RoomAvailabilityTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomAvailabilityTypes(this.CompanyId, this.CurrentLanguage));
            ViewData.Model = new tHotelRooms();
            return PartialView("~/Areas/Portal/Views/HotelRoom/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tHotelRooms route)
        {
            route.UserId = this.UserId;
            route.CompanyId = this.CompanyId;
            HotelRoom routeBLL = new HotelRoom();
            QueryResult queryResult = routeBLL.Save(route);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomAvailabilityTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomAvailabilityTypes(this.CompanyId, this.CurrentLanguage));

            tHotelRooms route = (tHotelRooms)new HotelRoom().GetDataById(id).OtherData;
            ViewData.Model = route;
            return PartialView("~/Areas/Portal/Views/HotelRoom/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new HotelRoom().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new HotelRoom().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportHotelRoomsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "HotelRooms_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.HotelRoom().GetHotelRooms(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "HotelRooms", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Room Amenities",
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
            oPDFColumn.Width = 150;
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
            oPDFColumn.Width = 100;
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
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.FromDate;
            oPDFColumn.DataField = "FromDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.ToDate;
            oPDFColumn.DataField = "ToDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.NoOfRooms;
            oPDFColumn.DataField = "NoOfRooms";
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

        public string ExportHotelRoomsToEXCEL()
        {
            Random random = new Random();
            string fileName = "HotelRoom_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.HotelRoom().GetHotelRooms(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelName, "HotelName", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.RoomType, "RoomType", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.FromDate, "FromDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.ToDate, "ToDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.NoOfRooms, "NoOfRooms", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Hotel Room List", "");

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