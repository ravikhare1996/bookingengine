using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using ALNASA.PORTAL.UI.Models;
using Newtonsoft.Json;
using ALNASA.PORTAL.BOL;using ALNASA.PORTAL.BOL.Admin;using ALNASA.PORTAL.BOL.Finance;
using ALNASA.PORTAL.BLL;using ALNASA.PORTAL.BLL.Admin;using ALNASA.PORTAL.BLL.Finance;
using System.IO;
using ALNASA.PORTAL.Common;
using System.Threading;
using System.Net;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class CompanyController : BaseController
    {
        // GET: Company
        public ActionResult Company()
        {
            ViewBag.Months = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("months", this.CurrentLanguage));
            ViewData.Model = new tCompanys();
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult CompanyProfile()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "CompanyProfile").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyLogo = "";//this.GetLogoPath().Split('\\')[this.GetLogoPath().Split('\\').Length - 1];
            ViewBag.Operations = true;
            ViewBag.Finance = true;
            ViewBag.VehicleTracking = true;
            ViewBag.Months = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("months", this.CurrentLanguage));
            tCompanys company = (tCompanys)new Company().GetDataById(this.CompanyId).OtherData;
            ViewData.Model = company;
            ViewBag.IsChartLevelEditable = new Company().IsChartLevelEditable(this.CompanyId).RecordId;
            ViewBag.States = JsonConvert.SerializeObject(new Combos().GetStates(this.CompanyId, company.CountryId, this.CurrentLanguage));
            List<ComboData> vatorgst = new List<ComboData>();
            vatorgst.Add(new ComboData() { id = "VAT", text = "VAT" });
            vatorgst.Add(new ComboData() { id = "GST", text = "GST" });
            ViewBag.VATorGST = JsonConvert.SerializeObject(vatorgst);
            ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.States = JsonConvert.SerializeObject(new Combos().GetStates(this.CompanyId, company.CountryId, this.CurrentLanguage));

            string logoPath = this.GetLogoPath();
            //string uriLogoPath = "/CompanyLogos/" + new FileInfo(logoPath).Name;
            string uriLogoPath = "/CompanyLogos/" + new FileInfo(logoPath).Name + "?" + Common.Settings.GetUniqueRandomNumber() + "=" + Common.Settings.GetUniqueRandomNumber();
            ViewBag.LogoPath = uriLogoPath;
            return View();
        }

        public ActionResult Add()
        {
            ViewBag.Operations = true;
            ViewBag.Finance = true;
            ViewBag.VehicleTracking = true;
            ViewBag.Months = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("months",this.CurrentLanguage));
            List<ComboData> vatorgst = new List<ComboData>();
            vatorgst.Add(new ComboData() { id = "VAT", text = "VAT" });
            vatorgst.Add(new ComboData() { id = "GST", text = "GST" });
            ViewBag.VATorGST = JsonConvert.SerializeObject(vatorgst);
            ViewData.Model = new tCompanys();
            ViewBag.IsChartLevelEditable = 0;
            //int companyId
            return PartialView("~/Views/Company/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tCompanys company)
        {
                if (company.CompanyID == 0)company.CreatedBy = this.UserId;
            else company.ModifiedBy = this.UserId;
            company.DefaultPassword = WebConfigurationManager.AppSettings["DefaultPassword"].ToString();
            Company companyBLL = new Company();
            QueryResult queryResult = companyBLL.Save(company);
            if (queryResult.RecordId != 0)
            {
                Session["CompanyName"] = company.CMPCompanyName;
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Operations = true;
            ViewBag.Finance = true;
            ViewBag.VehicleTracking = true;
            ViewBag.Months = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("months", this.CurrentLanguage));
            tCompanys company = (tCompanys) new Company().GetDataById(id).OtherData;
            ViewData.Model = company;
            ViewBag.IsChartLevelEditable = new Company().IsChartLevelEditable(id).RecordId;
            List<ComboData> vatorgst = new List<ComboData>();
            vatorgst.Add(new ComboData() { id = "VAT", text = "VAT" });
            vatorgst.Add(new ComboData() { id = "GST", text = "GST" });
            ViewBag.VATorGST = JsonConvert.SerializeObject(vatorgst);
            //int companyId
            return PartialView("~/Views/Company/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Delete(int id)
        {
            Company companyBLL = new Company();
            QueryResult queryResult = companyBLL.Delete(id);
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string UploadCompanyLogo()
        {
            if (Session["UserId"] == null)
                return "0";
            var fileName = "";
            try
            {
                DeleteExistingFiles();
                foreach (string file in Request.Files)
                {
                    var fileContent = Request.Files[file];
                    if (fileContent != null && fileContent.ContentLength > 0)
                    {
                        var stream = fileContent.InputStream;
                        fileName = Path.GetFileName(fileContent.FileName);
                        fileName = Session["CompanyId"].ToString() + "_logo" + "." + fileName.Split('.')[1];
                        var path = Path.Combine(Server.MapPath("~/CompanyLogos"), fileName);
                        using (var fileStream = System.IO.File.Create(path))
                        {
                            stream.CopyTo(fileStream);
                        }
                    }
                }
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return "0";
            }

            return fileName;
        }

        private new void DeleteExistingFiles(string latestFile)
        {
            System.IO.DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/CompanyLogos"));
            FileInfo[] fileInfo = dir.GetFiles();
            foreach (FileInfo file in fileInfo)
            {
                if (file.FullName.Contains(this.CompanyId + "_logo"))
                {
                    try
                    {
                        if (latestFile.ToLower() != file.Name.ToLower())
                        {
                            file.Delete();
                        }
                    }
                    catch { }
                }
            }
        }

        private void DeleteExistingFiles()
        {
            System.IO.DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/CompanyLogos"));
            FileInfo[] fileInfo = dir.GetFiles();
            foreach (FileInfo file in fileInfo)
            {
                if (file.FullName.Contains(this.CompanyId + "_logo"))
                {
                    try
                    {
                        file.Delete();
                    }
                    catch { }
                }
            }
        }

        [HttpPost]
        public string UploadLogo()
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
                        fileName = this.CompanyId + "_logo" + "." + fileName.Split('.')[1];
                        var path = Path.Combine(Server.MapPath("~/CompanyLogos"), fileName);
                        DeleteExistingFiles();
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
        public string UploadHotelLogo()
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
                        fileName = this.CompanyId + "_logo" + "." + fileName.Split('.')[1];
                        string directoryPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "HotelInfo");
                        if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
                        var path = Path.Combine(directoryPath, fileName);
                        using (var fileStream = System.IO.File.Create(path))
                        {
                            stream.CopyTo(fileStream);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.BadRequest;
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = ex.Message.ToString();
                return JsonConvert.SerializeObject(queryResult);
            }
            queryResult.ErrorNo = 0;
            queryResult.OtherData = "/CompanyFiles/" + this.CompanyId + "/HotelInfo/" + fileName; 
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string ActiveChange(int id,string type)
        {
            Company companyBLL = new Company();
            QueryResult queryResult = companyBLL.ActiveChange(id, type);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult CompanySettings()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "CompanySettings").Single();
            ViewBag.Permissions =  userPrivilege.Permissions;

            ViewBag.Currencys = JsonConvert.SerializeObject(new Combos().GetAllCurrencys(this.CompanyId, "en"));
            ViewBag.CompanyBanks = JsonConvert.SerializeObject(new Combos().GetCompanyBanks(this.CompanyId));

            ViewBag.GroupsAssets = JsonConvert.SerializeObject(new Combos().GetGroupByChartCode(this.CompanyId, "1"));
            ViewBag.GroupsLiabilities = JsonConvert.SerializeObject(new Combos().GetGroupByChartCode(this.CompanyId, "2"));
            ViewBag.GroupsExpenses = JsonConvert.SerializeObject(new Combos().GetGroupByChartCode(this.CompanyId, "5"));
            ViewBag.FinancialYears = JsonConvert.SerializeObject(new BLL.Combos().GetFinancialYears(this.CompanyId));

            ViewBag.LedgersIncome = JsonConvert.SerializeObject(new Combos().GetLedgersByChartCode(this.CompanyId, "4"));
            ViewBag.LedgersExpenses = JsonConvert.SerializeObject(new Combos().GetLedgersByChartCode(this.CompanyId, "5"));
            ViewBag.LedgersLiabilities = JsonConvert.SerializeObject(new Combos().GetLedgersByChartCode(this.CompanyId, "2"));

            ViewData.Model = new BLL.Admin.Company().GetSettings(this.CompanyId).OtherData;
            return View();
        }

        [HttpPost]
        public string SaveSettings(tCompanySettings settings)
        {
            settings.CompanyId = this.CompanyId;
            Company companyBLL = new Company();
            QueryResult queryResult = companyBLL.SaveSettings(settings,this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult CompanyDocuments()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "CompanyDocuments").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            return View();
        }

        [HttpPost]
        public string SaveDocument(string documentName, string fileName,string expiryDate)
        {
            string originpath = Server.MapPath("~/UserFiles") + "/" + fileName;
            string destinationFileName = this.CompanyId + "_" + Common.Settings.randomNumber.Next(99999999) + "." + fileName.Split('.')[1];
            string destinationPath = Server.MapPath("~/UserFiles") + "/CompanyDocuments/" + this.CompanyId + "/" + destinationFileName;
            DirectoryInfo directory = new DirectoryInfo(Server.MapPath("~/UserFiles") + "/CompanyDocuments/" + this.CompanyId);
            if (!directory.Exists)
            {
                directory.Create();
            }
            FileInfo file = new FileInfo(originpath);
            file.CopyTo(destinationPath, true);

            tCompanyDocuments document = new tCompanyDocuments();
            document.CompanyId = this.CompanyId;
            document.DocumentName = documentName;
            document.DocumentPath = destinationFileName;
            document.ExpiryDate = expiryDate;
            document.CreatedBy = this.UserId;
            Company companyBll = new Company();
            QueryResult queryResult = companyBll.SaveDocument(document);
            queryResult.OtherData = destinationFileName;
            return JsonConvert.SerializeObject(queryResult);
        }

        [HttpPost]
        public string DeleteDocument(int cdid)
        {
            return JsonConvert.SerializeObject(new BLL.Admin.Company().DeleteDocument(cdid));
        }

        public ActionResult AuditLog()
        {
            ViewBag.UserId = this.UserId;
            ViewBag.Users = JsonConvert.SerializeObject(new BLL.Combos().GetUsersAll(this.CompanyId, this.CurrentLanguage));
            return View();
        }

        public ActionResult GSTSettings()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "GSTSettings").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            List<ComboData> lstTypes = new List<ComboData>();
            lstTypes.Add(new ComboData() { id = "1", text = "On Profit" });
            lstTypes.Add(new ComboData() { id = "2", text = "On Total" });
            ViewBag.Types = JsonConvert.SerializeObject(lstTypes);
            ViewBag.Items = JsonConvert.SerializeObject(new Combos().GetAllItems(this.CompanyId, this.CurrentLanguage));
            ViewBag.RoomCharges = JsonConvert.SerializeObject(new Combos().GetAllRoomCharges(this.CompanyId, this.CurrentLanguage));
            tGSTSettings settings = (tGSTSettings)new BLL.Admin.Company().GetGSTSettings(this.CompanyId).OtherData;
            if (settings.GSTSettingDetails != null)
                settings.JSONGSTSettingDetails = JsonConvert.SerializeObject(settings.GSTSettingDetails);
            if (settings.GSTRoomCharges != null)
                settings.JSONGSTRoomCharges = JsonConvert.SerializeObject(settings.GSTRoomCharges);
            ViewData.Model = settings;
            return View();
        }

        [HttpPost]
        public string SaveGSTSettings(tGSTSettings settings)
        {
            settings.GSTSettingDetails = JsonConvert.DeserializeObject<List<tGSTSettingDetails>>(settings.JSONGSTSettingDetails);
            settings.GSTRoomCharges = JsonConvert.DeserializeObject<List<tGSTRoomCharges>>(settings.JSONGSTRoomCharges);
            settings.CompanyId = this.CompanyId;
            Company companyBLL = new Company();
            QueryResult queryResult = companyBLL.SaveGSTSettings(settings, this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string GetStates(int countryId)
        {
            return JsonConvert.SerializeObject(new Combos().GetStates(this.CompanyId, countryId, this.CurrentLanguage));
        }
    }
}