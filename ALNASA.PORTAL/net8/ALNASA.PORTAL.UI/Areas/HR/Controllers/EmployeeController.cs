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
using ALNASA.PORTAL.BOL.HR;
using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;
using ALNASA.PORTAL.BLL.HR;
using System.Threading;
using System.IO;
using System.Data;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Areas.HR.Controllers
{
    [Area("HR")]
    public class EmployeeController : BaseController
    {
        public ActionResult Employee()
        {
            UserPrivileges userPrivilege = this.UserPrivileges.Where(u=>u.Action == "Employee").Single();
            ViewBag.Permissions = userPrivilege.Permissions;

            ViewBag.CompanyId = this.CompanyId;
            ViewBag.Language = this.CurrentLanguage;
            ViewData.Model = new tEmployees();
            //ExportEmployeeToPDF(7);
            return View();
        }

        public ActionResult List()
        {
            return View();
        }

        public ActionResult Add()
        {
            ViewData.Model = new tEmployees();
            ViewBag.BloodGroups = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("BloodGroup", this.CurrentLanguage));
            ViewBag.MaritalStatus = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("MaritalStatus", this.CurrentLanguage));
            ViewBag.Gender = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("Gender", this.CurrentLanguage));
            //ViewBag.EmployeeCategorys = JsonConvert.SerializeObject(new Combos().GetAllEmployeeCategorys(this.CompanyId, this.CurrentLanguage));
            ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            return PartialView("~/Areas/HR/Views/Employee/AddEdit.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string Save(tEmployees employee)
        {
            employee.UserId = this.UserId;
            employee.CompanyId = this.CompanyId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.Save(employee);

            if (employee.UploadedImage != "" && employee.UploadedImage != null)
            {
                string employeeId = (queryResult.RecordId + "").Length < 10 ? ("0000000000"+ queryResult.RecordId).Right(10) : queryResult.RecordId + "";
                string originPath = Server.MapPath("~/UserFiles") + "/" + employee.UploadedImage;
                string fileName = "Employee_" + queryResult.RecordId +"_"+Common.Settings.GetUniqueRandomNumber()+ "." + employee.UploadedImage.Split('.')[1];
                string destinationPath = Server.MapPath("~/CompanyFiles") + "/" + this.CompanyId+ "/Employees";
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                destinationPath += "/" + fileName;
                FileInfo file = new FileInfo(originPath);
                file.CopyTo(destinationPath, true);
                employee.EmployeeImage = "/CompanyFiles/" + this.CompanyId + "/Employees/" + fileName;

                employeeBLL.SaveImage(queryResult.RecordId,employee.EmployeeImage, this.UserId);
            }

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult EmployeeDetails(int param1, int param2)
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "Employee").Single();
            ViewBag.Permissions = "11111111";// userPrivilege.Permissions;

            tEmployeeTitleInfo employeeTitleInfo = (tEmployeeTitleInfo)new BLL.HR.Employee().GetEmployeeTitleInfo(Convert.ToInt32(param1), this.CurrentLanguage).OtherData;
            ViewData.Model = employeeTitleInfo;

            if (param2 == 1)
            {
                ViewBag.BloodGroups = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("BloodGroup", this.CurrentLanguage));
                ViewBag.MaritalStatus = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("MaritalStatus", this.CurrentLanguage));
                ViewBag.Gender = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("Gender", this.CurrentLanguage));
                ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));

                ViewBag.Model = (tEmployees)new BLL.HR.Employee().GetBasicInformation(param1).OtherData;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 2)
            {
                var employeeAddress= (tEmployeeAddress)new BLL.HR.Employee().GetAddressInformation(param1).OtherData;
                ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
                ViewBag.CitiesT = JsonConvert.SerializeObject(new Combos().GetCities(employeeAddress.CountryIdT, this.CompanyId, this.CurrentLanguage));
                ViewBag.CitiesP = JsonConvert.SerializeObject(new Combos().GetCities(employeeAddress.CountryIdP, this.CompanyId, this.CurrentLanguage));
                ViewBag.Model = employeeAddress;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 3)
            {
                var employeeEmergencyDetails = (tEmployeeEmergencyDetails)new BLL.HR.Employee().GetEmergencyDetails(param1).OtherData;
                ViewBag.Model = employeeEmergencyDetails;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 4)
            {
                ViewBag.ManagementLevels = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("ManagementLevel", this.CurrentLanguage));
                ViewBag.Grades = JsonConvert.SerializeObject(new Combos().GetAllGrades(this.CompanyId, this.CurrentLanguage));
                ViewBag.JobTitles = JsonConvert.SerializeObject(new Combos().GetAllJobTitles(this.CompanyId, this.CurrentLanguage));
                ViewBag.Employees = JsonConvert.SerializeObject(new Combos().GetAllEmployees(this.CompanyId, this.CurrentLanguage));
                var employeeEmploymentDetails = (tEmployeeEmploymentDetails)new BLL.HR.Employee().GetEmploymentDetails(param1).OtherData;
                ViewBag.Model = employeeEmploymentDetails;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 5)
            {
                ViewBag.SalaryTypes = JsonConvert.SerializeObject(new Combos().GetAllSalaryTypes(this.CompanyId, this.CurrentLanguage));
                ViewBag.JSONSalaryDetails = JsonConvert.SerializeObject(new BLL.HR.Employee().GetSalaryDetails(param1).OtherData); 
                ViewBag.InfoType = param2;
                ViewBag.EmployeeId = param1;
            }
            else if (param2 == 6)
            {
                ViewBag.LeaveTypes = JsonConvert.SerializeObject(new Combos().GetAllLeaveTypes(this.CompanyId, this.CurrentLanguage));
                ViewBag.JSONLeaveDetails = JsonConvert.SerializeObject(new BLL.HR.Employee().GetLeaveDetails(param1).OtherData);
                ViewBag.InfoType = param2;
                ViewBag.EmployeeId = param1;
            }
            else if (param2 == 7)
            {
                var employeeBankDetails = (tEmployeeBankDetails)new BLL.HR.Employee().GetBankDetails(param1).OtherData;
                ViewBag.Model = employeeBankDetails;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 8)
            {
                ViewBag.IDTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("IDType", this.CurrentLanguage));
                var employeeIqamaDetails = (tEmployeeIqamaDetails)new BLL.HR.Employee().GetIqamaDetails(param1).OtherData;
                ViewBag.Model = employeeIqamaDetails;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 9)
            {
                var employeePassportDetails = (tEmployeePassportDetails)new BLL.HR.Employee().GetPassportDetails(param1).OtherData;
                ViewBag.Model = employeePassportDetails;
                ViewBag.InfoType = param2;
            }
            else if (param2 == 10)
            {
                ViewBag.JSONDocuments = JsonConvert.SerializeObject(new BLL.HR.Employee().GetEmployeeDocuments(param1).OtherData);
                ViewBag.DocumentTypes = JsonConvert.SerializeObject(new Combos().GetAllDocumentTypes(this.CompanyId, this.CurrentLanguage));
                ViewBag.InfoType = param2;
                ViewBag.EmployeeId = param1;
            }
            return View();
        }

        public string GetCities(int countryId)
        {
            return JsonConvert.SerializeObject(new Combos().GetCities(countryId, this.CompanyId, this.CurrentLanguage));
        }

        public ActionResult BasicInformation(int id)
        {
            ViewBag.BloodGroups = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("BloodGroup", this.CurrentLanguage));
            ViewBag.MaritalStatus = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("MaritalStatus", this.CurrentLanguage));
            ViewBag.Gender = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("Gender", this.CurrentLanguage));
            ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));

            ViewData.Model = (tEmployees)new BLL.HR.Employee().GetBasicInformation(id).OtherData;

            return PartialView("~/Areas/HR/Views/Employee/BasicInformation.cshtml");
        }

        public ActionResult AddressInformation(int id)
        {
            var employeeAddress = (tEmployeeAddress)new BLL.HR.Employee().GetAddressInformation(id).OtherData;
            ViewBag.Countries = JsonConvert.SerializeObject(new Combos().GetCountries(this.CompanyId, this.CurrentLanguage));
            ViewBag.CitiesT = JsonConvert.SerializeObject(new Combos().GetCities(employeeAddress.CountryIdT, this.CompanyId, this.CurrentLanguage));
            ViewBag.CitiesP = JsonConvert.SerializeObject(new Combos().GetCities(employeeAddress.CountryIdP, this.CompanyId, this.CurrentLanguage));

            ViewData.Model = employeeAddress;

            return PartialView("~/Areas/HR/Views/Employee/AddressInformation.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveAddressInformation(tEmployeeAddress employeeAddress)
        {
            employeeAddress.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveAddressInformation(employeeAddress);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult PassportDetails(int id)
        {
            var employeePassportDetails = (tEmployeePassportDetails)new BLL.HR.Employee().GetPassportDetails(id).OtherData;

            ViewData.Model = employeePassportDetails;

            return PartialView("~/Areas/HR/Views/Employee/PassportDetails.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SavePassportDetails(tEmployeePassportDetails employeePassportDetails)
        {
            employeePassportDetails.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SavePassportDetails(employeePassportDetails);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult IqamaDetails(int id)
        {
            ViewBag.IDTypes = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("IDType", this.CurrentLanguage));
            var employeeIqamaDetails = (tEmployeeIqamaDetails)new BLL.HR.Employee().GetIqamaDetails(id).OtherData;
            ViewData.Model = employeeIqamaDetails;

            return PartialView("~/Areas/HR/Views/Employee/IqamaDetails.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveIqamaDetails(tEmployeeIqamaDetails employeeIqamaDetails)
        {
            employeeIqamaDetails.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveIqamaDetails(employeeIqamaDetails);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult EmergencyDetails(int id)
        {
            var employeeEmergencyDetails = (tEmployeeEmergencyDetails)new BLL.HR.Employee().GetEmergencyDetails(id).OtherData;
            ViewData.Model = employeeEmergencyDetails;

            return PartialView("~/Areas/HR/Views/Employee/EmergencyDetails.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveEmergencyDetails(tEmployeeEmergencyDetails employeeEmergencyDetails)
        {
            employeeEmergencyDetails.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveEmergencyDetails(employeeEmergencyDetails);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult BankDetails(int id)
        {
            var employeeBankDetails = (tEmployeeBankDetails)new BLL.HR.Employee().GetBankDetails(id).OtherData;
            ViewData.Model = employeeBankDetails;

            return PartialView("~/Areas/HR/Views/Employee/BankDetails.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveBankDetails(tEmployeeBankDetails employeeBankDetails)
        {
            employeeBankDetails.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveBankDetails(employeeBankDetails);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult EmploymentDetails(int id)
        {
            ViewBag.ManagementLevels = JsonConvert.SerializeObject(new LookUps().GetSystemLookUpWithCodes("ManagementLevel", this.CurrentLanguage));
            ViewBag.Grades = JsonConvert.SerializeObject(new Combos().GetAllGrades(this.CompanyId, this.CurrentLanguage));
            ViewBag.JobTitles = JsonConvert.SerializeObject(new Combos().GetAllJobTitles(this.CompanyId, this.CurrentLanguage));
            ViewBag.Employees = JsonConvert.SerializeObject(new Combos().GetAllEmployees(this.CompanyId, this.CurrentLanguage));
            var employeeEmploymentDetails = (tEmployeeEmploymentDetails)new BLL.HR.Employee().GetEmploymentDetails(id).OtherData;
            ViewData.Model = employeeEmploymentDetails;

            return PartialView("~/Areas/HR/Views/Employee/EmploymentDetails.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public string SaveEmploymentDetails(tEmployeeEmploymentDetails employeeEmploymentDetails)
        {
            employeeEmploymentDetails.UserId = this.UserId;

            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveEmploymentDetails(employeeEmploymentDetails);

            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult EmployeeDocuments(int id)
        {
            ViewBag.JSONDocuments = JsonConvert.SerializeObject(new BLL.HR.Employee().GetEmployeeDocuments(id).OtherData);
            ViewBag.DocumentTypes = JsonConvert.SerializeObject(new Combos().GetAllDocumentTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.EmployeeId = id;

            return PartialView("~/Areas/HR/Views/Employee/Documents.cshtml");
        }

        [HttpPost]
        public string SaveEmployeeDocuments(List<tEmployeeDocuments> employeeDocuments,int employeeId)
        {
            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveEmployeeDocuments(employeeDocuments,employeeId,this.UserId);
            employeeDocuments = (List<tEmployeeDocuments>)queryResult.OtherData1;
            foreach (tEmployeeDocuments employeeDocument in employeeDocuments.Where(q => q.New))
            {
                FileInfo ofile = new FileInfo(Path.Combine(Server.MapPath("~/UserFiles"), employeeDocument.DocumentPath));
                string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(), "EmployeeDocuments");
                string fileName = "ED_" + queryResult.RecordId + "_" + employeeDocument.EDID+"_" + Common.Settings.GetUniqueRandomNumber() + "." + employeeDocument.DocumentPath.Split('.')[1];
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);
                ofile.MoveTo(Path.Combine(destinationPath, fileName));
                employeeDocument.DocumentPath = Path.Combine(@"\CompanyFiles", this.CompanyId.ToString(), "EmployeeDocuments", fileName).Replace("~", "");
            }
            employeeBLL.SaveEmployeeDocumentPath(employeeDocuments, employeeId, this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult SalaryDetails(int id)
        {
            ViewBag.SalaryTypes = JsonConvert.SerializeObject(new Combos().GetAllSalaryTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.JSONSalaryDetails = JsonConvert.SerializeObject(new BLL.HR.Employee().GetSalaryDetails(id).OtherData);
            ViewBag.EmployeeId = id;

            return PartialView("~/Areas/HR/Views/Employee/SalaryDetails.cshtml");
        }

        [HttpPost]
        public string SaveSalaryDetails(List<tEmployeeSalaryDetails> employeeSalaryDetails, int employeeId)
        {
            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveSalaryDetails(employeeSalaryDetails, employeeId, this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public ActionResult LeaveDetails(int id)
        {
            ViewBag.LeaveTypes = JsonConvert.SerializeObject(new Combos().GetAllLeaveTypes(this.CompanyId, this.CurrentLanguage));
            ViewBag.JSONLeaveDetails = JsonConvert.SerializeObject(new BLL.HR.Employee().GetLeaveDetails(id).OtherData);
            ViewBag.EmployeeId = id;

            return PartialView("~/Areas/HR/Views/Employee/LeaveDetails.cshtml");
        }

        [HttpPost]
        public string SaveLeaveDetails(List<tEmployeeLeaveDetails> employeeLeaveDetails, int employeeId)
        {
            Employee employeeBLL = new Employee();
            QueryResult queryResult = employeeBLL.SaveLeaveDetails(employeeLeaveDetails, employeeId, this.UserId);
            return JsonConvert.SerializeObject(queryResult);
        }

        public string ExportEmployeeToPDF(int id)
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Invoice_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                //queryResult = new BLL.Sales.SalesOrder().GetDataById(id);
                
                PDFGenerator pdfGenerator = new PDFGenerator(PDFGenerator.Language.English);
                if (this.CurrentLanguage == "ar")
                {
                    pdfGenerator = new PDFGenerator(PDFGenerator.Language.Arabic);
                }

                List<TableRow> tableRows = new List<TableRow>();
                List<InfoRow> infoRows = GetBasicInformationInfoRows(id);
                infoRows = GetAddressInformationInfoRows(infoRows,id);
                infoRows = GetEmergencyInformationInfoRows(infoRows, id);
                infoRows = GetEmploymentDetailsInfoRows(infoRows, id);
                infoRows = GetBankDetailsInfoRows(infoRows, id);
                infoRows = GetSalaryDetailsInfoRows(infoRows, id);
                infoRows = GetLeaveDetailsInfoRows(infoRows, id);
                infoRows = GetIqamaDetailsInfoRows(infoRows, id);
                infoRows = GetPassportDetailsInfoRows(infoRows, id);

                string pdfPath = Server.MapPath("~/") + "UserFiles/" + fileName;
                string logoPath = this.GetLogoPath();
                pdfGenerator.GeneratePDF(pdfPath, "Employee Details", PDFGenerator.PageFormat.Potrait, logoPath,
                  this.CompanyName, this.CompanyAddress, "", "Employee Details",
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

        public List<ALNASA.PORTAL.Common.InfoRow> GetBasicInformationInfoRows(int employeeId)
        {
            tEmployees employee = (tEmployees)new BLL.HR.Employee().GetBasicInformation(employeeId).OtherData;
            List<ALNASA.PORTAL.Common.InfoRow> rows = new List<ALNASA.PORTAL.Common.InfoRow>();
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.BasicInformaiton;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.EmployeeCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.EmployeeCode;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.CardNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.CardNumber;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.EmployeeName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 490;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.FirstNameEn + ' ' + employee.LastNameEn;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.FatherName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.FatherName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.MotherName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.MotherName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.MaritalStatus;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.MaritalStatusText.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.SpouseName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.SpouseName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //5th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Religion;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Religion.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.DateOfBirth;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.DateOfBirth;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //6th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.NationalityId;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Nationality.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.GenderId;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Gender.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetAddressInformationInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeeAddress employee = (tEmployeeAddress)new BLL.HR.Employee().GetAddressInformation(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Temporary Address";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Address;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 490;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.AddressT;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            
            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Country;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.CountryT.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.State;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.StateNameT;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.City;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.CityT.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.PinCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PinCodeT.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Phone;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PhoneT.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Email;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.EmailT;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //5th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Longitude;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.LongitudeT.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Latitude;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.LatitudeT;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Permanent Address";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Address;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 490;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.AddressP;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Country;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.CountryP.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.State;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.StateNameP;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.City;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.CityP.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.PinCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PinCodeP.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //4th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Phone;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PhoneP.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Email;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.EmailP;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //5th row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Longitude;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.LongitudeP.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Latitude;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.LatitudeP;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetEmergencyInformationInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeeEmergencyDetails employee = (tEmployeeEmergencyDetails)new BLL.HR.Employee().GetEmergencyDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Emergency Information";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Name;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Name;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Phone;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Phone;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Relation;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Relation.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Email;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Email;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.MobileNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.MobileNo.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetEmploymentDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeeEmploymentDetails employee = (tEmployeeEmploymentDetails)new BLL.HR.Employee().GetEmploymentDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.OfficialInformation;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.JoiningDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.JoiningDate;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.ConfirmationDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.ConfirmationDate;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.ProbationMonths;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.ProbationMonths.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.NoticeDays;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.NoticeDays.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.JobTitle;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.JobTitle.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.ReportingTo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.ReportingTo.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Grade;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Grade.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.ManagementLevel;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.ManagementLevel.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);
            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetBankDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeeBankDetails employee = (tEmployeeBankDetails)new BLL.HR.Employee().GetBankDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Bank Details";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.BankName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.BankName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IFSCCode;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IFSCCode;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Branch;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.Branch.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.AccountHolderName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.AccountHolderName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.AccountNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.AccountNo.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18*3;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetSalaryDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            List<tEmployeeSalaryDetails> employeeSalaryDetails = (List<tEmployeeSalaryDetails>)new BLL.HR.Employee().GetSalaryDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text =Labels_HR.SalaryStructure;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.SLNO;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 410;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.SalaryType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 125;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Amount;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            foreach (tEmployeeSalaryDetails salaryDetail in employeeSalaryDetails) {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salaryDetail.SLNO.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 410;
                column.Height = 18;
                column.Padding = 5;
                column.Text = salaryDetail.SalaryType;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 125;
                column.Height = 18;
                column.Padding = 5;
                column.Text = Common.Settings.ConvertTo2DecimalPlaces(salaryDetail.Amount.ToString()).ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                rows.Add(row);
            }

            

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetLeaveDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            List<tEmployeeLeaveDetails> employeeLeaveDetails = (List<tEmployeeLeaveDetails>)new BLL.HR.Employee().GetLeaveDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.LeavePolicy;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 50;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.SLNO;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 410;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.LeaveType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 125;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.Days;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            rows.Add(row);

            foreach (tEmployeeLeaveDetails leaveDetail in employeeLeaveDetails)
            {
                row = new ALNASA.PORTAL.Common.InfoRow();

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 50;
                column.Height = 18;
                column.Padding = 5;
                column.Text = leaveDetail.SLNO.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 410;
                column.Height = 18;
                column.Padding = 5;
                column.Text = leaveDetail.LeaveType;
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                row.Columns.Add(column);

                column = new ALNASA.PORTAL.Common.InfoColumn();
                column.Width = 125;
                column.Height = 18;
                column.Padding = 5;
                column.Text = leaveDetail.Days.ToString();
                column.Header = false;
                column.Border = true;
                column.Fill = false;
                if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
                else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
                row.Columns.Add(column);

                rows.Add(row);
            }

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetIqamaDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeeIqamaDetails employee = (tEmployeeIqamaDetails)new BLL.HR.Employee().GetIqamaDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = "Iqama Details";
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IDType;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IDType.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.SponsorName;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.SponsorName;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IDNumber;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IDNumber.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IDPosition;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IDPosition;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //3rd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IDExpiryDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IDExpiryDate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IDIssuingCity;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IDIssuingCity;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18 * 3;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }

        public List<ALNASA.PORTAL.Common.InfoRow> GetPassportDetailsInfoRows(List<ALNASA.PORTAL.Common.InfoRow> rows, int employeeId)
        {
            tEmployeePassportDetails employee = (tEmployeePassportDetails)new BLL.HR.Employee().GetPassportDetails(employeeId).OtherData;
            ALNASA.PORTAL.Common.InfoRow row = new ALNASA.PORTAL.Common.InfoRow();
            ALNASA.PORTAL.Common.InfoColumn column = new ALNASA.PORTAL.Common.InfoColumn();
            //header row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 585;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.PassportDetails;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            rows.Add(row);

            //1st row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.PassportNo;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PassportNo.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.PlaceOfIssue;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.PlaceOfIssue;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);

            //2nd row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 95;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.IssuedDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.IssuedDate.ToString();
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 90;
            column.Height = 18;
            column.Padding = 5;
            column.Text = Labels_HR.ExpiryDate;
            column.Header = true;
            column.Border = true;
            column.Fill = true;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 200;
            column.Height = 18;
            column.Padding = 5;
            column.Text = employee.ExpiryDate;
            column.Header = false;
            column.Border = true;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);


            rows.Add(row);


            //empty row
            row = new ALNASA.PORTAL.Common.InfoRow();

            column = new ALNASA.PORTAL.Common.InfoColumn();
            column.Width = 290;
            column.Height = 18 * 3;
            column.Padding = 5;
            column.Text = "";
            column.Header = false;
            column.Border = false;
            column.Fill = false;
            if (this.CurrentLanguage == "en") column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Left;
            else column.Alignment = ALNASA.PORTAL.Common.InfoColumn.TextAlignment.Right;
            row.Columns.Add(column);
            rows.Add(row);

            return rows;
        }


        public string ExportEmployeeListToPDF()
        {
            this.DeleteExistingFiles(Server.MapPath("~/") + "UserFiles");
            Random random = new Random();
            string fileName = "Employee_" + this.UserId + "_" + random.Next(9999) + ".pdf";
            string filePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            DataSet oDs = new DataSet();
            string datetimeNow = DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year + " " + DateTime.Now.ToShortTimeString();
            QueryResult queryResult = new QueryResult();
            try
            {
                GridParram gridParram = new GridParram();
                gridParram.FunctionDetails = "[HR].[Fn_tEmployees_SellAll](" + this.CompanyId + ",'" +this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " EmployeeId asc";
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
                pdfGenerator.GeneratePDF(pdfPath, "Categorys", PDFGenerator.PageFormat.Landscape, logoPath,
                   this.CompanyName, this.CompanyAddress, "", "Categorys",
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
            oPDFColumn.Width = 100;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.EmployeeCode;
            oPDFColumn.DataField = "EmployeeCode";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 260;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.EmployeeName;
            oPDFColumn.DataField = "EmployeeName";
            if (this.CurrentLanguage == "en")
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Left;
            else
                oPDFColumn.Alignment = PDFColumn.TextAlignment.Right;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.DateOfBirth;
            oPDFColumn.DataField = "DateOfBirth";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 120;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.NationalityId;
            oPDFColumn.DataField = "Nationality";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.BloodGroupId;
            oPDFColumn.DataField = "BloodGroup";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.GenderId;
            oPDFColumn.DataField = "Gender";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.Religion;
            oPDFColumn.DataField = "Religion";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            oPDFColumn = new PDFColumn();
            oPDFColumn.Width = 70;
            oPDFColumn.Height = 18;
            oPDFColumn.Padding = 4;
            oPDFColumn.Value = BOL.Resources.Labels_HR.MaritalStatus;
            oPDFColumn.DataField = "MaritalStatusText";
            oPDFColumn.Alignment = PDFColumn.TextAlignment.Center;
            row.Columns.Add(oPDFColumn);

            rows.Add(row);
            return rows;
        }

        public string ExportEmployeeListToEXCEL()
        {
            Random random = new Random();
            string fileName = "Employee_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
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
                gridParram.FunctionDetails = "[HR].[Fn_tEmployees_SellAll](" + this.CompanyId + ",'" + this.CurrentLanguage + "')";
                gridParram.StartIndex = 0;
                gridParram.EndIndex = 2000;
                gridParram.OrderByColumn = " EmployeeId asc";
                gridParram.WhereColumn = "";
                gridParram.SearchValue = "";
                gridParram.Flag = 1;

                oDt = new Company().GetDataForGrid(gridParram).Tables[0];
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column =  new ExcelColumn(Labels_HR.EmployeeCode, "EmployeeCode", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.EmployeeName, "EmployeeName", 40, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.DateOfBirth, "DateOfBirth", 15, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.NationalityId, "Nationality", 30, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.BloodGroupId, "BloodGroup", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.Religion, "Religion", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels_HR.MaritalStatus, "MaritalStatusText", 20, ExcelColumn.TextAlignment.Center);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, this.CompanyAddress, "Employee List", "");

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