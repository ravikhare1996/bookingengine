using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.BOL;using ALNASA.PORTAL.BOL.Admin;using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;using ALNASA.PORTAL.BLL.Admin;using ALNASA.PORTAL.BLL.Finance;
using Newtonsoft.Json;
using ALNASA.PORTAL.Common;
using System.Data;
using System.IO;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class UserRoleController : BaseController
    {
        public ActionResult UserRole()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "UserRole").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Module = "Company";
            return View();
        }

        public ActionResult AgentUserRole()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "AgentUserRole").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Module = "Agent";
            return PartialView("~/Views/UserRole/UserRole.cshtml");
        }

        public ActionResult SupplierUserRole()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "SupplierUserRole").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Module = "Supplier";
            return PartialView("~/Views/UserRole/UserRole.cshtml");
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
            List<tMenuGroups> menuGroups = new UserRole().GetMenuGroup(this.CompanyId, module);
           
            List<tMenus> menus=new List<tMenus>();
            
            menus = new UserRole().GetMenus(this.CompanyId, module);
            List<tMenuGroups> newMenuGroups = new List<tMenuGroups>();
            foreach (tMenuGroups menuGroup in menuGroups)
            {
                if(menus.Where(q=>q.MenuGroup== menuGroup.ID).Count()>0)
                {
                    menuGroup.HasSubMenu = "no";
                    newMenuGroups.Add(menuGroup);
                }
                else
                {
                    foreach(tMenuGroups menuGroup1 in menuGroups.Where(q=>q.ParentGroup == menuGroup.ID))
                    {
                        if (menus.Where(q => q.MenuGroup == menuGroup1.ID).Count() > 0)
                        {
                            menuGroup.HasSubMenu = "yes";
                            newMenuGroups.Add(menuGroup);
                            break;
                        }
                    }
                }
            }
            ViewBag.MenuGroups = newMenuGroups;
            ViewBag.Menus = menus;
            List<tUserRoleDetails> userRoleDetails = new List<tUserRoleDetails>();
            foreach (tMenus menu in menus)
            {
                userRoleDetails.Add(new tUserRoleDetails() { MenuId = menu.MenuId, Permissions = "" });
            }
            ViewBag.MenuPrivileges = new UserRole().GetMenuPrivileges(this.CompanyId);
            ViewBag.Language = this.CurrentLanguage;
            tUserRoles userRole = new tUserRoles();
            userRole.Module = module;
            userRole.overAllPermissions = JsonConvert.SerializeObject(userRoleDetails);
            ViewData.Model = userRole;

            List<ComboData> lstDashboards = new List<ComboData>();
            lstDashboards.Add(new ComboData() { id= "Empty", text= "Empty" });
            lstDashboards.Add(new ComboData() { id = "AgentDashboard", text = "Agent Dashboard" });
            lstDashboards.Add(new ComboData() { id = "UmrahDashboard", text = "Umrah Dashboard" });
            lstDashboards.Add(new ComboData() { id = "HotelDashboard", text = "Hotel Dashboard" });
            lstDashboards.Add(new ComboData() { id = "TransportDashboard", text = "Transport Dashboard" });
            ViewBag.Dashboards =JsonConvert.SerializeObject(lstDashboards);
            return PartialView("~/Views/UserRole/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tUserRoles userRole)
        {
            if (userRole.UserRoleId == 0) userRole.CreatedBy = this.UserId;
            else userRole.ModifiedBy = this.UserId;
            userRole.CompanyId = this.CompanyId;
            userRole.UserRoleDetails = JsonConvert.DeserializeObject<List<tUserRoleDetails>>(userRole.overAllPermissions);
            QueryResult queryResult = new UserRole().Save(userRole);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            tUserRoles userRole = (tUserRoles)new UserRole().GetDataById(id).OtherData;
            List<tMenuGroups> menuGroups = new UserRole().GetMenuGroup(this.CompanyId,userRole.Module);
            var menus = new UserRole().GetMenus(this.CompanyId, userRole.Module);
            ViewBag.Menus = menus;

            List<tMenuGroups> newMenuGroups = new List<tMenuGroups>();
            foreach (tMenuGroups menuGroup in menuGroups)
            {
                if (menus.Where(q => q.MenuGroup == menuGroup.ID).Count() > 0)
                {
                    menuGroup.HasSubMenu = "no";
                    newMenuGroups.Add(menuGroup);
                }
                else
                {
                    foreach (tMenuGroups menuGroup1 in menuGroups.Where(q => q.ParentGroup == menuGroup.ID))
                    {
                        if (menus.Where(q => q.MenuGroup == menuGroup1.ID).Count() > 0)
                        {
                            menuGroup.HasSubMenu = "yes";
                            newMenuGroups.Add(menuGroup);
                            break;
                        }
                    }
                }
            }
            ViewBag.MenuGroups = newMenuGroups;
            ViewBag.MenuPrivileges = new UserRole().GetMenuPrivileges(this.CompanyId);
            ViewBag.Language = this.CurrentLanguage;

            List<ComboData> lstDashboards = new List<ComboData>();
            lstDashboards.Add(new ComboData() { id = "Empty", text = "Empty" });
            lstDashboards.Add(new ComboData() { id = "AgentDashboard", text = "Agent Dashboard" });
            lstDashboards.Add(new ComboData() { id = "UmrahDashboard", text = "Umrah Dashboard" });
            lstDashboards.Add(new ComboData() { id = "HotelDashboard", text = "Hotel Dashboard" });
            lstDashboards.Add(new ComboData() { id = "TransportDashboard", text = "Transport Dashboard" });
            ViewBag.Dashboards = JsonConvert.SerializeObject(lstDashboards);

            userRole.overAllPermissions = JsonConvert.SerializeObject(userRole.UserRoleDetails);
            ViewData.Model = userRole;
            return PartialView("~/Views/UserRole/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            QueryResult queryResult = new UserRole().Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportUserRoleToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "UserRole_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tUserRoles_SellAll](" + this.CompanyId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " UserRoleName asc";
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
                pdfGenerator.GeneratePDF(pdfPath, "User Role", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "User Role",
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
            oPDFColumn.Value = BOL.Resources.Labels.UserRoleName;
            oPDFColumn.DataField = "UserRoleName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 200;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels.Description;
            oPDFColumn.DataField = "Description";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportUserRolesToEXCEL()
        {
            Random random = new Random();
            string fileName = "UserRole_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                gridParram.FunctionDetails = "[Admin].[Fn_tUserRoles_SellAll](" + this.CompanyId + ")";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " UserRoleName asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.UserRole, "UserRoleName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Description, "Description", 50, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "User Role List", "");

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