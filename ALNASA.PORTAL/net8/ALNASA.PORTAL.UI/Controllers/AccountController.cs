using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using ALNASA.PORTAL.UI.Models;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BLL.Admin;
using System.Web.Security;
using System.DirectoryServices;
using System.Data;
using System.Net.Mail;
using System.Text;
using PdfSharp.Pdf;

using System.Reflection;

using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Resources;
using ALNASA.PORTAL.BLL;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class AccountController : BaseController
    {
        public string ChangeLanguage(string lang)
        {
            TempData["lang"] = lang;
            Session["lang"] = lang;
            new Language().SetLanguage(lang);
            return "";
        }

        public ActionResult ChangeLanguageLogin()
        {
            string lang = Session["lang"].ToString();
            if (lang == "en") lang = "ar"; else lang = "en";
            TempData["lang"] = lang;
            Session["lang"] = lang;
            new Language().SetLanguage(lang);
            return RedirectToAction("Login", "Account");
        }

        // GET: Account
        public ActionResult Login()
        {

            try
            {
                List<MailAddress> ToEmails = new List<MailAddress>();
                ToEmails.Add(new MailAddress("khazimoin@gmail.com"));
                Common.Email _email = new Common.Email();
                _email.From = _email.From;
                _email.To = ToEmails;
                _email.CC = new List<MailAddress>();
                //_email.BCC = new List<string>();
                _email.Subject = "test";
                _email.Message = "test";
                _email.HasAttachment = false;
                //email.AttachmentFile = path;
                //Common.Email.Send(_email);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            

            //try
            //{
            //    string ipAddress = this.GetIPAddress();
            //    IPLocation location = this.GetIPLocationInfo(ipAddress);
            //    new BLL.Admin.Account().ErrorLog("IPAddress", ipAddress+":"+ location.country_name, location.country_code, location.city_name);
            //}
            //catch (Exception ex) {
            //    new BLL.Admin.Account().ErrorLog("Login", "IP Address Check", ex.Message, ex.StackTrace);
            //}
            // SendEmail();
            //PdfSharpConvert("<a href=\"https://www.w3schools.com\">Visit W3Schools</a>");
            if (Session["UserId"] != null)
            {
                return RedirectToAction("Index", "Home");
            }
            //Session.Abandon();
            var login= new Login();
            //login.UserName = "khazi";
            //login.Password = "admin123";
            ViewData.Model = login;
            Session["lang"] = this.CurrentLanguage;
            TempData["lang"] = this.CurrentLanguage;
            if (Session["lang"] == null)
            {
                Session["lang"] = "en";
                TempData["lang"] = "en";
            }
            ViewBag.MultiTabErrorMessage = "";
            if (Session["Tab1"] != null)
            {
                if (this.CurrentLanguage == "ar")
                    ViewBag.MultiTabErrorMessage = "يتم العمل بهذا المستخدم";
                else
                    ViewBag.MultiTabErrorMessage = "You cannot open application from multiple tabs";
            }
            Session["Tab1"] = null;
            return View();
        }

        public new string SignOut()
        {
            string lang = this.CurrentLanguage;
            if (Session["SessionId"] != null)
            {
                new Account().Session(2, this.UserId, Session["SessionId"].ToString());
            }
            Session.Abandon();
            Session["lang"] = lang;
            return "success";
        }


        [HttpPost]
        public ActionResult CheckLoginCredentials(Login login)
        {
            //Session["UserId"] = 1;
            //Session["SessionId"] = Guid.NewGuid();
            //ViewBag.SessionId = Session["SessionId"].ToString();
            //return Redirect("/Home/Index");

            QueryResult result = new Account().IsValidUser(login.UserName, login.Password);
            if (result.RecordId <= 0)
            {
                if (this.CurrentLanguage == "ar")
                    login.ErrorMessage = "خطا في اسم المستخدم اوكلمة المرور";
                else
                    login.ErrorMessage = "Invalid UserName/Password";
                login.IsError = true;
                ViewData.Model = login;
                return View("~/Views/Account/Login.cshtml");
            }
            else
            {
                //login.ForceLogin = true;
                if (new Account().HasSession(result.RecordId) == 0 || login.ForceLogin)
                {
                    //if (login.ForceLogin) Session.Abandon();
                    Session["UserId"] = result.RecordId;
                    Session["UserName"] = login.UserName;
                    Session["SessionId"] = Guid.NewGuid();
                    new Account().Session(1, result.RecordId, Session["SessionId"].ToString());
                    ViewBag.SessionId = Session["SessionId"].ToString();

                    //user activity log
                    try
                    {
                        string ipAddress = this.GetIPAddress();
                        QueryResult queryResult = new BLL.Admin.Account().GetIPAddressInfo(ipAddress);
                        if (queryResult.RecordId == 0)
                        {
                            IPLocation location = this.GetIPLocationInfo(ipAddress);
                            location.ip_address = ipAddress;
                            queryResult = new BLL.Admin.Account().SaveIPAddressInfo(location);
                        }
                        new BLL.Admin.Account().SaveUserActivity(result.RecordId, queryResult.RecordId);
                    }
                    catch (Exception ex)
                    {
                        new BLL.Admin.Account().ErrorLog("Login", "IP Address Check failed", ex.Message, ex.StackTrace);
                    }

                    if (login.Password == WebConfigurationManager.AppSettings["DefaultPassword"].ToString())
                    {
                        return Redirect("/Account/ChangePasswordDefault");
                    }
                    return Redirect("/Home/Index");
                }
                else
                {
                    if (this.CurrentLanguage == "ar")
                        login.ErrorMessage = "يتم العمل بهذا المستخدم من متصفح اخر";
                    else
                        login.ErrorMessage = "You are already loged in from another browser. Do you want to end that session and continue with this?";
                    login.IsError = true;
                    login.ShowErrPopUp = true;
                    login.ForceLogin = false;
                    ViewData.Model = login;
                    return View("~/Views/Account/Login.cshtml");
                }
            }
        }

        public string getmenu()
        {
            return "hello";
        }
        public ActionResult SessionExpired()
        {
            return View();
        }

        public ActionResult SessionExpiredNoTab()
        {
            return View();
        }

        public ActionResult ChangePassword()
        {
            ViewData.Model = new ChangePassword();
            return View("~/Views/Account/ChangePassword.cshtml");
        }

        public ActionResult ChangePasswordDefault()
        {
            if (Session["UserName"] == null) return Redirect("/Account/SessionExpired");
            ViewBag.UserFullName = this.UserName;
            ViewBag.PageTitle = "Change Password";
            ViewData.Model = new ChangePassword() { UserName = Session["UserName"].ToString() };
            return View("~/Views/Account/ChangePasswordDefault.cshtml");
        }

        public string UserChangePassword(ChangePassword changePassword)
        {
            QueryResult queryResult = new QueryResult();
            if (changePassword.NewPassword == changePassword.ConfirmPassword)
            {
                queryResult = new Account().ChangePassword(this.UserId, changePassword.OldPassword, changePassword.ConfirmPassword);
            }
            else
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = BOL.Resources.Messages.PasswordMessage;
                queryResult.ErrorFunction = " ALNASA.PORTAL.UI.AccountController.UserChangePassword";
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public string UserChangePasswordDefault(ChangePassword changePassword)
        {
            QueryResult queryResult = new QueryResult();
            if (changePassword.NewPassword == WebConfigurationManager.AppSettings["DefaultPassword"].ToString())
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = "You cannot use 123456 as new password";
                queryResult.ErrorFunction = "ALNASA.PORTAL.UI.AccountController.UserChangePasswordDefault";
            }
            else if (changePassword.NewPassword == changePassword.ConfirmPassword)
            {
                queryResult = new Account().ChangePassword(this.UserId, changePassword.OldPassword, changePassword.ConfirmPassword);
                if (queryResult.ErrorNo == 0)
                {
                    Session.Abandon();
                }
            }
            else
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = BOL.Resources.Messages.PasswordMessage;
                queryResult.ErrorFunction = "ALNASA.PORTAL.UI.AccountController.UserChangePassword";
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public void AbandonSession(string sessionId)
        {
            if (sessionId != "")
            {
                new Account().Session(2, 0, sessionId);
                Session.Abandon();
                Session["Tab1"] = "yes";
            }
            //return "successfull";
        }


        public ActionResult MultipleTabs()
        {
            return View();
        }

        public new ActionResult Empty()
        {
            return View();
        }

        public ActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }


        [HttpPost]
        public ActionResult AuditLog(string tableName, int pkValue, int master)
        {
            List<ComboData> columns;
            List<ComboData> dataTypes = new List<ComboData>();
            dataTypes.Add(new ComboData() { id = "0", text = " --- All ---  " });
            if (master == 1)
            {
                columns = new BLL.Admin.Account().GetTableColumns(tableName).ToList<ComboData>();
                dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
            }
            else
            {
                string strTables = "";
                if (tableName == "[Admin].[Fn_tAgentAgreements_Log]")
                {
                    strTables = "tAgentAgreements,tAgentTransportDetails,tAgentCommissionDetails,tAgentFineDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Transport", text = "Transport" });
                    dataTypes.Add(new ComboData() { id = "Commission", text = "Commission" });
                    dataTypes.Add(new ComboData() { id = "Fine", text = "Fine" });
                }
                else if (tableName == "[Admin].[Fn_tTransportPricing_Log]")
                {
                    strTables = "tTransportPricing,tTransportPricingDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "AgentPrice", text = "AgentPrice" });
                }
                else if (tableName == "[Admin].[Fn_tHotelPricing_Log]")
                {
                    strTables = "tHotelPricing,tHotelPricingDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "AgentPrice", text = "AgentPrice" });
                }
                else if (tableName == "[Admin].[Fn_tHotelContractPricing_Log]")
                {
                    strTables = "tHotelContractPricing,tHotelContractPricingDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Detail", text = "Detail" });
                }
                else if (tableName == "[Admin].[Fn_tDriverCommission_Log]")
                {
                    strTables = "tDriverCommissions,tDriverCommissionDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Detail", text = "Detail" });
                }
                else if (tableName == "[Admin].[Fn_tSectors_Log]")
                {
                    strTables = "tSectors,tSectorTimeDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Detail", text = "Detail" });
                }
                else if (tableName == "[Admin].[Fn_tCycle_Log]")
                {
                    strTables = "tCycles,tCycleDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Detail", text = "Detail" });
                }
                else if (tableName == "[Admin].[Fn_tEmployees_Log]")
                {
                    strTables = "tEmployees,tEmployeeContactDetails,tEmployeeEmploymentDetailstEmployeeAllowanceDetails,tEmployeeDeductionDetails,tEmployeeBenefitDetails,tEmployeeLeaveDetails,tEmployeePassportDetails,tEmployeeDependentDetails,tEmployeeDocuments,tEmployeeScheduleDetails";
                    dataTypes.Add(new ComboData() { id = "Personal Details", text = "Personal Details" });
                    dataTypes.Add(new ComboData() { id = "Contact Details", text = "Contact Details" });
                    dataTypes.Add(new ComboData() { id = "Employment Details", text = "Employment Details" });
                    dataTypes.Add(new ComboData() { id = "Allowance Details", text = "Allowance Details" });
                    dataTypes.Add(new ComboData() { id = "Deduction Details", text = "Deduction Details" });
                    dataTypes.Add(new ComboData() { id = "Benefit Details", text = "Benefit Details" });
                    dataTypes.Add(new ComboData() { id = "Leave Details", text = "Leave Details" });
                    dataTypes.Add(new ComboData() { id = "Passport Details", text = "Passport Details" });
                    dataTypes.Add(new ComboData() { id = "Dependent Details", text = "Dependent Details" });
                    dataTypes.Add(new ComboData() { id = "Documents", text = "Documents" });
                    dataTypes.Add(new ComboData() { id = "Work Schedule", text = "Work Schedule" });
                }
                else if (tableName == "[Admin].[Fn_tVouchers_Log]")
                {
                    strTables = "tVoucherMasters,tVoucherDetails";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Detail", text = "Detail" });
                }
                else if (tableName == "[Admin].[Fn_tTripRequests_Log]")
                {
                    strTables = "tTripRequests,tTripMutamers,tTripHotelDetails,tTripTransportDetails,tTripOtherServices,tTripMeetAndAssists";
                    dataTypes.Add(new ComboData() { id = "Header", text = "Header" });
                    dataTypes.Add(new ComboData() { id = "Mutamer Details", text = "Mutamer Details" });
                    dataTypes.Add(new ComboData() { id = "Hotel Details", text = "Hotel Details" });
                    dataTypes.Add(new ComboData() { id = "Transport Details", text = "Transport Details" });
                    dataTypes.Add(new ComboData() { id = "Other Services Details", text = "Other Services Details" });
                    dataTypes.Add(new ComboData() { id = "Meet & Assist Details", text = "Meet & Assist Details" });
                }
                columns = new BLL.Admin.Account().GetTableColumns(strTables).ToList<ComboData>();
            }
            columns.Insert(0, new ComboData() { id = "0", text = "  --- All ---   " });
            ViewBag.Columns = JsonConvert.SerializeObject(columns);
            ViewBag.DataTypes = JsonConvert.SerializeObject(dataTypes);
            List<ComboData> actiontypes = new List<ComboData>();
            actiontypes.Add(new ComboData() { id = "0", text = "  --- All ---   " });
            actiontypes.Add(new ComboData() { id = "I", text = "Insert" });
            actiontypes.Add(new ComboData() { id = "U", text = "Update" });
            actiontypes.Add(new ComboData() { id = "D", text = "Delete" });
            ViewBag.ActionTypes = JsonConvert.SerializeObject(actiontypes);
            ViewBag.TableName = tableName;
            ViewBag.PKValue = pkValue;
            ViewBag.Master = master;
            return View();
        }

        [HttpPost]
        public string UploadFile(string id)
        {
            //if (Session["UserId"] == null)
            //    return "0";
            var fileName = "";
            QueryResult queryResult = new QueryResult();
            try
            {
                this.DeleteExistingFiles(Path.Combine(Server.MapPath("~/UserFiles")));
                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        var stream = fileContent.InputStream;
                        fileName = Path.GetFileName(fileContent.FileName);
                        if(Session["UserId"] != null)
                            fileName = Session["UserId"].ToString() + "_File_" + Common.Settings.GetUniqueRandomNumber() + "." + fileName.Split('.')[1];
                        else
                            fileName = "000" + "_File_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "." + fileName.Split('.')[1];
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
                //Response.StatusCode = (int)HttpStatusCode.BadRequest;
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                return JsonConvert.SerializeObject(queryResult);
            }
            queryResult.ErrorNo = 0;
            queryResult.OtherData = fileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult UserActivity()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "UserActivity").Single();
            ViewBag.Permissions = "11111111111111111"; ;//userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            return View("~/Views/Account/UserActivity.cshtml");
        }

        public string ExportUserActivityToPDF(string fromDate, string toDate)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "UserActivity_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[Admin].[Fn_tUserActivitys_SellAll](" + this.CompanyId + ",'" + this.CurrentLanguage + "','" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDs = new BLL.Admin.Company().GetDataForGrid(gridParram);

                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = GetTableRows_UserActivity(oDs.Tables[0]);
                List<InfoRow> infoRows = new List<InfoRow>();

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "User Activity", PDFGenerator.PageFormat.Potrait, logoPath,
                   this.CompanyName, this.CompanyAddress, "From : " + fromDate + " To : " + toDate, "User Activity",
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

        public List<TableRow> GetTableRows_UserActivity(DataTable oDt)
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
            oPDFColumn.Value = Labels_Sales.SLNO;
            oPDFColumn.DataField = "SLNO";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 130;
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
            oPDFColumn.Width = 75;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "IP Address";
            oPDFColumn.DataField = "IPAddress";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "Country";
            oPDFColumn.DataField = "CountryName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "Region";
            oPDFColumn.DataField = "RegionName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "City";
            oPDFColumn.DataField = "CityName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            oPDFColumn.ShowReportTotal = false;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = "LoginDate";
            oPDFColumn.DataField = "LoginDate";
            oPDFColumn.ShowReportTotal = false;
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportUserActivityToEXCEL(string fromDate, string toDate)
        {
            Random random = new Random();
            string fileName = "UserActivity_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                gridParram.FunctionDetails = "[Admin].[Fn_tUserActivitys_SellAll](" + this.CompanyId + ",'" + this.CurrentLanguage + "','" + fromDate + "','" + toDate + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 1000;
                gridParram.OrderByColumn = "SLNO asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new BLL.Admin.Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Umrah.SLNO, "SLNO", 10, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(BOL.Resources.Labels.UserName, "UserName", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn("IP Address", "IPAddress", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn("Country", "CountryName", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn("Region", "RegionName", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn("City", "CityName", 20, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn("Login Date", "LoginDate", 25, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "User Activity", "From : " + fromDate + " To : " + toDate);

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

        public ActionResult UserProfile()
        {
            int agentUserRoleId = new UserRole().GetAgentUserRole(this.CompanyId);
            tUsers user = (tUsers)new User().GetDataById(this.UserId).OtherData;
            if (agentUserRoleId != user.UserRoleId)
            {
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
                ViewBag.Drivers = JsonConvert.SerializeObject(new BLL.Combos().GetAllDrivers(this.CompanyId, 0, this.CurrentLanguage));

                ViewData.Model = user;
                return PartialView("~/Views/Account/UserProfile.cshtml");
            }
            else {
                BOL.Portal.tAgents agent = (BOL.Portal.tAgents)new BLL.Portal.Agent().GetDataById(user.ReferenceId).OtherData;
                agent.JSONAttachments = JsonConvert.SerializeObject(agent.Attachments);
                ViewData.Model = agent;
                ViewBag.JSONAttachments = agent.JSONAttachments;
                ViewBag.States = JsonConvert.SerializeObject(new Combos().GetStates(this.CompanyId, agent.CountryId, this.CurrentLanguage));
                ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
                return PartialView("~/Areas/Portal/Views/Agent/AgentProfile.cshtml");
            }
        }

        public string UpdateAllotmentType(int allotmentType)
        {
            this.AllotmentType = allotmentType;
            return "";
        }

        public string UpdateHotel(int hotelId)
        {
            this.HotelId = hotelId;
            return "";
        }
    }
}