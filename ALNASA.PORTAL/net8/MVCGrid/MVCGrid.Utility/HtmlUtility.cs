using System.Collections.Generic;
using System.Text;
using System.Web;
using MVCGrid.Models;

namespace MVCGrid.Utility;

public class HtmlUtility
{
	public const string ContainerCssClass = "MVCGridContainer";

	public static string GetContainerHtmlId(string name)
	{
		return $"MVCGridContainer_{name}";
	}

	public static string GetTableHolderHtmlId(string name)
	{
		return $"MVCGridTableHolder_{name}";
	}

	public static string GetTableHtmlId(string name)
	{
		return $"MVCGridTable_{name}";
	}

	public static string MakeCssClassStirng(HashSet<string> classes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string @class in classes)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" ");
			}
			stringBuilder.Append(@class);
		}
		return stringBuilder.ToString();
	}

	public static string MakeCssClassAttributeStirng(HashSet<string> classes)
	{
		if (classes == null || classes.Count == 0)
		{
			return "";
		}
		return $" class='{MakeCssClassStirng(classes)}'";
	}

	public static string MakeCssClassAttributeStirng(string classString)
	{
		if (string.IsNullOrWhiteSpace(classString))
		{
			return "";
		}
		return $" class='{classString}'";
	}

	public static string MakeGotoPageLink(string gridName, int pageNum)
	{
		return $"MVCGrid.setPage(\"{gridName}\", {pageNum}); return false;";
	}

	public static string MakeSortLink(string gridName, string columnName, SortDirection direction)
	{
		return $"MVCGrid.setSort(\"{gridName}\", \"{columnName}\", \"{direction.ToString()}\"); return false;";
	}

	public static string GetHandlerPath()
	{
		string text = HttpContext.Current.Request.ApplicationPath.TrimEnd('/');
		return text + "/MVCGridHandler.axd";
	}
}
