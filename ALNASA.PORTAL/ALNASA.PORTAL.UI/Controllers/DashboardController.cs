using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using Newtonsoft.Json;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class DashboardController : BaseController
    {
        public ActionResult Dashboard()
        {
            DataSet oDs = new BLL.Charts().GetDashboardData();
            ViewBag.TotalSites = oDs.Tables[0].Rows[0]["TotalSites"];
            ViewBag.MissingRent = oDs.Tables[0].Rows[0]["MissingRent"];
            ViewBag.MissingDocuments = oDs.Tables[0].Rows[0]["MissingDocuments"];
            ViewBag.UserRegistrations = oDs.Tables[0].Rows[0]["UserRegistrations"];
            
            ViewBag.RemarksData = JsonConvert.SerializeObject(oDs.Tables[1]);
            ViewBag.ClosureData = JsonConvert.SerializeObject(oDs.Tables[2]);
            return View();
        }

        public ActionResult AllotmentDashboard()
        {
            //GenerateExcel();
            //ExportPaymentReceiptToPDF(2020);
            ViewBag.Dashboard = this.DashboardMenu;
            ViewBag.Language = this.CurrentLanguage;
            ViewBag.UserType = this.UserType;
            ViewBag.Dashboard = this.DashboardMenu;
            ViewBag.AllotmentTypes = JsonConvert.SerializeObject(new BLL.Combos().GetAllotmentTypes(this.CurrentLanguage));
            ViewBag.Hotels = JsonConvert.SerializeObject(new BLL.Combos().GetHotelsByAllotmentType(0, this.CompanyId, this.CurrentLanguage, 0, 0));
            return View();
        }
    }
}
