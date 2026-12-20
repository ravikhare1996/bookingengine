using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ALNASA.PORTAL.UI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            //filters.Add(new LogException());
            //to redirect to error page
            //filters.Add(new HandleErrorAttribute() { View = "Error" });
            //to log the exception to db
            filters.Add(new ExceptionHandler());
        }
    }
}