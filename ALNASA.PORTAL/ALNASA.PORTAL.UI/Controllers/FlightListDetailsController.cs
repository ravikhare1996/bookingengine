using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class FlightListDetailsController : Controller
    {
        // GET: FlightListDetails
        public ActionResult FlightListDetails()
        {
            return View();
        }
    }
}