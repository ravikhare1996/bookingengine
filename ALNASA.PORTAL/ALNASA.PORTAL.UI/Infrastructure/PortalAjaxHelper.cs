using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;
using ALNASA.PORTAL.Common;

namespace ALNASA.PORTAL.UI.Infrastructure
{
    public enum InsertionMode { Replace, InsertBefore, InsertAfter, ReplaceWith }

    public sealed class AjaxOptions
    {
        public string HttpMethod { get; set; }
        public string UpdateTargetId { get; set; }
        public InsertionMode InsertionMode { get; set; }
        public string OnBegin { get; set; }
        public string OnComplete { get; set; }
        public string OnFailure { get; set; }
        public string OnSuccess { get; set; }
        public string Confirm { get; set; }
        public string LoadingElementId { get; set; }
        public int LoadingElementDuration { get; set; }
        public string Url { get; set; }
        public bool AllowCache { get; set; }
    }

    public sealed class PortalAjaxHelper
    {
        private readonly IHtmlHelper _html;
        public PortalAjaxHelper(IHtmlHelper html) { _html = html; }

        private static IDictionary<string,object> Attributes(AjaxOptions options, object attributes)
        {
            var result = new RouteValueDictionary(attributes) { ["data-ajax"] = "true" };
            void Set(string key, string value) { if (!string.IsNullOrEmpty(value)) result[key] = value; }
            Set("data-ajax-method", options.HttpMethod);
            Set("data-ajax-update", string.IsNullOrEmpty(options.UpdateTargetId) ? null : "#" + options.UpdateTargetId);
            Set("data-ajax-mode", options.InsertionMode switch { InsertionMode.InsertBefore => "before", InsertionMode.InsertAfter => "after", InsertionMode.ReplaceWith => "replace-with", _ => "replace" });
            Set("data-ajax-begin", options.OnBegin); Set("data-ajax-complete", options.OnComplete);
            Set("data-ajax-failure", options.OnFailure); Set("data-ajax-success", options.OnSuccess);
            Set("data-ajax-confirm", options.Confirm); Set("data-ajax-loading", string.IsNullOrEmpty(options.LoadingElementId) ? null : "#" + options.LoadingElementId);
            Set("data-ajax-url", options.Url);
            result["data-ajax-cache"] = options.AllowCache ? "true" : "false";
            result["data-ajax-loading-duration"] = options.LoadingElementDuration;
            return result;
        }

        public MvcForm BeginForm(string actionName, string controllerName, AjaxOptions options, object htmlAttributes = null) =>
            _html.BeginForm(actionName, controllerName, null, FormMethod.Post, false, Attributes(options, htmlAttributes));
        public MvcForm BeginForm(string actionName, string controllerName, object routeValues, AjaxOptions options, object htmlAttributes = null) =>
            _html.BeginForm(actionName, controllerName, routeValues, FormMethod.Post, false, Attributes(options, htmlAttributes));
        public IHtmlContent ActionLink(string linkText, string actionName, string controllerName, AjaxOptions options, object htmlAttributes = null) =>
            _html.ActionLink(linkText, actionName, controllerName, null, Attributes(options, htmlAttributes));
        public IHtmlContent ActionLink(string linkText, string actionName, string controllerName, object routeValues, AjaxOptions options, object htmlAttributes = null) =>
            _html.ActionLink(linkText, actionName, controllerName, routeValues, Attributes(options, htmlAttributes));
        public IHtmlContent RawActionLink(string linkText, string actionName, string controllerName, AjaxOptions options, object htmlAttributes = null)
        {
            string marker = Guid.NewGuid().ToString();
            return new HtmlString(Extensions.Render(ActionLink(marker, actionName, controllerName, options, htmlAttributes)).Replace(marker, linkText));
        }
    }
}
