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
    public class HotelController : BaseController
    {
        public ActionResult Hotel()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "Hotel").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tHotels();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.Countries = JsonConvert.SerializeObject(new BLL.Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.Cities = JsonConvert.SerializeObject(new BLL.Combos().GetCities(0, this.CompanyId, this.CurrentLanguage));
            ViewBag.HotelTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotelTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.HotelAmenities = new BLL.Combos().GetAllHotelAmentiy(this.CompanyId, this.CurrentLanguage);
            List<ComboData> lstRatings = new List<ComboData>();
            lstRatings.Add(new ComboData() { id = "1", text = "1" });
            lstRatings.Add(new ComboData() { id = "2", text = "2" });
            lstRatings.Add(new ComboData() { id = "3", text = "3" });
            lstRatings.Add(new ComboData() { id = "4", text = "4" });
            lstRatings.Add(new ComboData() { id = "5", text = "5" });
            ViewBag.Ratings = JsonConvert.SerializeObject(lstRatings);
            ViewBag.Times = JsonConvert.SerializeObject(new BLL.Combos().GetAllTimes());
            var hotel = new tHotels();
            ViewBag.JSONAttachments = "[]";
            ViewData.Model = hotel;
            return PartialView("~/Areas/Portal/Views/Hotel/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tHotels hotel)
        {
            hotel.UserId = this.UserId;
            hotel.CompanyId = this.CompanyId;
            hotel.Attachments = JsonConvert.DeserializeObject<List<BOL.Admin.tAttachments>>(hotel.JSONAttachments);
            Hotel hotelBLL = new Hotel();
            QueryResult queryResult = hotelBLL.Save(hotel);

            foreach (BOL.Admin.tAttachments attachment in hotel.Attachments.Where(q => q.New))
            {
                FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), attachment.FilePath));
                string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "Hotels");
                string fileName = "Attachment_" + queryResult.RecordId + "_" + Common.Settings.GetUniqueRandomNumber() + "." + attachment.FilePath.Split('.')[1];
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                ofile.MoveTo(Path.Combine(destinationPath, fileName));
                attachment.FilePath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "Hotels", fileName).Replace("~", "");
            }

            if (hotel.Attachments.Count > 0)
            {
                new Hotel().SaveAttachments(hotel.Attachments, queryResult.RecordId, this.UserId);
            }

            //if (queryResult.ErrorNo == 0 )
            //{
            //    string thumbImage = "";
            //    string hotelImage = "";
            //    if (hotel.ThumbImageChanged)
            //    {
            //        FileInfo file = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), hotel.ThumbImage));
            //        thumbImage = queryResult.RecordId + "" + file.Extension;
            //        string directoryPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "ThumbImages");
            //        if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
            //        var path = Path.Combine(directoryPath, thumbImage);
            //        file.CopyTo(path,true);
            //    }
            //    else thumbImage = hotel.ThumbImage;
            //    if (hotel.HotelImageChanged)
            //    {
            //        FileInfo file = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), hotel.HotelImage));
            //        hotelImage = queryResult.RecordId + "" + file.Extension;
            //        string directoryPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "HotelImages");
            //        if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
            //        var path = Path.Combine(directoryPath, hotelImage);
            //        file.CopyTo(path,true);
            //    }
            //    else hotelImage = hotel.HotelImage;
            //    hotelBLL.Update(queryResult.RecordId, thumbImage, hotelImage);
            //}
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Countries = JsonConvert.SerializeObject(new BLL.Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.Cities = JsonConvert.SerializeObject(new BLL.Combos().GetCities(0, this.CompanyId, this.CurrentLanguage));
            ViewBag.HotelTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotelTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.HotelAmenities = new BLL.Combos().GetAllHotelAmentiy(this.CompanyId, this.CurrentLanguage);
            List<ComboData> lstRatings = new List<ComboData>();
            lstRatings.Add(new ComboData() { id = "1", text = "1" });
            lstRatings.Add(new ComboData() { id = "2", text = "2" });
            lstRatings.Add(new ComboData() { id = "3", text = "3" });
            lstRatings.Add(new ComboData() { id = "4", text = "4" });
            lstRatings.Add(new ComboData() { id = "5", text = "5" });
            ViewBag.Ratings = JsonConvert.SerializeObject(lstRatings);
            ViewBag.Times = JsonConvert.SerializeObject(new BLL.Combos().GetAllTimes());
            ViewData.Model = new tHotels();
            tHotels hotel = (tHotels)new Hotel().GetDataById(id).OtherData;
            ViewData.Model = hotel;
            hotel.JSONAttachments = JsonConvert.SerializeObject(hotel.Attachments);
            ViewBag.JSONAttachments = hotel.JSONAttachments;
            return PartialView("~/Areas/Portal/Views/Hotel/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new Hotel().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new Hotel().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportHotelsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Hotels_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.Hotel().GetHotels(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Hotels", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Hotels",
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
            oPDFColumn.Width = 155;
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
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.HotelType;
            oPDFColumn.DataField = "HotelType";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Country;
            oPDFColumn.DataField = "CountryName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.City;
            oPDFColumn.DataField = "CityName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.CheckInTime;
            oPDFColumn.DataField = "CheckInTime";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.CheckOutTime;
            oPDFColumn.DataField = "CheckOutTime";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.MinimumStay;
            oPDFColumn.DataField = "MinimumStay";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.MaximumStay;
            oPDFColumn.DataField = "MaximumStay";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 55;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.StarRating;
            oPDFColumn.DataField = "StarRating";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportHotelsToEXCEL()
        {
            Random random = new Random();
            string fileName = "Hotel_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.Hotel().GetHotels(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelName, "HotelName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelType, "HotelType", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.Country, "CountryName", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.City, "CityName", 15, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.CheckInTime, "CheckInTime", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.CheckOutTime, "CheckOutTime", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.MinimumStay, "MinimumStay", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.MaximumStay, "MaximumStay", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.StarRating, "StarRating", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Hotel List", "");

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


        [HttpPost]
        public string UploadThumbImage()
        {
            if (Session["UserId"] == null)
                return "0";
            var fileName = "";
            QueryResult queryResult = new QueryResult();
            try
            {
                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        var stream = fileContent.InputStream;
                        fileName = Path.GetFileName(fileContent.FileName);
                        fileName = this.CompanyId + "_ThumbImage_" + Common.Settings.GetUniqueRandomNumber() + "." + fileName.Split('.')[1];
                        var path = Path.Combine(Server.MapPath("~/UserFiles"), fileName);
                        using (var fileStream = System.IO.File.Create(path))
                        {
                            stream.CopyTo(fileStream);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Response.StatusCode = (int)HttpStatusCode.BadRequest;
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                return JsonConvert.SerializeObject(queryResult);
            }
            queryResult.ErrorNo = 0;
            queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }


        [HttpPost]
        public string UploadHotelImage()
        {
            if (Session["UserId"] == null)
                return "0";
            var fileName = "";
            QueryResult queryResult = new QueryResult();
            try
            {
                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        var stream = fileContent.InputStream;
                        fileName = Path.GetFileName(fileContent.FileName);
                        fileName = this.CompanyId + "_HotelImage_" + Common.Settings.GetUniqueRandomNumber() + "." + fileName.Split('.')[1];
                        var path = Path.Combine(Server.MapPath("~/UserFiles"), fileName);
                        using (var fileStream = System.IO.File.Create(path))
                        {
                            stream.CopyTo(fileStream);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Response.StatusCode = (int)HttpStatusCode.BadRequest;
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                return JsonConvert.SerializeObject(queryResult);
            }
            queryResult.ErrorNo = 0;
            queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }
    }
}