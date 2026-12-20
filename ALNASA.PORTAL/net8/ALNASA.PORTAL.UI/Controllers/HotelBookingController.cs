using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
#if NETCOREAPP || NET8_0_OR_GREATER
using Microsoft.AspNetCore.Mvc;
#else
using System.Web.Mvc;
#endif

namespace ALNASA.PORTAL.UI.Controllers
{
    public class HotelBookingController : Controller
    {
        // GET: HotelBooking
        public ActionResult Index()
        {
            return View();
        }
    }
}
