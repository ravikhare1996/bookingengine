using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace ALNASA.PORTAL.UI
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("{resource}.htm");
            routes.IgnoreRoute("{resource}.html");
            routes.IgnoreRoute("{resource}.js");
            routes.IgnoreRoute("{resource}.css");
            routes.IgnoreRoute("{resource}.bmp");
            routes.IgnoreRoute("{resource}.jpg");
            routes.IgnoreRoute("{resource}.gif");
            routes.IgnoreRoute("{resource}.png");
            routes.IgnoreRoute("{resource}.ico");
            routes.IgnoreRoute("{resource}.pdf");
            routes.IgnoreRoute("{resource}.xml");
            routes.IgnoreRoute("{resource}.txt");
            routes.IgnoreRoute("{resource}.flv");
            routes.IgnoreRoute("{resource}.swf");
            routes.IgnoreRoute("{resource}.zip");
            routes.IgnoreRoute("{resource}.xls");
            routes.IgnoreRoute("{resource}.doc");
            routes.IgnoreRoute("{resource}.aspx/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                namespaces: new []{ "ALNASA.PORTAL.UI.Controllers", "ALNASA.PORTAL.UI.Areas.Finance.Controllers", "ALNASA.PORTAL.UI.Areas.Sales.Controllers", "ALNASA.PORTAL.UI.Areas.Umrah.Controllers", "ALNASA.PORTAL.UI.Areas.HR.Controllers", "ALNASA.PORTAL.UI.Areas.Hotel.Controllers", "ALNASA.PORTAL.UI.Areas.Travel.Controllers", "ALNASA.PORTAL.UI.Areas.Portal.Controllers" },
                defaults: new { controller = "B2C", action = "Home", id = UrlParameter.Optional }
            );



            routes.MapRoute(
                name: "custom1",
                namespaces: new[] { "ALNASA.PORTAL.UI.Controllers", "ALNASA.PORTAL.UI.Areas.Finance.Controllers", "ALNASA.PORTAL.UI.Areas.Sales.Controllers", "ALNASA.PORTAL.UI.Areas.Umrah.Controllers", "ALNASA.PORTAL.UI.Areas.HR.Controllers", "ALNASA.PORTAL.UI.Areas.Hotel.Controllers", "ALNASA.PORTAL.UI.Areas.Travel.Controllers", "ALNASA.PORTAL.UI.Areas.Portal.Controllers" },
                url: "{controller}/{action}/{param1}/{param2}",
                 defaults: new { controller = "HR/Employee", action = "EmployeeDetails" }
            );

            routes.MapRoute(
               name: "NotFound",
               url: "{*url}",
               defaults: new { controller = "HttpErrors", action = "NotFound" }
           );

            
        }
    }
}
