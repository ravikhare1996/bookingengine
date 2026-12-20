using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

//
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.UI.Models;
using System.Threading;
using System.Globalization;
using System.IO;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;

using System.Net;


using System.Data;
using ALNASA.PORTAL.Common;

namespace ALNASA.PORTAL.UI.Controllers
{
    //[WhitespaceFilter(Order = 2)]
    
    public class BaseController : Controller
    {
        private void InitializeRequestCulture()
        {
            if (!Request.IsAjaxRequest())
            {
                if (Request.Cookies["culture"] != null) {
                    Session.Add("lang", Request.Cookies["culture"].Value.ToString());
                    //Session.Add("lang", "en");
                }
                if (Session["lang"] == null) Session.Add("lang", Language.GetDefaultLanguage());
                string lang = Session["lang"].ToString();
                ////dummy till i develop the user module 
                //Session["UserId"] = "1000";
                //Session["CompanyId"] = 1;
                //Session["FinYearId"] = 1;
                //Session["ChartLevel"] = 4;
                new Language().SetLanguage(lang);
            }
            else
            {
                if (Session["lang"] == null) Session.Add("lang", Language.GetDefaultLanguage());
                string lang = Session["lang"].ToString();
                var cultureInfo = new CultureInfo(lang);
                Thread.CurrentThread.CurrentUICulture = cultureInfo;
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
                string abc = Convert.ToString( Session["lang"]);
            }
            
            
        }

        
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            InitializeRequestCulture();
            if (Request.IsAjaxRequest())
            {
                if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "account" && filterContext.RouteData.Values["action"].ToString().ToLower() == "registeruser")
                { }
                if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "account" && filterContext.RouteData.Values["action"].ToString().ToLower() == "uploadfile")
                { }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "agent" && filterContext.RouteData.Values["action"].ToString().ToLower() == "save")
                { }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "b2c" && filterContext.RouteData.Values["action"].ToString().ToLower() == "createb2cuser")
                {
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "b2c" && filterContext.RouteData.Values["action"].ToString().ToLower() == "checkb2cuser")
                { }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "b2c" && filterContext.RouteData.Values["action"].ToString().ToLower() == "userchangepassword")
                { }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "b2c" && filterContext.RouteData.Values["action"].ToString().ToLower() == "signout")
                { }
                else if (Session["UserId"] == null)
                {
                    if (Request.RawUrl.ToLower().IndexOf("add") >= 0 || Request.RawUrl.ToLower().IndexOf("edit") >= 0)
                    {
                        var result = new PartialViewResult
                        {
                            ViewName = "_SessionExpiredText"
                        };

                        filterContext.Result = result;
                    }
                    else
                    {
                        var result = new PartialViewResult
                        {
                            ViewName = "_SessionExpiredText"
                        };

                        filterContext.Result = result;
                    }
                    //filterContext.Result = Content();
                }
                else if(filterContext.RouteData.Values["action"].ToString().ToLower() != "userchangepassworddefault")
                {
                    string sessionId = new Account().Session(3, this.UserId, Session["SessionId"].ToString());
                    if (sessionId != Session["SessionId"].ToString()) 
                    {
                        Session["UserId"] = null;
                        Session["Tab1"] = null;
                        var result = new PartialViewResult
                        {
                            ViewName = "_SessionExpiredText"
                        };
                        //
                        filterContext.Result = result;
                    }
                }
            }
            else {
                if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "b2c")
                {
                    //filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "agent" && filterContext.RouteData.Values["action"].ToString().ToLower() == "register")
                {
                    //filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "agent" && filterContext.RouteData.Values["action"].ToString().ToLower() == "login")
                {
                    //filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "agent" && filterContext.RouteData.Values["action"].ToString().ToLower() == "checklogincredentials")
                {
                    //filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "webapi")
                {
                    //filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (filterContext.RouteData.Values["controller"].ToString().ToLower() == "qrcode")
                {
                    //filterContext.Result = new RedirectResult("/Subscriptions/Test");
                    
                }
                else if (filterContext.RouteData.Values["controller"].ToString() != "Account" && filterContext.RouteData.Values["controller"].ToString() != "Home")
                {
                    filterContext.Result = new RedirectResult("/Home/Index");
                }
                else if (Session != null)
                {
                    if (Session["UserId"] == null)
                    {
                        if (filterContext.RouteData.Values["controller"].ToString() != "Account")
                        {
                            filterContext.Result = new RedirectResult("/Account/Login");
                        }
                        //filterContext.Result = Content();
                    }
                }
                
            }
        }

        public string GetIPAddress()
        {
            try
            {
                string ip = Request.Headers["CF-CONNECTING-IP"];
                if (string.IsNullOrWhiteSpace(ip)) ip = Request.Headers["X-Forwarded-For"];
                if (string.IsNullOrWhiteSpace(ip)) ip = Request.Headers["X-Real-IP"];

                if (!string.IsNullOrWhiteSpace(ip))
                {
                    return ip.Split(',')[0].Trim();
                }

                var remoteIp = ((Microsoft.AspNetCore.Http.HttpContext)HttpContext)?.Connection?.RemoteIpAddress?.ToString();
                if (!string.IsNullOrWhiteSpace(remoteIp))
                {
                    if (remoteIp == "::1") return "127.0.0.1";
                    return remoteIp;
                }
            }
            catch { }
            return "127.0.0.1";
        }

        public IPLocation GetIPLocationInfo(string ipAddress)
        {
            string APIKey = "RH05R4636O"; 
            string url = string.Format("https://api.ip2location.com/v2/?ip={1}&key={0}&package=WS5", APIKey, ipAddress);
            IPLocation location = new IPLocation();
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    string json = client.GetStringAsync(url).GetAwaiter().GetResult();
                    location = Newtonsoft.Json.JsonConvert.DeserializeObject<IPLocation>(json);
                    location.Success = true;
                }

            }
            catch (Exception ex)
            {
                location.Success = false;
                location.ErrMessage = ex.Message;
            }
            return location;
        }

        public List<UserPrivileges> UserPrivileges
        {
            get { return (List<UserPrivileges>)Session["UserPrivileges"]; }
        }

        public int UserId
        {
            get
            {
                return Convert.ToInt32(Session["UserId"]);
            }
        }

        public int B2CUserId
        {
            get
            {
                if (Session["B2CUserId"] != null) return Convert.ToInt32(Session["B2CUserId"]);
                return 0;
            }
        }

        public string Module
        {
            get
            {
                if (Session["Module"] != null) return Convert.ToString(Session["Module"]);
                return "";
            }
        }

        public decimal VatPercent
        {
            get
            {
                if (Session["VatPercent"] != null)
                    return Convert.ToDecimal(Session["VatPercent"]);
                else return 0;
            }
        }

        public int UserRoleId
        {
            get
            {
                if (Session["UserRoleId"] != null) return Convert.ToInt32(Session["UserRoleId"]);
                return 0;
            }
        }

        public int AdminGroupId
        {
            get
            {
                if (Session["AdminGroupId"] != null) return Convert.ToInt32(Session["AdminGroupId"]);
                return 0;
            }
        }

        public string UserName
        {
            get
            {
                if (Session["UserName"] != null) return Convert.ToString(Session["UserName"]);
                return "";
            }
        }

        public string UserFullName
        {
            get
            {
                if (Session["UserFullName"] != null) return Convert.ToString(Session["UserFullName"]);
                return "";
            }
        }
        
        public int CompanyId
        {
            get
            {
                if (Session["CompanyId"] != null) return Convert.ToInt32(Session["CompanyId"]);
                return 0;
            }
        }

        public string CompanyAddress
        {
            get
            {
                if (Session["CompanyAddress"] != null) return Session["CompanyAddress"].ToString();
                return "";
            }
        }

        public string VatNo
        {
            get
            {
                if (Session["VatNo"] != null) return Session["VatNo"].ToString();
                return "";
            }
        }

        public int BranchId
        {
            get
            {
                if (Session["BranchId"] != null) return Convert.ToInt32(Session["BranchId"]);
                return 0;
            }
        }

        public string CompanyName
        {
            get
            {
                if (Session["CompanyName"] != null) return Convert.ToString(Session["CompanyName"]);
                return "";
            }
        }

        public string CompanyNo
        {
            get
            {
                if (Session["CompanyNo"] != null) return Convert.ToString(Session["CompanyNo"]);
                return "";
            }
        }

        public string VATNO
        {
            get
            {
                if (Session["VatNo"] != null) return Convert.ToString(Session["VatNo"]);
                return "";
            }
        }

        public string BranchName
        {
            get
            {
                if (Session["BranchName"] != null) return Convert.ToString(Session["BranchName"]);
                return "";
            }
        }

        public int FinYearId
        {
            get
            {
                if (Session["FinYearId"] != null) return Convert.ToInt32(Session["FinYearId"]);
                return 0;
            }
        }

        public string FinStartDate
        {
            get
            {
                if (Session["FinStartDate"] != null) return Convert.ToString(Session["FinStartDate"]);
                return DateTime.Today.ToString(Settings.dateFormat);
                
            }
        }

        public string FinEndDate
        {
            get
            {
                if (Session["FinEndDate"] != null) return Convert.ToString(Session["FinEndDate"]);
                return DateTime.Today.ToString(Settings.dateFormat);
            }
        }

        public int ChartLevel
        {
            get
            {
                if (Session["ChartLevel"] != null) return Convert.ToInt32(Session["ChartLevel"]);
                return 0;
            }
        }

        public int NoOfChartLevels
        {
            get
            {
                if (Session["NoOfChartLevels"] != null) return Convert.ToInt32(Session["NoOfChartLevels"]);
                return 0;
            }
        }

        public int EmployeeId
        {
            get
            {
                if (Session["EmployeeId"] != null) return Convert.ToInt32(Session["EmployeeId"]);
                return 0;
            }
        }

        public string CurrentLanguage
        {
            get
            {
                if (Session["lang"] != null) return Convert.ToString(Session["lang"]);
                return "en";
            }
        }

        public string GetLogoPath()
        {
            string logoPath = "";
            try
            {
                DirectoryInfo dir = new DirectoryInfo(System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos"));
                List<FileInfo> fileInfo = dir.GetFiles().OrderByDescending(q=>q.CreationTime).ToList();
                foreach (FileInfo file in fileInfo)
                {
                    if (file.FullName.Contains(this.CompanyId + "_logo"))
                    {
                        logoPath = file.FullName;
                        break;
                    }
                }
                if (logoPath == "")
                {

                    FileInfo file = new FileInfo(System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/noLogo.jpg");
                    logoPath = System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/" + this.CompanyId + "_logo.jpg";
                    file.CopyTo(logoPath, true);
                }
            }
            catch (Exception) {
                logoPath = System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/" + this.CompanyId + "_logo.jpg";
            }
            return logoPath;
        }

        public string GetCustomerLogoPath(int customerId)
        {
            string logoPath = "";
            try
            {
                string path = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "Customers");

                DirectoryInfo dir = new DirectoryInfo(path);
                FileInfo[] fileInfo = dir.GetFiles();
                foreach (FileInfo file in fileInfo)
                {
                    if (file.FullName.Contains(customerId + "_logo"))
                    {
                        logoPath = file.FullName;
                        break;
                    }
                }
                if (logoPath == "")
                {

                    FileInfo file = new FileInfo(System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/noLogo.jpg");
                    logoPath = System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/" + this.CompanyId + "_logo.jpg";
                    file.CopyTo(logoPath, true);
                }
            }
            catch (Exception)
            {
                logoPath = System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/" + this.CompanyId + "_logo.jpg";
            }
            return logoPath;
        }

        public string GetHTTPLogoPath()
        {
            string logoPath = "";
            try
            {
                DirectoryInfo dir = new DirectoryInfo(System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos"));
                FileInfo[] fileInfo = dir.GetFiles();
                foreach (FileInfo file in fileInfo)
                {
                    if (file.FullName.Contains(this.CompanyId + "_logo"))
                    {
                        logoPath = "../CompanyLogos" + "/" + file.Name;
                        break;
                    }
                }
                if (logoPath == "")
                {

                    FileInfo file = new FileInfo(System.Web.HttpContext.Current.Server.MapPath("~/CompanyLogos") + "/noLogo.jpg");
                    logoPath = "../CompanyLogos" + "/" + this.CompanyId + "_logo.jpg";
                    file.CopyTo(logoPath, true);
                }
            }
            catch (Exception)
            {
                logoPath = "../CompanyLogos" + "/" + this.CompanyId + "_logo.jpg";
            }
            return logoPath;
        }

        public void DeleteExistingFiles(string filePath)
        {
            try
            {
                System.IO.DirectoryInfo dir = new DirectoryInfo(filePath);
                FileInfo[] fileInfo = dir.GetFiles();
                foreach (FileInfo file in fileInfo)
                {
                    if (file.CreationTime < DateTime.Now.AddDays(-1))
                    {
                        if (file.FullName.Contains("_" + this.UserId + "_"))
                        {
                            file.Delete();
                        }
                        if (file.FullName.Contains(this.UserId + "_"))
                        {
                            file.Delete();
                        }
                    }
                }
            }
            catch { }
        }

        public string UserRoleFlag
        {
            get {
                if (Session["UserRoleFlag"] == null) {
                    Session["UserRoleFlag"] = "agent";
                }
                return Session["UserRoleFlag"].ToString();
            }
            set {
                Session["UserRoleFlag"] = value;
            }
        }

        public bool IsPriceIncludingVat
        {
            get
            {
                if (Session["IsPriceIncludingVat"] != null) return Convert.ToBoolean(Session["IsPriceIncludingVat"]);
                return false;
            }
        }

        public int AutoLogOutMins
        {
            get
            {
                if (Session["AutoLogOutMins"] != null) return Convert.ToInt32(Session["AutoLogOutMins"]);
                return 0;
            }
        }

        public string Currency
        {
            get
            {
                if (Session["Currency"] != null) return Convert.ToString(Session["Currency"]);
                return "";
            }
        }

        public string VATorGST
        {
            get
            {
                if (Session["VATorGST"] != null) return Convert.ToString(Session["VATorGST"]);
                return "VAT";
            }
        }

        public string UserType
        {
            get
            {
                if (Session["UserType"] != null) return Convert.ToString(Session["UserType"]);
                return "UserType";
            }
        }

        public string ReferenceId
        {
            get
            {
                if (Session["ReferenceId"] != null) return Convert.ToString(Session["ReferenceId"]);
                return "0";
            }
        }

        public string HotelName
        {
            get
            {
                if (Session["HotelName"] != null) return Convert.ToString(Session["HotelName"]);
                return "HotelName";
            }
        }

        public string HotelAddress
        {
            get
            {
                if (Session["HotelAddress"] != null) return Convert.ToString(Session["HotelAddress"]);
                return "HotelAddress";
            }
        }

        public string HotelRegNo
        {
            get
            {
                if (Session["HotelRegNo"] != null) return Convert.ToString(Session["HotelRegNo"]);
                return "HotelRegNo";
            }
        }

        public string HotelBankInfo
        {
            get
            {
                if (Session["HotelBankInfo"] != null) return Convert.ToString(Session["HotelBankInfo"]);
                return "HotelBankInfo";
            }
        }

        public string DashboardMenu
        {
            get
            {
                if (Session["DashboardMenu"] != null) return Convert.ToString(Session["DashboardMenu"]);
                return "Dashboard";
            }
        }

        public string DomainURL
        {
            get
            {
                if (WebConfigurationManager.AppSettings["DomainURL"] != null)
                    return WebConfigurationManager.AppSettings["DomainURL"].ToString();
                else
                    return "http://localhost/";
            }
        }

        public void CreateSessionforQRScan(int userId)
        {
            DataSet oDs = new BLL.Admin.Account().GetUserCompleteInfo(userId, this.CurrentLanguage);
            ViewBag.UserId = this.UserId;
            //Update Session
            if (oDs.Tables[0].Rows.Count > 0)
            {
                Session["UserFullName"] = Convert.ToString(oDs.Tables[0].Rows[0]["UserFullName"].ToString());
                Session["CompanyName"] = Convert.ToString(oDs.Tables[0].Rows[0]["CompanyName"].ToString());
                Session["VatNo"] = Convert.ToString(oDs.Tables[0].Rows[0]["VatGSTNo"].ToString());
                Session["CompanyAddress"] = Convert.ToString(oDs.Tables[0].Rows[0]["CompanyAddress"].ToString());
                Session["CompanyId"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["CompanyId"].ToString());
                Session["VatPercent"] = oDs.Tables[0].Rows[0]["VatPercent"].ToString();
                Session["UserType"] = oDs.Tables[0].Rows[0]["UserType"].ToString();
            }
        }

        public int AllotmentType
        {
            get
            {
                if(Session["AllotmentType"]!=null)
                    return Convert.ToInt32(Session["AllotmentType"]);
                return 1;
            }
            set
            {
                Session["AllotmentType"] =value;
            }
        }

        public int HotelId
        {
            get
            {
                if (Session["HotelId"] != null)
                    return Convert.ToInt32(Session["HotelId"]);
                return 1;
            }
            set
            {
                Session["HotelId"] = value;
            }
        }

        public int StateId
        {
            get
            {
                if (Session["StateId"] != null) return Convert.ToInt32(Session["StateId"]);
                return 0;
            }
        }
    }
}
