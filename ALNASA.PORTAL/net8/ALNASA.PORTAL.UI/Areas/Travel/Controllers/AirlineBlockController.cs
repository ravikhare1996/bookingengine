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
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Travel;
using System.Threading;
using System.Data;
using ALNASA.PORTAL.Common;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Travel.Controllers
{
    [Area("Travel")]
    public class AirlineBlockController : BaseController
    {
        public ActionResult AirlineBlock()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "AirlineBlock").Single();
            ViewBag.Permissions = "1111111110";// userPrivilege.Permissions;

            ViewBag.UserType = this.UserType;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tAirlineBlocks();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            var AirlineBlock = new tAirlineBlocks(); ;

            ViewBag.Suppliers = JsonConvert.SerializeObject(new Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Agents = JsonConvert.SerializeObject(new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new Combos().GetAllLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.Airlines = JsonConvert.SerializeObject(new Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage));

            ViewData.Model = AirlineBlock;
            return PartialView("~/Areas/Travel/Views/AirlineBlock/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tAirlineBlocks AirlineBlock)
        {
            AirlineBlock.CreatedBy = this.UserId;
            AirlineBlock.CompanyId = this.CompanyId;
            AirlineBlock routeBLL = new AirlineBlock();
            QueryResult queryResult = routeBLL.Save(AirlineBlock);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Suppliers = JsonConvert.SerializeObject(new Combos().GetAllSuppliers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Agents = JsonConvert.SerializeObject(new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Locations = JsonConvert.SerializeObject(new Combos().GetAllLocations(this.CompanyId, this.CurrentLanguage));
            ViewBag.Airlines = JsonConvert.SerializeObject(new Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage));

            tAirlineBlocks AirlineBlock = (tAirlineBlocks)new AirlineBlock().GetDataById(id).OtherData;
            ViewData.Model = AirlineBlock;
            return PartialView("~/Areas/Travel/Views/AirlineBlock/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new AirlineBlock().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportAirlineBlocksToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "AirlineBlocks_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Travel.AirlineBlock().GetAirlineBlocks(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "AirlineBlocks", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Airline Blocks List",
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
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.AirLine;
            oPDFColumn.DataField = "AirLine";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.Agent;
            oPDFColumn.DataField = "Agent";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.GoingDate;
            oPDFColumn.DataField = "GoingDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.ReturnDate;
            oPDFColumn.DataField = "ReturnDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Umrah.Sector;
            oPDFColumn.DataField = "Sector";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 35;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Seats;
            oPDFColumn.DataField = "Seats";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);


            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 60;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.PNRNo;
            oPDFColumn.DataField = "PNRNo";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);
            
            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 35;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Days;
            oPDFColumn.DataField = "Days";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.FirstTimeLimit;
            oPDFColumn.DataField = "FirstTimeLimit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "First EMD 25%";
            oPDFColumn.DataField = "FirstEMDAmount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.SecondTimeLimit;
            oPDFColumn.DataField = "SecondTimeLimit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "Second EMD 25%";
            oPDFColumn.DataField = "SecondEMDAmount";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 52;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.ThirdTimeLimit;
            oPDFColumn.DataField = "ThirdTimeLimit";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "Total Paid  50 %";
            oPDFColumn.DataField = "TotalPaid";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 45;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Travel.Fare;
            oPDFColumn.DataField = "Fare";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportAirlineBlocksToEXCEL()
        {
            Random random = new Random();
            string fileName = "AirlineBlock_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Travel.AirlineBlock().GetAirlineBlocks(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.AirLine, "AirLine", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.Agent, "Agent", 25, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.GoingDate, "GoingDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ReturnDate, "ReturnDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Umrah.Sector, "Sector", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Seats, "Seats", 10, ExcelColumn.TextAlignment.Center, "number");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.PNRNo, "PNRNo", 20, ExcelColumn.TextAlignment.Center, "string");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Days, "Days", 10, ExcelColumn.TextAlignment.Center, "number");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.FirstTimeLimit, "FirstTimeLimit", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("First EMD 25%", "FirstEMDAmount", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.SecondTimeLimit, "SecondTimeLimit", 20, ExcelColumn.TextAlignment.Center, "string");
                exportColumns.Add(column);
                column = new ExcelColumn("Secound EMD 25%", "SecondEMDAmount", 20, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.ThirdTimeLimit, "ThirdTimeLimit", 20, ExcelColumn.TextAlignment.Center, "string");
                exportColumns.Add(column);
                column = new ExcelColumn("Total Paid  50 %", "TotalPaid", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Travel.Fare, "Fare", 15, ExcelColumn.TextAlignment.Right, "decimal");
                exportColumns.Add(column);
                

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Airline Blocks List", "");

                //footer
                int rowNo = oDt.Rows.Count + 10;
                decimal _sumOfFirstEMD = 0;
                decimal _sumOfSecondEMD = 0;
                decimal _sumOfTotalPaid = 0;

                foreach (DataRow oDr in oDt.Rows)
                {
                    _sumOfFirstEMD += Convert.ToDecimal(oDr["FirstEMDAmount"]);
                    _sumOfSecondEMD += Convert.ToDecimal(oDr["SecondEMDAmount"]);
                    _sumOfTotalPaid += Convert.ToDecimal(oDr["TotalPaid"]);
                }
                List<FooterColumn> footerColumns = new List<FooterColumn>();
                FooterColumn footerColumn = new FooterColumn("Grand Total", 10, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfFirstEMD.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfSecondEMD.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn(_sumOfTotalPaid.ToString(), 1, "decimal", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                footerColumn = new FooterColumn("", 1, "string", FooterColumn.TextAlignment.Right, System.Drawing.Color.FromArgb(0, 64, 99, 128), System.Drawing.Color.FromArgb(0, 255, 255, 255));
                footerColumns.Add(footerColumn);
                ExcelFile.GenerateFooter(rowNo, FilePath, footerColumns);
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