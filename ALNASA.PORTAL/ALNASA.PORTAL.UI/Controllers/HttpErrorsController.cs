using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class HttpErrorsController : Controller
    {
        // GET: HttpErrors
        public new ActionResult NotFound()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            return View();
        }

        public ActionResult CustomerErrors(string errorMessage)
        {
            ViewBag.ErrorMessage = errorMessage;
            return View();
        }

        public ActionResult LastAppError()
        {
            if (HttpContext.Items["ErrorMesage"] != null)
            {
                ViewBag.ErrorMessage = HttpContext.Items["ErrorMesage"].ToString();
            }
            else {
                ViewBag.ErrorMessage = "no errors";
            }
            return View();
        }
    }
}