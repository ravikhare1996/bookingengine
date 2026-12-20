using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
namespace ALNASA.PORTAL.Common
{
    public static class Extensions
    {
        public static string Right(this string value, int length) => value.Substring(value.Length - length);
        public static HtmlString RawActionLink(this IHtmlHelper html, string text, string action, string controller, object routeData, object attributes)
        {
            var marker = Guid.NewGuid().ToString();
            return new HtmlString(Render(html.ActionLink(marker, action, controller, routeData, attributes)).Replace(marker, text));
        }
        public static HtmlString RenderHtmlAttributes<T>(this IHtmlHelper<T> html, object attributes) => new HtmlString(StringlifyHtmlAttributes(new RouteValueDictionary(attributes)));
        public static HtmlString RawLabelFor<T, TValue>(this IHtmlHelper<T> html, Expression<Func<T, TValue>> expression, object htmlAttributes)
        {
            var model = new ModelExpressionProvider(html.MetadataProvider).CreateModelExpression(html.ViewData, expression);
            var metadata = model.Metadata;
            var label = new TagBuilder("label");
            label.MergeAttributes(new RouteValueDictionary(htmlAttributes));
            label.Attributes["for"] = html.IdFor(expression);
            label.InnerHtml.Append((metadata.DisplayName ?? metadata.PropertyName ?? model.Name) + " : ");
            var required = new TagBuilder("span");
            required.AddCssClass(metadata.IsRequired && metadata.TemplateHint != "checkbox" ? "fa fa-asterisk text-danger" : "fa fa-asterisk text-white");
            label.InnerHtml.AppendHtml(required);
            return new HtmlString(Render(label));
        }
        public static string StringlifyHtmlAttributes(RouteValueDictionary attributes) => string.Join(" ", attributes.Select(p => $"{p.Key}=\"{HtmlEncoder.Default.Encode(Convert.ToString(p.Value) ?? string.Empty)}\""));
        public static string GetErrorMessage(ModelMetadata metadata, string type)
        {
            if (type != "required" || metadata.ContainerType == null || metadata.PropertyName == null) return string.Empty;
            var descriptor = new AssociatedMetadataTypeTypeDescriptionProvider(metadata.ContainerType).GetTypeDescriptor(metadata.ContainerType);
            return descriptor?.GetProperties().Find(metadata.PropertyName, true)?.Attributes.OfType<RequiredAttribute>().FirstOrDefault()?.ErrorMessage ?? string.Empty;
        }
        public static MaxLengthAttribute getMaxLength(ModelMetadata metadata) => metadata.ContainerType?.GetProperty(metadata.PropertyName)?.GetCustomAttributes(false).OfType<MaxLengthAttribute>().FirstOrDefault();
        public static string Render(IHtmlContent content)
        {
            using var writer = new StringWriter();
            content.WriteTo(writer, HtmlEncoder.Default);
            return writer.ToString();
        }
    }
}
