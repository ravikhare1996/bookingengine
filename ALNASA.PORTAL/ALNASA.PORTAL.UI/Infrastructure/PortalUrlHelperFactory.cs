using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;

namespace ALNASA.PORTAL.UI.Infrastructure
{
    // Existing views pass area/controller together, e.g. "Finance/Voucher".
    public sealed class PortalUrlHelperFactory : IUrlHelperFactory
    {
        private readonly UrlHelperFactory _inner = new UrlHelperFactory();
        public IUrlHelper GetUrlHelper(ActionContext context) => new AreaUrlHelper(_inner.GetUrlHelper(context));

        private sealed class AreaUrlHelper : IUrlHelper
        {
            private readonly IUrlHelper _inner;
            public AreaUrlHelper(IUrlHelper inner) { _inner = inner; }
            public ActionContext ActionContext => _inner.ActionContext;
            public string Action(UrlActionContext context)
            {
                var controller = context.Controller;
                if (!string.IsNullOrEmpty(controller) && controller.Contains('/'))
                {
                    var parts = controller.Split('/', 2);
                    var values = new RouteValueDictionary(context.Values) { ["area"] = parts[0] };
                    return _inner.Action(new UrlActionContext { Action = context.Action, Controller = parts[1], Values = values, Fragment = context.Fragment, Host = context.Host, Protocol = context.Protocol });
                }
                return _inner.Action(context);
            }
            public string Content(string path) => _inner.Content(path);
            public bool IsLocalUrl(string url) => _inner.IsLocalUrl(url);
            public string Link(string routeName, object values) => _inner.Link(routeName, values);
            public string RouteUrl(UrlRouteContext context) => _inner.RouteUrl(context);
        }
    }
}
