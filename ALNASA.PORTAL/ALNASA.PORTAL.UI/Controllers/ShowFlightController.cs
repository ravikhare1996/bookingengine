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
using ALNASA.PORTAL.BOL.Flight;
using ALNASA.PORTAL.BLL.Flight;


namespace ALNASA.PORTAL.UI.Controllers
{
    public class ShowFlightController : Controller
    {
        // GET: ShowFlight
        public ActionResult ShowFlight()
        
        {
            return View();
        }





        //[System.Web.Http.HttpPost]
        //public ActionResult ShowFlight([FromBody] FlightSearchRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Process the request
        //        return Json(new { success = true, message = "Flight search request processed successfully." });
        //    }
        //    else
        //    {
        //        return Json(new { success = false, message = "Invalid flight search request." });
        //    }
        //}



       // [HttpPost]
       //// [ValidateAntiForgeryToken]
       // public ActionResult ShowFlight(FlightSearchRequest model)
       //{
       //     if (!ModelState.IsValid)
       //         return View(model);

       //    FlightSearchManager bll = new FlightSearchManager();
       //     var flights = bll.SearchFlights(model);

       //     if (!flights.Any())
       //   {
       //         ViewBag.Message = "No flights found matching your criteria.";
       //     }

       //     return View("FlightResults", flights);
       // }


    }
}
