using Microsoft.AspNetCore.Mvc;

namespace ALNASA.PORTAL.UI.Controllers
{
    // Public customer-facing hotel page routing. Supplier and engine operations remain in Hotels API.
    public class B2CHotelController : Controller
    {
        public ActionResult Index() => RedirectToAction("Search");
        public ActionResult Search() => View();
        public ActionResult Results() => View();
        public ActionResult Details() => View();
        public ActionResult Booking() => View();
    }
}