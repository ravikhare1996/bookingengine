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
    public class RoomDetailController : BaseController
    {
        public ActionResult RoomDetail()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "RoomDetail").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tRoomDetails();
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
            ViewBag.RoomAmenites = new BLL.Combos().GetAllRoomAmentiy(this.CompanyId, this.CurrentLanguage);
            ViewData.Model = new tRoomDetails();
            ViewBag.JSONAttachments = "[]";
            return PartialView("~/Areas/Portal/Views/RoomDetail/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tRoomDetails roomDetail)
        {
            roomDetail.UserId = this.UserId;
            roomDetail.CompanyId = this.CompanyId;
            roomDetail.Attachments = JsonConvert.DeserializeObject<List<BOL.Admin.tAttachments>>(roomDetail.JSONAttachments);
            RoomDetail roomDetailBLL = new RoomDetail();
            QueryResult queryResult = roomDetailBLL.Save(roomDetail);
            foreach (BOL.Admin.tAttachments attachment in roomDetail.Attachments.Where(q => q.New))
            {
                FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), attachment.FilePath));
                string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "Rooms");
                string fileName = "Attachment_" + queryResult.RecordId + "_" + Common.Settings.GetUniqueRandomNumber() + "." + attachment.FilePath.Split('.')[1];
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                ofile.MoveTo(Path.Combine(destinationPath, fileName));
                attachment.FilePath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "Rooms", fileName).Replace("~", "");
            }

            if (roomDetail.Attachments.Count > 0)
            {
                new RoomDetail().SaveAttachments(roomDetail.Attachments, queryResult.RecordId, this.UserId);
            }
            //if (queryResult.ErrorNo == 0 && roomDetail.RoomImageChanged)
            //{
            //    FileInfo file = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), roomDetail.RoomImage));
            //    string fileName = queryResult.RecordId+ ""+ file.Extension;
            //    string directoryPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "RoomDetails");
            //    if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
            //    var path = Path.Combine(directoryPath, fileName);
            //    file.CopyTo(path, true);
            //    roomDetailBLL.Update(queryResult.RecordId, fileName);
            //}
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetAllHotels(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllRoomTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomAmenites = new BLL.Combos().GetAllRoomAmentiy(this.CompanyId, this.CurrentLanguage);
            tRoomDetails roomDetail = (tRoomDetails)new RoomDetail().GetDataById(id).OtherData;
            ViewData.Model = roomDetail;
            roomDetail.JSONAttachments = JsonConvert.SerializeObject(roomDetail.Attachments);
            ViewBag.JSONAttachments = roomDetail.JSONAttachments;
            return PartialView("~/Areas/Portal/Views/RoomDetail/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new RoomDetail().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new RoomDetail().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportRoomDetailsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "RoomDetails_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Portal.RoomDetail().GetRoomDetails(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "RoomDetails", PDFGenerator.PageFormat.Potrait, logoPath,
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
            oPDFColumn.Width = 180;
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
            oPDFColumn.Width = 125;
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
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RoomPrice;
            oPDFColumn.DataField = "RoomPrice";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.RoomTax;
            oPDFColumn.DataField = "RoomTax";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.SmokingPreference;
            oPDFColumn.DataField = "SmokingPreference";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportRoomDetailsToEXCEL()
        {
            Random random = new Random();
            string fileName = "RoomDetail_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Portal.RoomDetail().GetRoomDetails(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.HotelName, "HotelName", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomType, "RoomType", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomPrice, "RoomPrice", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.RoomTax, "RoomTax", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.SmokingPreference, "SmokingPreference", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Room Detail List", "");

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
        public string UploadImage()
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
                        fileName = this.CompanyId + "_RoomDetails_"+Common.Settings.GetUniqueRandomNumber() + "." + fileName.Split('.')[1];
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