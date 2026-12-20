using System.Globalization;
using System.Web;
using System.Web.SessionState;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ALNASA.PORTAL.UI.Infrastructure
{
    public abstract class PortalRazorPage<TModel> : RazorPage<TModel>
    {
        public HttpSessionState Session => HttpContext.Current.Session;
        public HttpRequest Request => HttpContext.Current.Request;
        public HttpServerUtility Server => HttpContext.Current.Server;

        private IHtmlHelper<TModel> _htmlHelper;
        [Microsoft.AspNetCore.Mvc.Razor.Internal.RazorInject]
        public IHtmlHelper<TModel> HtmlHelper
        {
            get
            {
                if (_htmlHelper == null && ViewContext != null)
                {
                    _htmlHelper = ViewContext.HttpContext.RequestServices.GetService(typeof(IHtmlHelper<TModel>)) as IHtmlHelper<TModel>;
                    (_htmlHelper as IViewContextAware)?.Contextualize(ViewContext);
                }
                return _htmlHelper;
            }
            set => _htmlHelper = value;
        }

        public PortalAjaxHelper Ajax => new PortalAjaxHelper(HtmlHelper);
        public string Culture { get => CultureInfo.CurrentCulture.Name; set => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(value); }
        public string UICulture { get => CultureInfo.CurrentUICulture.Name; set => CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(value); }
    }
}
