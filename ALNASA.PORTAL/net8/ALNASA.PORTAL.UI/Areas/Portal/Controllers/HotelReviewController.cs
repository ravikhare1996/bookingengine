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
    public class HotelReviewController : BaseController
    {
        public ActionResult HotelReview()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "HotelReview").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tHotelReviews();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            List<ComboData> lstRatings = new List<ComboData>();
            lstRatings.Add(new ComboData() { id = "1", text = "1" });
            lstRatings.Add(new ComboData() { id = "2", text = "2" });
            lstRatings.Add(new ComboData() { id = "3", text = "3" });
            lstRatings.Add(new ComboData() { id = "4", text = "4" });
            lstRatings.Add(new ComboData() { id = "5", text = "5" });
            ViewBag.ReviewRatings = JsonConvert.SerializeObject(lstRatings);
            ViewData.Model = new tHotelReviews();
            return PartialView("~/Areas/Portal/Views/HotelReview/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tHotelReviews route)
        {
            route.UserId = this.UserId;
            route.CompanyId = this.CompanyId;
            HotelReview routeBLL = new HotelReview();
            QueryResult queryResult = routeBLL.Save(route);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            List<ComboData> lstRatings = new List<ComboData>();
            lstRatings.Add(new ComboData() { id = "1", text = "1" });
            lstRatings.Add(new ComboData() { id = "2", text = "2" });
            lstRatings.Add(new ComboData() { id = "3", text = "3" });
            lstRatings.Add(new ComboData() { id = "4", text = "4" });
            lstRatings.Add(new ComboData() { id = "5", text = "5" });
            ViewBag.ReviewRatings = JsonConvert.SerializeObject(lstRatings);

            tHotelReviews route = (tHotelReviews)new HotelReview().GetDataById(id).OtherData;
            ViewData.Model = route;
            return PartialView("~/Areas/Portal/Views/HotelReview/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new HotelReview().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new HotelReview().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportHotelReviewsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "HotelReviews_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.HotelReview().GetHotelReviews(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "HotelReviews", PDFGenerator.PageFormat.Potrait, logoPath,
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
            oPDFColumn.Value = BOL.Resources.Labels_Portal.UserName;
            oPDFColumn.DataField = "UserName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.PostedDate;
            oPDFColumn.DataField = "PostedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 135;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.ReviewTitle;
            oPDFColumn.DataField = "ReviewTitle";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.ReviewRating;
            oPDFColumn.DataField = "ReviewRating";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportHotelReviewsToEXCEL()
        {
            Random random = new Random();
            string fileName = "HotelReview_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.HotelReview().GetHotelReviews(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelName, "HotelName", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.UserName, "UserName", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.PostedDate, "PostedDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.ReviewTitle, "ReviewTitle", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.ReviewRating, "ReviewRating", 15, ExcelColumn.TextAlignment.Center);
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