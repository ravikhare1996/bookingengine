using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ALNASA.PORTAL.UI
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            //css bundles
            bundles.Add(new StyleBundle("~/Content/css_en").Include(
                "~/content/bootstrap/css/bootstrap.css",
                "~/content/App/CSS/flaticon.css",
                "~/content/App/CSS/layout.css"));

            bundles.Add(new StyleBundle("~/Content/css_ar").Include(
                "~/content/bootstrap/css/bootstrap.ar.css",
                "~/content/App/CSS/flaticon.ar.css",
                "~/content/App/CSS/layout.ar.css"));

            bundles.Add(new StyleBundle("~/Content/css_common").Include(
               "~/Content/app/css/jquery.ui.min.css",
               "~/content/App/CSS/font-awesome.min.css",
               "~/content/App/CSS/skin-blue.min.css",
               "~/content/plugins/select2/select2.css",
               "~/content/plugins/iCheck/all.css",
               "~/Content/app/css/jquery-ui-timepicker-addon.min.css"));

            //script bundles
            bundles.Add(new ScriptBundle("~/Content/script1").Include(
                "~/content/plugins/jQuery/jquery-2.2.3.min.js",
                "~/content/plugins/jQueryUI/jquery-ui.min.js",
                "~/content/bootstrap/js/bootstrap.min.js"));

            bundles.Add(new ScriptBundle("~/Content/script2").Include(
                "~/Content/app/js/jquery.cookie.min.js",
                "~/Content/app/js/singletab.min.js",
                "~/content/plugins/select2/select2.full.min.js",
                "~/content/plugins/iCheck/icheck.min.js",
                "~/content/plugins/fastclick/fastclick.js"));

            bundles.Add(new ScriptBundle("~/Content/script3").Include(
               "~/content/App/JS/tooltip.min.js",
               "~/Content/app/js/common.min.js",
               "~/Content/app/js/jquery.unobtrusive-ajax.min.js",
               "~/Content/app/js/jquery-ui-timepicker-addon.min.js",
               "~/Content/app/js/Chart.bundle.min.js",
               "~/Content/app/js/utils.js"));

        }
    }
}