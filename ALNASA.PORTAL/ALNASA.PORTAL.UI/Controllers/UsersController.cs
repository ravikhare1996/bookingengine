using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Models;
using Newtonsoft.Json;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.Finance;
using System.Threading;

using ALNASA.PORTAL.Common;
using System.Data;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class UsersController : BaseController
    {
        public ActionResult Users()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "Users").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewBag.Module = "Company";
            ViewData.Model = new tUsers();
            return View();
        }

        public ActionResult AgentUsers()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "AgentUsers").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewBag.Module = "Agent";
            ViewData.Model = new tUsers();
            return PartialView("~/Views/Users/Users.cshtml");
        }

        public ActionResult SupplierUsers()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "SupplierUsers").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.UserId = this.UserId;
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewBag.Module = "Supplier";
            ViewData.Model = new tUsers();
            return PartialView("~/Views/Users/Users.cshtml");
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add(int id)
        {
            string module = "";
            if (id == 1) module = "Company";
            if (id == 2) module = "Agent";
            if (id == 3) module = "Supplier";
            List<ComboData> lstUserTypes = new List<ComboData>();
            lstUserTypes.Add(new ComboData() { id = "General", text = "General" });
            lstUserTypes.Add(new ComboData() { id = "Employee", text = "Employee" });
            lstUserTypes.Add(new ComboData() { id = "Agent", text = "Agent" });
            lstUserTypes.Add(new ComboData() { id = "Housekeeper", text = "Housekeeper" });
            lstUserTypes.Add(new ComboData() { id = "Transport Company", text = "Transport Company" });
            lstUserTypes.Add(new ComboData() { id = "Driver", text = "Driver" });
            ViewBag.UserTypes = JsonConvert.SerializeObject(lstUserTypes);
            ViewBag.UserRoles = JsonConvert.SerializeObject(new Combos().GetUserRoles(this.CompanyId, module));
            ViewBag.Agents = JsonConvert.SerializeObject(new Combos().GetAllCustomers(this.CompanyId,this.CurrentLanguage));
            ViewBag.Employees = JsonConvert.SerializeObject(new Combos().GetAllEmployees(this.CompanyId, this.CurrentLanguage));
            ViewBag.Housekeepers = JsonConvert.SerializeObject(new Combos().GetAllHousekeepers(this.CompanyId, this.CurrentLanguage));
            ViewBag.TransportCompanys = JsonConvert.SerializeObject(new BLL.Combos().GetAllTransportCompanys(this.CompanyId, this.CurrentLanguage));
            ViewBag.Drivers = JsonConvert.SerializeObject(new BLL.Combos().GetAllDrivers(this.CompanyId,0, this.CurrentLanguage));
            tUsers user = new tUsers();
            user.Module = module;
            ViewData.Model = user;
            return PartialView("~/Views/Users/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tUsers user)
        {
            User users = new User();
            user.CompanyId = this.CompanyId;
            user.Password = WebConfigurationManager.AppSettings["DefaultPassword"].ToString();
            QueryResult queryResult = users.Save(user);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            tUsers user = (tUsers)new User().GetDataById(id).OtherData;
            List<ComboData> lstUserTypes = new List<ComboData>();
            lstUserTypes.Add(new ComboData() { id = "General", text = "General" });
            lstUserTypes.Add(new ComboData() { id = "Employee", text = "Employee" });
            lstUserTypes.Add(new ComboData() { id = "Agent", text = "Agent" });
            lstUserTypes.Add(new ComboData() { id = "Housekeeper", text = "Housekeeper" });
            lstUserTypes.Add(new ComboData() { id = "Transport Company", text = "Transport Company" });
            lstUserTypes.Add(new ComboData() { id = "Driver", text = "Driver" });
            ViewBag.UserTypes = JsonConvert.SerializeObject(lstUserTypes);
            ViewBag.UserRoles = JsonConvert.SerializeObject(new Combos().GetUserRoles(this.CompanyId, user.Module));
            ViewBag.Agents = JsonConvert.SerializeObject(new Combos().GetAllCustomers(this.CompanyId, this.CurrentLanguage));
            ViewBag.Employees = JsonConvert.SerializeObject(new Combos().GetAllEmployees(this.CompanyId, this.CurrentLanguage));
            ViewBag.Housekeepers = JsonConvert.SerializeObject(new Combos().GetAllHousekeepers(this.CompanyId, this.CurrentLanguage));
            ViewBag.TransportCompanys = JsonConvert.SerializeObject(new BLL.Combos().GetAllTransportCompanys(this.CompanyId, this.CurrentLanguage));
            ViewBag.Drivers = JsonConvert.SerializeObject(new BLL.Combos().GetAllDrivers( this.CompanyId, 0, this.CurrentLanguage));
           
            ViewData.Model = user;
            return PartialView("~/Views/Users/AddEdit.cshtml");
        }

        [HttpPost]
        public string setUserStatus(int userId,int status)
        {
            bool isActive = true;
            if (status == 0) isActive=false;
            QueryResult queryResult = new User().SetUserStatus(userId, isActive);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string resetPassword(int userId,string userType)
        {
            
            string password = WebConfigurationManager.AppSettings["DefaultPassword"].ToString();
            QueryResult queryResult = new User().ResetPassword(userId, password);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult BusinessGroupUsers()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "BusinessGroupUsers").Single();
            ViewBag.Permissions = userPrivilege.Permissions;
            ViewBag.UserRoles = JsonConvert.SerializeObject(new Combos().GetUserRoles(this.CompanyId,"Company"));
            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tUsers();
            return PartialView("~/Views/BusinessGroupUsers/Users.cshtml");
        }

        [HttpPost]
        public string SetBusinessGroupUserStatus(int userId)
        {
            QueryResult queryResult = new User().SetBusinessGroupUserStatus(userId, this.CompanyId);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string SetBusinessGroupUserRole(int userId,int userRoleId)
        {
            QueryResult queryResult = new User().SetBusinessGroupUserRole(userId, this.CompanyId, userRoleId);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string ChangeTheme(int userId, string userTheme)
        {
            QueryResult queryResult = new User().ChangeTheme(userId,  userTheme);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportUsersToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "User_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tUsers_SellAll](" + this.CompanyId + "," + this.UserId + ",'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " UserName asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Users", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Users",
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
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels.UserName;
            oPDFColumn.DataField = "UserName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 150;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels.FullName;
            oPDFColumn.DataField = "FullName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels.UserRole;
            oPDFColumn.DataField = "UserRole";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 140;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels.Email;
            oPDFColumn.DataField = "Email";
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

        public string ExportUsersToEXCEL()
        {
            Random random = new Random();
            string fileName = "Users_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tUsers_SellAll](" + this.CompanyId + "," + this.UserId + ",'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " UserName asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.UserName, "UserName", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.FullName, "FullName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.UserRole, "UserRole", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Email, "Email", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Users List", "");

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