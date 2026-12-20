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
    public class RoomAmenityController : BaseController
    {
        public ActionResult RoomAmenity()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "RoomAmenity").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tRoomAmenitys();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.RoomViews = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomViews(this.CompanyId, this.CurrentLanguage));
            ViewData.Model = new tRoomAmenitys();
            return PartialView("~/Areas/Portal/Views/RoomAmenity/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tRoomAmenitys route)
        {
            route.UserId = this.UserId;
            route.CompanyId = this.CompanyId;
            RoomAmenity routeBLL = new RoomAmenity();
            QueryResult queryResult = routeBLL.Save(route);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.RoomViews = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomViews(this.CompanyId, this.CurrentLanguage));
            tRoomAmenitys route = (tRoomAmenitys)new RoomAmenity().GetDataById(id).OtherData;
            ViewData.Model = route;
            return PartialView("~/Areas/Portal/Views/RoomAmenity/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new RoomAmenity().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new RoomAmenity().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportRoomAmenitysToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "RoomAmenitys_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.RoomAmenity().GetRoomAmenitys(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "RoomAmenitys", PDFGenerator.PageFormat.Potrait, logoPath,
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
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RoomAmenity;
            oPDFColumn.DataField = "RoomAmenity";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 290;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.Description;
            oPDFColumn.DataField = "Description";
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

        public string ExportRoomAmenitysToEXCEL()
        {
            Random random = new Random();
            string fileName = "RoomAmenity_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.RoomAmenity().GetRoomAmenitys(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomAmenity, "RoomAmenity", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.Description, "Description", 50, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Room Amenities List", "");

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