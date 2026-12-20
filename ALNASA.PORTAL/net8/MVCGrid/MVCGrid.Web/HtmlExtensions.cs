using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Engine;
using MVCGrid.Interfaces;

namespace MVCGrid.Web;

public static class HtmlExtensions
{
	public static Microsoft.AspNetCore.Html.IHtmlContent MVCGrid(this IHtmlHelper helper, string name)
	{
		IMVCGridDefinition definitionInterface = MVCGridDefinitionTable.GetDefinitionInterface(name);
		return helper.MVCGrid(name, definitionInterface, null);
	}

	public static Microsoft.AspNetCore.Html.IHtmlContent MVCGrid(this IHtmlHelper helper, string name, object pageParameters)
	{
		IMVCGridDefinition definitionInterface = MVCGridDefinitionTable.GetDefinitionInterface(name);
		return helper.MVCGrid(name, definitionInterface, pageParameters);
	}

	internal static Microsoft.AspNetCore.Html.IHtmlContent MVCGrid(this IHtmlHelper helper, string name, IMVCGridDefinition grid, object pageParameters)
	{
		GridEngine gridEngine = new GridEngine();
		string basePageHtml = gridEngine.GetBasePageHtml(helper, name, "", grid, pageParameters);
		return new Microsoft.AspNetCore.Html.HtmlString(basePageHtml);
	}
}
