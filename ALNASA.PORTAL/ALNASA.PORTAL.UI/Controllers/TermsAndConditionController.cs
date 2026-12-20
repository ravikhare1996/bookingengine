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
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using System.Threading;
using System.Data;
using ALNASA.PORTAL.Common;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Admin.Controllers
{
    public class TermsAndConditionController : BaseController
    {
        public ActionResult TermsAndCondition()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "TermsAndCondition").Single();
            ViewBag.Permissions = "11111111";// userPrivilege.Permissions;

            ViewBag.UserType = this.UserType;
            if (this.UserType == "Agent")
                ViewBag.AgentId = Convert.ToInt32(this.ReferenceId);
            else
                ViewBag.AgentId = 0;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tTermsAndConditions();

            var lstFor = new LookUps().GetSystemLookUpWithCodes("Terms&Conditions", this.CurrentLanguage);
            ViewBag.Fors = JsonConvert.SerializeObject(lstFor);
            ViewBag.ForId = lstFor[0].id;
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            var agentNote = new tTermsAndConditions(); ;
            ViewData.Model = agentNote;

            List<ComboData> lstTextBold = new List<ComboData>();
            lstTextBold.Add(new ComboData() { id = "2", text = "Normal" });
            lstTextBold.Add(new ComboData() { id = "1", text = "Bold" });
            ViewBag.TextBolds = JsonConvert.SerializeObject(lstTextBold);

            ViewBag.Fors = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("Terms&Conditions", this.CurrentLanguage));

            return PartialView("~/Views/TermsAndCondition/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tTermsAndConditions route)
        {
            route.UserId = this.UserId;
            route.CompanyId = this.CompanyId;
            TermsAndCondition routeBLL = new TermsAndCondition();
            QueryResult queryResult = routeBLL.Save(route);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            List<ComboData> lstTextBold = new List<ComboData>();
            lstTextBold.Add(new ComboData() { id = "2", text = "Normal" });
            lstTextBold.Add(new ComboData() { id = "1", text = "Bold" });
            ViewBag.TextBolds = JsonConvert.SerializeObject(lstTextBold);
            ViewBag.Fors = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("Terms&Conditions", this.CurrentLanguage));
            tTermsAndConditions route = (tTermsAndConditions)new TermsAndCondition().GetDataById(id).OtherData;
            ViewData.Model = route;
            return PartialView("~/Views/TermsAndCondition/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new TermsAndCondition().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ChangeStatus(int id, bool status)
        {
            QueryResult queryResult = new TermsAndCondition().ChangeStatus(id, status);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportTermsAndConditionsToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "TermsAndConditions_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                oDs = new BLL.Admin.TermsAndCondition().GetTermsAndConditions(this.CompanyId, this.CurrentLanguage);
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "TermsAndConditions", PDFGenerator.PageFormat.Potrait, logoPath,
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
            oPDFColumn.Width = 130;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Admin.TermsAndCondition;
            oPDFColumn.DataField = "TermsAndCondition";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Admin.TextBold;
            oPDFColumn.DataField = "TextBold";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Admin.SequenceNo;
            oPDFColumn.DataField = "SequenceNo";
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

        public string ExportTermsAndConditionsToEXCEL()
        {
            Random random = new Random();
            string fileName = "TermsAndCondition_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                oDt = new BLL.Admin.TermsAndCondition().GetTermsAndConditions(this.CompanyId, this.CurrentLanguage).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Admin.TermsAndCondition, "TermsAndCondition", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Admin.TextBold, "TextBold", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Admin.SequenceNo, "SequenceNo", 50, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Room Type List", "");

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