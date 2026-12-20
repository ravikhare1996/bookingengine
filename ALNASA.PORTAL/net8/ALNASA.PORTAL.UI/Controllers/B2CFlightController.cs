using Microsoft.AspNetCore.Mvc;

namespace ALNASA.PORTAL.UI.Controllers
{
    // Public page routing only. Supplier operations remain in FlightGateway.
    public class B2CFlightController : Controller
    {
        public ActionResult Search() => View();
        public ActionResult Results() => View();
        public ActionResult Booking() => View();
    }
}
