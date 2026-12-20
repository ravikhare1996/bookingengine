using System.Web;
using System.Web.SessionState;

namespace ALNASA.PORTAL.UI.Infrastructure
{
    public class PortalController : Microsoft.AspNetCore.Mvc.Controller
    {
        protected new HttpRequest Request => System.Web.HttpContext.Current.Request;
        protected new HttpResponse Response => System.Web.HttpContext.Current.Response;
        protected HttpSessionState Session => System.Web.HttpContext.Current.Session;
        protected HttpServerUtility Server => System.Web.HttpContext.Current.Server;
        protected ObjectResult InternalServerError(System.Exception error) => StatusCode(500, "The server could not process the request.");
    }

    public sealed class PortalStatusCodeResult : ContentResult
    {
        public PortalStatusCodeResult(System.Net.HttpStatusCode statusCode) : this((int)statusCode) { }
        public PortalStatusCodeResult(int statusCode, string description = null)
        {
            StatusCode = statusCode;
            Content = description;
            ContentType = "text/plain";
        }
    }
}
