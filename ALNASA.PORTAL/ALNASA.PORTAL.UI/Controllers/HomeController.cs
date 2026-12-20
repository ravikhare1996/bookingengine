using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.BLL;
using Newtonsoft.Json;
using System.IO;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Resources;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Index()
        {
            if (!Request.IsAjaxRequest())
            {
                DataSet oDs = new BLL.Admin.Account().GetUserCompleteInfo(this.UserId, this.CurrentLanguage);
                ViewBag.UserId = this.UserId;
                //Update Session
                if (oDs.Tables[0].Rows.Count > 0)
                {
                    Session["UserRoleId"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["UserRoleId"].ToString());
                    Session["Module"] = oDs.Tables[0].Rows[0]["Module"].ToString();
                    Session["UserName"] = Convert.ToString(oDs.Tables[0].Rows[0]["UserName"].ToString());
                    Session["UserFullName"] = Convert.ToString(oDs.Tables[0].Rows[0]["UserFullName"].ToString());
                    Session["CompanyName"] = Convert.ToString(oDs.Tables[0].Rows[0]["CompanyName"].ToString());
                    Session["VatNo"] = Convert.ToString(oDs.Tables[0].Rows[0]["VatGSTNo"].ToString());
                    Session["CompanyAddress"] = Convert.ToString(oDs.Tables[0].Rows[0]["CompanyAddress"].ToString());
                    Session["CompanyId"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["CompanyId"].ToString());
                    Session["StateId"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["StateId"].ToString());
                    Session["NoOfChartLevels"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["NoOfChartLevels"].ToString());
                    Session["AutoLogOutMins"] = "20";//Convert.ToInt32(oDs.Tables[0].Rows[0]["AutoLogOutMins"].ToString());
                    Session["FinYearId"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["FinYearId"].ToString());
                    Session["ChartLevel"] = Convert.ToInt32(oDs.Tables[0].Rows[0]["NoOfChartLevels"].ToString());
                    Session["FinStartDate"] = oDs.Tables[0].Rows[0]["FinStartDate"].ToString();
                    Session["FinEndDate"] = oDs.Tables[0].Rows[0]["FinEndDate"].ToString();
                    Session["VATorGST"] = oDs.Tables[0].Rows[0]["VATorGST"].ToString();
                    Session["VatPercent"] = oDs.Tables[0].Rows[0]["VatPercent"].ToString();
                    Session["UserPrivileges"] = oDs.Tables[2].ToList<UserPrivileges>();
                    Session["UserType"] = oDs.Tables[0].Rows[0]["UserType"].ToString();
                    Session["ReferenceId"] = oDs.Tables[0].Rows[0]["ReferenceId"].ToString();
                    Session["DashboardMenu"] = oDs.Tables[0].Rows[0]["Dashboard"].ToString();
                    Session["Currency"] = oDs.Tables[0].Rows[0]["Currency"].ToString();
                    Session["ReferenceId"] = oDs.Tables[0].Rows[0]["ReferenceId"].ToString();

                    ViewBag.CompanyId = this.CompanyId;

                    ViewBag.UserTheme = oDs.Tables[0].Rows[0]["UserTheme"].ToString()+".css"; 
                }
                else
                {
                    tUsers user = (tUsers)new BLL.Admin.User().GetDataById(this.UserId).OtherData;
                    Session["UserName"] = user.UserName;
                    Session["UserFullName"] = user.UserName;
                    Session["CompanyName"] = user.UserName;
                    Session["AutoLogOutMins"] = "20";
                    ViewBag.CompanyId = 0;
                    Session["DashboardMenu"] = "Empty";
                }
                ViewBag.Language = this.CurrentLanguage;
                ViewBag.UserName = this.UserName;
                ViewBag.UserFullName = this.UserFullName;
                ViewBag.CompanyName = this.CompanyName;
                ViewBag.AutoLogOutMins = this.AutoLogOutMins;
                ViewBag.SessionId = Session["SessionId"].ToString();

                ViewBag.UserType = this.UserType;
                if (oDs.Tables.Count >= 2)
                {
                    //ViewBag.MenuGroups = oDs.Tables[1];
                    DataTable oDt = oDs.Tables[1].Clone();
                    oDt.Columns.Add("HasSubMenu");
                    foreach (DataRow oDr in oDs.Tables[1].Rows)
                    {
                        if (oDs.Tables[2].Select("MenuGroup=" + oDr["MenuGroupId"].ToString()).Count() > 0)
                        {
                            oDt.ImportRow(oDr);
                            oDt.Rows[oDt.Rows.Count - 1]["HasSubMenu"] = "no";
                        }
                        else {
                            foreach (DataRow oDr1 in oDs.Tables[1].Select("ParentGroup="+ oDr["MenuGroupId"].ToString()))
                            {
                                if (oDs.Tables[2].Select("MenuGroup=" + oDr1["MenuGroupId"].ToString()).Count() > 0)
                                {
                                    oDt.ImportRow(oDr);
                                    oDt.Rows[oDt.Rows.Count - 1]["HasSubMenu"] = "yes";
                                    break;
                                }
                            }
                        }
                    }
                    ViewBag.MenuGroups = oDt;
                    ViewBag.Menus = oDs.Tables[2];
                }
                else {
                    ViewBag.MenuGroups = new DataTable();
                    ViewBag.Menus = new DataTable();
                }

                ViewBag.Dashboard = this.DashboardMenu;
                ViewBag.UmrahChartData = new BLL.Admin.Account().UmrahDashboard(this.CompanyId);
                ViewBag.AgentChartData = new BLL.Admin.Account().AgentDashboard(Convert.ToInt32(this.ReferenceId));
                ViewBag.TransportChartData = new BLL.Admin.Account().TransportDashboard(Convert.ToInt32(this.ReferenceId));
                this.DeleteExistingFiles(Path.Combine(Server.MapPath("~/UserFiles")));


                string destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString());
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);

                destinationPath = Path.Combine(Server.MapPath("~/CompanyFiles"), this.CompanyId.ToString(),"Customers");
                if (!Directory.Exists(destinationPath)) Directory.CreateDirectory(destinationPath);

                ViewBag.Module = this.Module;
                if (this.Module.ToString().ToLower() == "agent")
                {
                    DataTable oDt = new BLL.Portal.Representative().GetRepresentativesByAgent(Convert.ToInt32( this.ReferenceId)).Tables[0];
                    ViewBag.Representatives = oDt;
                    oDt = new BLL.Portal.Agent().GetAgentBalance(Convert.ToInt32(this.ReferenceId));
                    ViewBag.CashBalance = Common.Settings.ConvertTo2DecimalPlaces(oDt.Rows[0]["CashBalance"].ToString());
                    ViewBag.CreditBalance = Common.Settings.ConvertTo2DecimalPlaces(oDt.Rows[0]["CreditBalance"].ToString());
                }
            }
            return View();
        }

        public ActionResult Dashboard()
        {
            ViewBag.Module = this.Module;
            return View();
        }

        public void GenerateExcel()
        {
            //GenerateExcel
            Random random = new Random();
            string fileName = "Country_" + this.UserId + "_" + random.Next(9999) + ".xlsx";
            string FilePath = Server.MapPath("~/") + "UserFiles/" + fileName;
            FileInfo file = new FileInfo(Server.MapPath("~/") + "UserFiles/EmptyExcelFile.xlsx");
            file.CopyTo(FilePath, true);
            QueryResult queryResult = new QueryResult();
            queryResult.OtherData = FilePath;
            DataTable oDt = new BLL.Admin.Country().GetCountries(this.CompanyId, this.CurrentLanguage).Tables[0];
            string logoPath = this.GetLogoPath();
            logoPath = this.GetLogoPath();
            try
            {
                List<ExcelColumn> exportColumns = new List<ExcelColumn>();

                ExcelColumn column = new ExcelColumn(Labels_Sales.SLNO, "SLNO", 30, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.CountryName, "CountryName", 60, ExcelColumn.TextAlignment.Left);
                exportColumns.Add(column);
                column = new ExcelColumn(Labels.Active, "IsActive", 15, ExcelColumn.TextAlignment.Right);
                exportColumns.Add(column);

                ExcelFile.GenerateExcel(FilePath, oDt, exportColumns, this.CompanyName, "", "Country List","");
                queryResult.ErrorNo = 0;

            }
            catch (Exception)
            {
                queryResult.ErrorNo = -1;
            }
            if (queryResult.ErrorNo == 0) queryResult.OtherData = fileName;
            //return JsonConvert.SerializeObject(queryResult);
        }

        public List<InfoRow> GetInfoRow_PaymentReceipt(DataTable oDt)
        {
            List<InfoRow> rows = new List<InfoRow>();
            InfoRow row = new InfoRow();
            InfoColumn column = new InfoColumn();

            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Room No";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["RoomNo"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Receipt No";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            rows.Add(row); column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["ReceiptNo"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Guest Name";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["Guest"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Folio No";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            rows.Add(row); column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["FolioNo"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Payment Date";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["PaymentDate"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Entered On";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            rows.Add(row); column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["EnteredOn"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Pay Method";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["Method"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Amount";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            rows.Add(row); column = new InfoColumn();
            column.Width = 200;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["Amount"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);


            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Remarks";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 500;
            column.Height = 25;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["PaymentDate"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Notice";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 500;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "Receipt Notice";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);


            row = new InfoRow();
            column = new InfoColumn();
            column.Width = 24;
            column.Height = 25;
            column.Padding = 5;
            column.Text = "";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 50;
            column.Padding = 5;
            column.Text = "User";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 200;
            column.Height = 50;
            column.Padding = 5;
            column.Text = oDt.Rows[0]["User"].ToString();
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            column = new InfoColumn();
            column.Width = 80;
            column.Height = 50;
            column.Padding = 5;
            column.Text = "Guest Signature";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);
            rows.Add(row); column = new InfoColumn();
            column.Width = 200;
            column.Height = 50;
            column.Padding = 5;
            column.Text = "Authorised Signatory";
            column.Header = true;
            column.Border = false;
            column.Fill = false;
            column.Alignment = InfoColumn.TextAlignment.Left;
            row.Columns.Add(column);

            return rows;
        }
    }
}
