using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace ALNASA.PORTAL.UI
{
    public class ExceptionHandler : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            Log(filterContext);
            var path = filterContext.HttpContext.Request.Path;
            if (path.StartsWithSegments("/api") ||
                path.StartsWithSegments("/FlightGateway") ||
                filterContext.HttpContext.Request.Headers["Accept"].ToString().Contains("application/json") ||
                string.Equals(filterContext.HttpContext.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            {
                filterContext.ExceptionHandled = true;
                filterContext.HttpContext.Response.StatusCode = 500;
                filterContext.Result = new JsonResult(new
                {
                    success = false,
                    message = filterContext.Exception.Message
                });
                return;
            }
            filterContext.ExceptionHandled = true;
            filterContext.Result = new RedirectResult("/Account/Error");
        }

        private void Log(ExceptionContext filterContext)
        {
            try
            {
                Exception exception = filterContext.Exception;
                RouteData routeData = filterContext.RouteData;
                var controllerName = routeData?.Values["controller"]?.ToString() ?? "Unknown";
                var actionName = routeData?.Values["action"]?.ToString() ?? "Unknown";
                var message = exception?.Message?.ToString() ?? "Unknown error";
                var stackTrace = exception?.StackTrace?.ToString() ?? "";

                new BLL.Admin.Account().ErrorLog(controllerName, actionName, message, stackTrace);
                
            }
            catch(Exception) { }
        }


    }
}