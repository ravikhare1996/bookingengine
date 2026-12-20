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
    public class ShowFlightListController : Controller
    {
        // GET: ShowFlightList
        public ActionResult ShoFlightList()
        {
            return View();
        }
    }
}