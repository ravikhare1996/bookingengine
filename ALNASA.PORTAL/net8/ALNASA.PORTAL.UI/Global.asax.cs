using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


using ALNASA.PORTAL.BLL;
using ALNASA.PORTAL.BLL.Admin;



namespace ALNASA.PORTAL.UI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true;
            ViewEngines.Engines.Clear();
            //to include views from operations project
            RazorViewEngine engine = new RazorViewEngine();
            engine.FileExtensions = new string[] { "cshtml" };
            engine.ViewLocationFormats = new[] { "~/Views/Shared/{0}.cshtml","~/Views/{1}/{0}.cshtml","~/Areas/Finance/Views/{1}/{0}.cshtml", "~/Areas/Sales/Views/{1}/{0}.cshtml", "~/Areas/HR/Views/{1}/{0}.cshtml", "~/Areas/Travel/Views/{1}/{0}.cshtml", };
            engine.PartialViewLocationFormats = engine.ViewLocationFormats;
            //ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(engine);

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            MVCGridConfig.RegisterGrids();
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            //ViewEngines.Engines.Add(new CustomViewEngine());
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
        void Session_Start(object sender, EventArgs e)
        {
            Session["lang"] = ALNASA.PORTAL.UI.Models.Language.GetDefaultLanguage();
            
        }
        public void Session_OnEnd()
        {
            if (Session["SessionId"] != null)
            {
                new Account().Session(2, 0, Session["SessionId"].ToString());
                Session.Abandon();
            }
        }

        protected void Application_EndRequest()
        {
            string url = Context.Request.Url.ToString();
            if (Context.Response.StatusCode == 404)
            {
                Response.Clear();

                var rd = new RouteData();
                //rd.DataTokens["area"] = "AreaName"; // In case controller is in another area
                rd.Values["controller"] = "HttpErrors";
                rd.Values["action"] = "NotFound";

                IController c = new Controllers.HttpErrorsController();
                c.Execute(new RequestContext(new HttpContextWrapper(Context), rd));
            }
            if (Context.Response.StatusCode != 200)
            {
                if (Context.AllErrors != null)
                {
                    Application["ErrorMesage"] =Context.AllErrors[0].ToString();
                }
            }
        }
        //protected void Application_Start()
        //{
        //    GlobalConfiguration.Configure(WebApiConfig.Register);
        //}

    }
}
