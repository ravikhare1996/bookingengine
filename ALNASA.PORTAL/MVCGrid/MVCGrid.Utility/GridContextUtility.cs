using Microsoft.AspNetCore.Routing;
using System.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using MVCGrid.Interfaces;
using MVCGrid.Models;
namespace MVCGrid.Utility;
public class GridContextUtility
{
    public static IUrlHelper CreateUrlHelper()
    {
        var core = new HttpContextAccessor().HttpContext ?? throw new System.InvalidOperationException("No active HTTP request.");
        var context = new ActionContext(core, core.GetRouteData(), new ActionDescriptor());
        return core.RequestServices.GetRequiredService<IUrlHelperFactory>().GetUrlHelper(context);
    }
    internal static GridContext Create(System.Web.HttpContext context, string gridName, string language, IMVCGridDefinition grid, QueryOptions options)
    {
        return new GridContext { GridName = gridName, CurrentHttpContext = context, GridDefinition = grid, QueryOptions = options, UrlHelper = CreateUrlHelper(), Language = language };
    }
}
