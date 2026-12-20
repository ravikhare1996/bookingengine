using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ALNASA.PORTAL.UI.Controllers
{
    public class ModifySearchController : Controller
    {
        // Keep legacy bookmarks on the maintained, gateway-backed search form.
        public ActionResult ModifySearch()
        {
            return Redirect(Url.Action("ShowFlight", "ShowFlight") + Request.Url.Query);
        }
    }
}
