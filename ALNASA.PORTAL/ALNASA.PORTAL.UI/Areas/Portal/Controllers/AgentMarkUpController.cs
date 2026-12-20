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
using System.IO;
using System.Threading;
using System.Data;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Portal.Controllers
{
    [Area("Portal")]
    public class AgentMarkUpController : BaseController
    {
        public ActionResult AgentFlightMarkUp()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "AgentFlightMarkUp").Single();
            ViewBag.Permissions = "111111111111111";// userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tAgentFlightMarkUps();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            // ViewBag.Companies = JsonConvert.SerializeObject(new Combos().GetCompanies());
            var flightMarkUp = new tAgentFlightMarkUps();
            flightMarkUp.AgentId = Convert.ToInt32( this.ReferenceId);
            ViewData.Model = flightMarkUp;
            List<ComboData> lstAgents = new Combos().GetAllAgents(this.CompanyId, this.CurrentLanguage);
            lstAgents.Insert(0, new ComboData { id = "0", text = "All" });
            ViewBag.Agents = JsonConvert.SerializeObject(lstAgents);
            List<ComboData> lstAirlines = new Combos().GetAllAirLines(this.CompanyId, this.CurrentLanguage);
            lstAirlines.Insert(0, new ComboData { id = "0", text = "All" });
            ViewBag.AirLines = JsonConvert.SerializeObject(lstAirlines);
            List<ComboData> lstB2CUsers = new List<ComboData>();
            lstB2CUsers.Insert(0, new ComboData { id = "0", text = "All" });
            ViewBag.B2CUsers = JsonConvert.SerializeObject(lstB2CUsers);
            ViewBag.MarkUpTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("MarkUpType", this.CurrentLanguage));

            List<ComboData> lstUserTypes = new List<ComboData>();
            lstUserTypes.Add(new ComboData() { id = "1", text = "Agents" });
            lstUserTypes.Add(new ComboData() { id = "2", text = "B2C Users" });
            ViewBag.UserTypes = JsonConvert.SerializeObject(lstUserTypes);
            return PartialView("~/Areas/Portal/Views/AgentMarkUp/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveFlightMarkUp(tAgentFlightMarkUps agent)
        {
            agent.CreatedBy = this.UserId;
            agent.CompanyId = this.CompanyId;
            AgentMarkUp flightMarkUpBLL = new AgentMarkUp();
            QueryResult queryResult = flightMarkUpBLL.SaveFlightMarKUp(agent);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string Delete(int id)
        {
            QueryResult queryResult = new AgentMarkUp().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string UpdateFlightMarkUp(int id,decimal markUpValue)
        {
            QueryResult queryResult = new AgentMarkUp().UpdateFlightMarKUp(id, markUpValue,this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportAgentFlightMarkUpsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "AgentFlightMarkUps_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataTable oDt = new DataTable();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "'";

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_tAgentFlightMarkUps_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "AgentFlightMarkUps", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "AgentFlightMarkUps",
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
            oPDFColumn.Value = BOL.Resources.Labels_Portal.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 65;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Date;
            oPDFColumn.DataField = "CreatedDate";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 210;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.AgentName;
            oPDFColumn.DataField = "AgentName";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.Airline;
            oPDFColumn.DataField = "Airline";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 80;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.MarkUpType;
            oPDFColumn.DataField = "MarkUpTypeText";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Portal.MarkUpValue;
            oPDFColumn.DataField = "MarkUpValue";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportAgentFlightMarkUpsToEXCEL()
        {
            Random random = new Random();
            string fileName = "AgentFlightMarkUp_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                string query = this.CompanyId + ",'" + this.CurrentLanguage + "'";

                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Portal].[Fn_tAgentFlightMarkUps_SellAll](" + query + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SlNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Portal.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.Date, "CreatedDate", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.AgentName, "AgentName", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.Airline, "Airline", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.MarkUpType, "MarkUpTypeText", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Portal.MarkUpValue, "MarkUpValue", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "AgentFlightMarkUp List", "");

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

        public ActionResult AgentHotelMarkUp()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "AgentFlightMarkUp").Single();
            ViewBag.Permissions = "111111111111111";// userPrivilege.Permissions;

            // ViewBag.Companies = JsonConvert.SerializeObject(new Combos().GetCompanies());
            var flightMarkUp = new tAgentFlightMarkUps();
            flightMarkUp.AgentId = Convert.ToInt32(this.ReferenceId);
            ViewData.Model = flightMarkUp;
         
            ViewBag.MarkUpTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("MarkUpType", this.CurrentLanguage));

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            QueryResult queryResult = new BLL.Portal.AgentMarkUp().GetHotelMarkUpById(Convert.ToInt32(this.ReferenceId));
            var hotelMarkUp = new BOL.Portal.tAgentHotelMarkUps();
            hotelMarkUp.AgentId = Convert.ToInt32(this.ReferenceId);
            if (queryResult.ErrorNo == 0)
            {
                hotelMarkUp =(BOL.Portal.tAgentHotelMarkUps) queryResult.OtherData;
            }
            ViewData.Model = hotelMarkUp;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveHotelMarkUp(tAgentHotelMarkUps agent)
        {
            agent.CreatedBy = this.UserId;
            AgentMarkUp flightMarkUpBLL = new AgentMarkUp();
            QueryResult queryResult = flightMarkUpBLL.SaveHotelMarkUp(agent);
            return JsonConvert.SerializeObject(queryResult);
        }
    }
}