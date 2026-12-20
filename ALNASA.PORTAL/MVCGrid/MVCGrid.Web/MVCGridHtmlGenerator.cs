using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Web;
using MVCGrid.Interfaces;
using MVCGrid.Models;
using MVCGrid.Utility;

namespace MVCGrid.Web;

internal class MVCGridHtmlGenerator
{
	private const string RenderLoadingDivSettingName = "RenderLoadingDiv";

	internal static string GenerateClientDataTransferHtml(GridContext gridContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<div id='MVCGrid_{0}_ContextJsonData' style='display: none;'>", gridContext.GridName);
		stringBuilder.Append("{");
		stringBuilder.AppendFormat("\"name\": \"{0}\"", HttpUtility.JavaScriptStringEncode(gridContext.GridName));
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"sortColumn\": \"{0}\"", HttpUtility.JavaScriptStringEncode(gridContext.QueryOptions.SortColumnName));
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"sortDirection\": \"{0}\"", gridContext.QueryOptions.SortDirection);
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"itemsPerPage\": {0}", gridContext.QueryOptions.ItemsPerPage.HasValue ? gridContext.QueryOptions.ItemsPerPage.ToString() : "\"\"");
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"pageNumber\": {0}", gridContext.QueryOptions.PageIndex.HasValue ? (gridContext.QueryOptions.PageIndex + 1).ToString() : "\"\"");
		stringBuilder.Append(",");
		stringBuilder.Append("\"columnVisibility\": {");
		stringBuilder.Append(GenerateClientJsonVisibility(gridContext));
		stringBuilder.Append("}");
		stringBuilder.Append(",");
		stringBuilder.Append("\"filters\": {");
		stringBuilder.Append(GenerateClientJsonFilter(gridContext));
		stringBuilder.Append("}");
		stringBuilder.Append(",");
		stringBuilder.Append("\"additionalQueryOptions\": {");
		stringBuilder.Append(GenerateClientJsonAdditional(gridContext));
		stringBuilder.Append("}");
		stringBuilder.Append("}");
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}

	private static string GenerateClientJsonVisibility(GridContext gridContext)
	{
		IEnumerable<IMVCGridColumn> columns = gridContext.GridDefinition.GetColumns();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ColumnVisibility cv in gridContext.QueryOptions.ColumnVisibility)
		{
			IMVCGridColumn iMVCGridColumn = columns.SingleOrDefault((IMVCGridColumn p) => p.ColumnName == cv.ColumnName);
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("\"{0}\": {{", cv.ColumnName);
			stringBuilder.AppendFormat("\"{0}\": \"{1}\"", "headerText", HttpUtility.JavaScriptStringEncode(iMVCGridColumn.HeaderText));
			stringBuilder.Append(",");
			stringBuilder.AppendFormat("\"{0}\": {1}", "visible", cv.Visible.ToString().ToLower());
			stringBuilder.Append(",");
			stringBuilder.AppendFormat("\"{0}\": {1}", "allow", iMVCGridColumn.AllowChangeVisibility.ToString().ToLower());
			stringBuilder.Append("}");
		}
		return stringBuilder.ToString();
	}

	private static string GenerateClientJsonAdditional(GridContext gridContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string additionalQueryOptionName in gridContext.GridDefinition.AdditionalQueryOptionNames)
		{
			string value = "";
			if (gridContext.QueryOptions.AdditionalQueryOptions.ContainsKey(additionalQueryOptionName))
			{
				value = gridContext.QueryOptions.AdditionalQueryOptions[additionalQueryOptionName];
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("\"{0}\": \"{1}\"", additionalQueryOptionName, HttpUtility.JavaScriptStringEncode(value));
		}
		return stringBuilder.ToString();
	}

	private static string GenerateClientJsonFilter(GridContext gridContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerable<IMVCGridColumn> enumerable = from p in gridContext.GridDefinition.GetColumns()
			where p.EnableFiltering
			select p;
		foreach (IMVCGridColumn item in enumerable)
		{
			string value = "";
			if (gridContext.QueryOptions.Filters.ContainsKey(item.ColumnName))
			{
				value = gridContext.QueryOptions.Filters[item.ColumnName];
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("\"{0}\": \"{1}\"", item.ColumnName, HttpUtility.JavaScriptStringEncode(value));
		}
		return stringBuilder.ToString();
	}

	internal static string GenerateBasePageHtml(string gridName, IMVCGridDefinition def, object pageParameters)
	{
		string arg = GenerateClientDefinitionJson(gridName, def, pageParameters);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<div id='{0}' class='{1}'>", HtmlUtility.GetContainerHtmlId(gridName), "MVCGridContainer");
		stringBuilder.AppendFormat("<input type='hidden' name='MVCGridName' value='{0}' />", gridName);
		stringBuilder.AppendFormat("<div id='MVCGrid_{0}_JsonData' style='display: none'>{1}</div>", gridName, arg);
		stringBuilder.AppendFormat("<div id='MVCGrid_ErrorMessage_{0}' style='display: none;'>", gridName);
		if (string.IsNullOrWhiteSpace(def.ErrorMessageHtml))
		{
			stringBuilder.Append("An error has occured.");
		}
		else
		{
			stringBuilder.Append(def.ErrorMessageHtml);
		}
		stringBuilder.Append("</div>");
		if (def.GetAdditionalSetting("RenderLoadingDiv", defaultValue: true))
		{
			stringBuilder.AppendFormat("<div id='MVCGrid_Loading_{0}' class='text-center' style='visibility: hidden'>", gridName);
			stringBuilder.AppendFormat("&nbsp;&nbsp;&nbsp;<img src='{0}/ajaxloader.gif' alt='Processing' style='width: 15px; height: 15px;' />", HtmlUtility.GetHandlerPath());
			stringBuilder.Append("Processing...");
			stringBuilder.Append("</div>");
		}
		stringBuilder.AppendFormat("<div id='{0}'>", HtmlUtility.GetTableHolderHtmlId(gridName));
		stringBuilder.Append("%%PRELOAD%%");
		stringBuilder.Append("</div>");
		stringBuilder.AppendLine("</div>");
		return stringBuilder.ToString();
	}

	private static string GenerateJsonPageParameters(object pageParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (pageParameters != null)
		{
			foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(pageParameters))
			{
				object value = property.GetValue(pageParameters);
				dictionary.Add(property.Name, value.ToString());
			}
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string value2 = item.Value;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("\"{0}\": \"{1}\"", item.Key, HttpUtility.JavaScriptStringEncode(value2));
		}
		return stringBuilder.ToString();
	}

	private static string GenerateClientDefinitionJson(string gridName, IMVCGridDefinition def, object pageParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.AppendFormat("\"name\": \"{0}\"", gridName);
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"qsPrefix\": \"{0}\"", def.QueryStringPrefix);
		stringBuilder.Append(",");
		bool flag = def.PreloadData;
		if (!def.QueryOnPageLoad)
		{
			flag = true;
		}
		stringBuilder.AppendFormat("\"preloaded\": {0}", flag.ToString().ToLower());
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"clientLoading\": \"{0}\"", def.ClientSideLoadingMessageFunctionName);
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"clientLoadingComplete\": \"{0}\"", def.ClientSideLoadingCompleteFunctionName);
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("\"renderingMode\": \"{0}\"", def.RenderingMode.ToString().ToLower());
		stringBuilder.Append(",");
		stringBuilder.Append("\"pageParameters\": {");
		stringBuilder.Append(GenerateJsonPageParameters(pageParameters));
		stringBuilder.Append("}");
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
