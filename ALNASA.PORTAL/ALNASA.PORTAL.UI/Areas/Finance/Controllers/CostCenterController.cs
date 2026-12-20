using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Controllers;
using ALNASA.PORTAL.BOL;using ALNASA.PORTAL.BOL.Admin;using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;using ALNASA.PORTAL.BLL.Admin;using ALNASA.PORTAL.BLL.Finance;
using Newtonsoft.Json;
using System.Data;
using ALNASA.PORTAL.Common;
using System.Reflection;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class CostCenterController : BaseController
    {
        // GET: CostCenter
        public ActionResult CostCenter()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "CostCenter").Single();
            ViewBag.Permissions = userPrivilege.Permissions;
            ViewBag.CompanyChartLevel = this.ChartLevel;
            ViewBag.CompanyId =  this.CompanyId;
            ViewBag.TypeId = 0;
            List<CostCenterTree> CostCentersData = new CostCenterGroup().GetCostCenters(ViewBag.CompanyId);
            ViewBag.CostCentersData = CostCentersData;
            return View();
        }


        public string SaveGroup(string companyId, string parentId,string chartId, string sCostCenterName)
        {
            tCostCenterGroups ccGroup = new tCostCenterGroups();
            ccGroup.CCGroupId = Convert.ToInt32(chartId);
            ccGroup.CompanyID = Convert.ToInt32(companyId);
            ccGroup.CCGroupName = sCostCenterName;
            ccGroup.ParentID = Convert.ToInt32(parentId);
            if (ccGroup.CCGroupId == 0) ccGroup.CreatedBy = this.UserId;
            else ccGroup.ModifiedBy = this.UserId;
            return JsonConvert.SerializeObject(new CostCenterGroup().SaveGroup(ccGroup)); 
        }

        [HttpPost]
        public string DeleteGroup(int id)
        {
            QueryResult queryResult = new CostCenterGroup().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string SaveCostCenter(int parentId, int CostCenterId, string sCostCenterName)
        {
            tDivisions division = new tDivisions();
            division.DIVDivisionName = sCostCenterName;
            division.DivisionId = CostCenterId;
            division.CCGroupId = parentId;
            division.CompanyId = this.CompanyId;
            if (division.DivisionId == 0) division.CreatedBy = this.UserId;
            else division.ModifiedBy = this.UserId;
            QueryResult queryResult = new Division().Save(division);
            if (queryResult.RecordId != 0) queryResult.RecordId = queryResult.RecordId + ALNASA.PORTAL.Common.Settings.contantNumber;
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string DeleteCostCenter(int id)
        {
            QueryResult queryResult = new Division().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportCostCenterToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Charts_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                List<BOL.Finance.CostCenterTree> costCenters = new CostCenterGroup().GetCostCenters(this.CompanyId);
                DataTable oDt = ToDataTable(costCenters);
                oDt.Columns.Add(new DataColumn("TypeName"));
                int counter = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    counter += 1;
                    oDr["ID"] = counter;
                    if (oDr["Type"].ToString() == "1") { oDr["TypeName"] = "Group"; }
                    else { oDr["TypeName"] = "Cost Center"; }
                }
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDt);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Cost Center", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Cost Centers",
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
            oPDFColumn.DataField = "ID";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Type;
            oPDFColumn.DataField = "TypeName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_Finance.Name;
            oPDFColumn.DataField = "Name";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        public string ExportCostCentersToEXCEL()
        {
            Random random = new Random();
            string fileName = "CostCenter_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                List<BOL.Finance.CostCenterTree> costCenters = new CostCenterGroup().GetCostCenters(this.CompanyId);
                oDt = ToDataTable(costCenters);
                oDt.Columns.Add(new DataColumn("TypeName"));
                int counter = 0;
                foreach (DataRow oDr in oDt.Rows)
                {
                    counter += 1;
                    oDr["ID"] = counter;
                    if (oDr["Type"].ToString() == "1") { oDr["TypeName"] = "Group"; }
                    else { oDr["TypeName"] = "Cost Center"; }
                }
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "ID", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Type, "TypeName", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_Finance.Name, "Name", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Cost Center List", "");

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