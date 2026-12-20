using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class BookHotelController : Controller
    {
        // GET: BookHotel
        public ActionResult Index()
        {
            return View();
        }
    }
}