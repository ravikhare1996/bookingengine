using MVCGrid.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BOL.Admin;
using ALNASA.PORTAL.UI.Controllers;

namespace ALNASA.PORTAL.UI.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class FinancialYearController : BaseController
    {

        // GET: Finance/FinancialYear
        public ActionResult FinancialYear()
        {
            //UserPrivileges userPrivilege = this.UserPrivileges.Where(u => u.Action == "FinancialYear").Single();
            ViewBag.Permissions = "1111111111";// userPrivilege.Permissions;
            ViewBag.CompanyId = this.CompanyId;
            return View();
        }
        public ActionResult List()
        {
            return View();
        }
        [HttpPost]
        public string ChangeFinancialYear(int FinYearID)
        {
            DataTable result = new BLL.Finance.Voucher().ChangeFinancialYear(FinYearID);
            if (result.Rows.Count > 0)
            {
                Session["IsClosed"] = result.Rows[0]["IsClosed"].ToString();
                return "success";
            }
            else
            {

                return "failure";
            }

        }
    }
}