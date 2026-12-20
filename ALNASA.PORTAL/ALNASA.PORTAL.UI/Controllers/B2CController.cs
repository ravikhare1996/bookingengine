using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ALNASA.PORTAL.BOL;
using ALNASA.PORTAL.BLL;
using Newtonsoft.Json;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class B2CController : BaseController
    {
        public ActionResult Home()
        {
            List<ComboData> lstNationalities = new Combos().GetNationalities();
            lstNationalities.Add(new ComboData() { id = "0", text = "Choose a Nationality" });
            ViewBag.Nationalities = JsonConvert.SerializeObject(lstNationalities);
            List<ComboData> lstRooms = new List<ComboData>();
            lstRooms.Add(new ComboData() { id = "0", text = "0" });
            lstRooms.Add(new ComboData() { id = "1", text = "1" });
            lstRooms.Add(new ComboData() { id = "2", text = "2" });
            lstRooms.Add(new ComboData() { id = "3", text = "3" });
            lstRooms.Add(new ComboData() { id = "4", text = "4" });
            lstRooms.Add(new ComboData() { id = "5", text = "5" });
            lstRooms.Add(new ComboData() { id = "6", text = "6" });
            ViewBag.Rooms = JsonConvert.SerializeObject(lstRooms);

            List<ComboData> lstClassTypes = new List<ComboData>();
            lstClassTypes.Add(new ComboData() { id = "0", text = "All Class" });
            lstClassTypes.Add(new ComboData() { id = "1", text = "Economy" });
            lstClassTypes.Add(new ComboData() { id = "2", text = "Premium Economy" });
            lstClassTypes.Add(new ComboData() { id = "3", text = "Business" });
            lstClassTypes.Add(new ComboData() { id = "4", text = "Premium Business" });
            lstClassTypes.Add(new ComboData() { id = "5", text = "First Class" });
            ViewBag.ClassTypes = JsonConvert.SerializeObject(lstClassTypes);

            List<ComboData> lstFlightTypes = new List<ComboData>();
            lstFlightTypes.Add(new ComboData() { id = "0", text = "All Flights" });
            lstFlightTypes.Add(new ComboData() { id = "1", text = "Direct Flight" });
            lstFlightTypes.Add(new ComboData() { id = "2", text = "One Stop Flight" });
            ViewBag.FlightTypes = JsonConvert.SerializeObject(lstFlightTypes);
            return View();
        }

        public ActionResult AboutUs()
        {
            return View();
        }

        public ActionResult ContactUs()
        {
            return View();
        }

        public ActionResult SignUp()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        public string CreateB2CUser(BOL.Portal.tB2CUsers user)
        {
            user.CompanyId = 7;
            return JsonConvert.SerializeObject(new BLL.Portal.B2CUser().Save(user));
        }

        public string CheckB2CUser(string userName, string password)
        {
            QueryResult queryResult = new BLL.Portal.B2CUser().IsValidUser(userName, password);

            if (queryResult.RecordId <= 0)
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = "Invalid UserName/Password";
                return JsonConvert.SerializeObject(queryResult);
            }
            else {
                Session["B2CUserId"] = queryResult.RecordId;
                return JsonConvert.SerializeObject(queryResult);
            }
        }

        public ActionResult ChangePassword()
        {
            if (this.B2CUserId != 0)
            {
                ViewData.Model = new BOL.Admin.ChangePassword();
                return View("~/Views/B2C/ChangePassword.cshtml");
            }
            else {
                return Redirect("/B2C/Home");
            }
        }

        public string UserChangePassword(BOL.Admin.ChangePassword changePassword)
        {
            QueryResult queryResult = new QueryResult();
            if (changePassword.NewPassword == changePassword.ConfirmPassword)
            {
                queryResult = new BLL.Admin.Account().ChangePassword(this.B2CUserId, changePassword.OldPassword, changePassword.ConfirmPassword);
            }
            else
            {
                queryResult.ErrorNo = -1;
                queryResult.ErrorDesc = BOL.Resources.Messages.PasswordMessage;
                queryResult.ErrorFunction = " ALNASA.PORTAL.UI.B2cController.UserChangePassword";
            }
            return JsonConvert.SerializeObject(queryResult);
        }

        public new string SignOut()
        {
            Session.Abandon();
            return "success";
        }

        public ActionResult Dashboard()
        {
            return View();
        }

       
    }
}