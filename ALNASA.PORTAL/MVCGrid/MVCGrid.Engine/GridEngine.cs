using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Interfaces;
using MVCGrid.Models;
using MVCGrid.Utility;
using MVCGrid.Web;

namespace MVCGrid.Engine;

public class GridEngine
{
	private static readonly Encoding LocalEncoding = Encoding.UTF8;

	public static IMVCGridRenderingEngine GetRenderingEngine(GridContext gridContext)
	{
		IMVCGridRenderingEngine iMVCGridRenderingEngine = null;
		if (!string.IsNullOrWhiteSpace(gridContext.QueryOptions.RenderingEngineName))
		{
			foreach (ProviderSettings renderingEngine in gridContext.GridDefinition.RenderingEngines)
			{
				if (string.Compare(gridContext.QueryOptions.RenderingEngineName, renderingEngine.Name, ignoreCase: true) == 0)
				{
					string renderingEngineName = gridContext.QueryOptions.RenderingEngineName;
					string type = gridContext.GridDefinition.RenderingEngines[renderingEngineName].Type;
					Type type2 = Type.GetType(type, throwOnError: true);
					iMVCGridRenderingEngine = (IMVCGridRenderingEngine)Activator.CreateInstance(type2, nonPublic: true);
				}
			}
		}
		if (iMVCGridRenderingEngine == null)
		{
			iMVCGridRenderingEngine = GetRenderingEngineInternal(gridContext.GridDefinition);
		}
		return iMVCGridRenderingEngine;
	}

	internal static IMVCGridRenderingEngine GetRenderingEngineInternal(IMVCGridDefinition gridDefinition)
	{
		string defaultRenderingEngineName = gridDefinition.DefaultRenderingEngineName;
		if (gridDefinition.RenderingEngines[defaultRenderingEngineName] == null)
		{
			throw new ConfigurationErrorsException($"The requested default rendering engine '{defaultRenderingEngineName}' was not found.");
		}
		string type = gridDefinition.RenderingEngines[defaultRenderingEngineName].Type;
		Type type2 = Type.GetType(type, throwOnError: true);
		return (IMVCGridRenderingEngine)Activator.CreateInstance(type2, nonPublic: true);
	}

	public void Run(IMVCGridRenderingEngine renderingEngine, GridContext gridContext, TextWriter outputStream)
	{
		if (!renderingEngine.AllowsPaging)
		{
			gridContext.QueryOptions.ItemsPerPage = null;
		}
		RenderingModel model = GenerateModel(gridContext);
		renderingEngine.Render(model, gridContext, outputStream);
	}

	public RenderingModel GenerateModel(GridContext gridContext)
	{
		int? totalRecords;
		List<Row> data = ((GridDefinitionBase)gridContext.GridDefinition).GetData(gridContext, out totalRecords);
		if (data.Count == 0 && totalRecords.HasValue && totalRecords.Value > 0)
		{
			gridContext.QueryOptions.PageIndex = 0;
			data = ((GridDefinitionBase)gridContext.GridDefinition).GetData(gridContext, out totalRecords);
		}
		return PrepModel(totalRecords, data, gridContext);
	}

	private RenderingModel PrepModel(int? totalRecords, List<Row> rows, GridContext gridContext)
	{
		RenderingModel renderingModel = new RenderingModel();
		renderingModel.HandlerPath = HtmlUtility.GetHandlerPath();
		renderingModel.TableHtmlId = HtmlUtility.GetTableHtmlId(gridContext.GridName);
		PrepColumns(gridContext, renderingModel);
		renderingModel.Rows = rows;
		if (renderingModel.Rows.Count == 0)
		{
			renderingModel.NoResultsMessage = gridContext.GridDefinition.NoResultsMessage;
		}
		renderingModel.PagingModel = null;
		if (gridContext.QueryOptions.ItemsPerPage.HasValue)
		{
			renderingModel.PagingModel = new PagingModel();
			int value = gridContext.QueryOptions.PageIndex.Value;
			renderingModel.PagingModel.TotalRecords = totalRecords.Value;
			renderingModel.PagingModel.FirstRecord = value * gridContext.QueryOptions.ItemsPerPage.Value + 1;
			renderingModel.PagingModel.LastRecord = renderingModel.PagingModel.FirstRecord + gridContext.QueryOptions.ItemsPerPage.Value - 1;
			if (renderingModel.PagingModel.LastRecord > renderingModel.PagingModel.TotalRecords)
			{
				renderingModel.PagingModel.LastRecord = renderingModel.PagingModel.TotalRecords;
			}
			renderingModel.PagingModel.CurrentPage = value + 1;
			double a = ((double)renderingModel.PagingModel.TotalRecords + 0.0) / ((double)gridContext.QueryOptions.ItemsPerPage.Value + 0.0);
			renderingModel.PagingModel.NumberOfPages = (int)Math.Ceiling(a);
			for (int i = 1; i <= renderingModel.PagingModel.NumberOfPages; i++)
			{
				renderingModel.PagingModel.PageLinks.Add(i, HtmlUtility.MakeGotoPageLink(gridContext.GridName, i));
			}
		}
		renderingModel.ClientDataTransferHtmlBlock = MVCGridHtmlGenerator.GenerateClientDataTransferHtml(gridContext);
		return renderingModel;
	}

	private void PrepColumns(GridContext gridContext, RenderingModel model)
	{
		foreach (IMVCGridColumn visibleColumn in gridContext.GetVisibleColumns())
		{
			Column column = new Column();
			model.Columns.Add(column);
			column.Name = visibleColumn.ColumnName;
			column.HeaderText = visibleColumn.HeaderText;
			column.Width = visibleColumn.ColumnWidth;
			column.TextAlignment = visibleColumn.TextAlignment;
			if (gridContext.GridDefinition.Sorting && visibleColumn.EnableSorting)
			{
				SortDirection sortDirection = SortDirection.Asc;
				SortDirection sortDirection2 = SortDirection.Unspecified;
				if (gridContext.QueryOptions.SortColumnName == visibleColumn.ColumnName && gridContext.QueryOptions.SortDirection == SortDirection.Asc)
				{
					sortDirection2 = SortDirection.Asc;
					sortDirection = SortDirection.Dsc;
				}
				else if (gridContext.QueryOptions.SortColumnName == visibleColumn.ColumnName && gridContext.QueryOptions.SortDirection == SortDirection.Dsc)
				{
					sortDirection2 = SortDirection.Dsc;
					sortDirection = SortDirection.Asc;
				}
				else
				{
					sortDirection2 = SortDirection.Unspecified;
					sortDirection = SortDirection.Dsc;
				}
				column.Onclick = HtmlUtility.MakeSortLink(gridContext.GridName, visibleColumn.ColumnName, sortDirection);
				column.SortIconDirection = sortDirection2;
			}
		}
	}

	public string GetBasePageHtml(IHtmlHelper helper, string gridName, string language, IMVCGridDefinition grid, object pageParameters)
	{
		string newValue = "";
		if (grid.QueryOnPageLoad && grid.PreloadData)
		{
			try
			{
				newValue = RenderPreloadedGridHtml(helper, grid, gridName, language, pageParameters);
			}
			catch (Exception ex)
			{
				if (!ConfigUtility.GetShowErrorDetailsSetting())
				{
					string text = "<div class='alert alert-danger'>";
					text += HttpUtility.HtmlEncode(ex.ToString()).Replace("\r\n", "<br />");
					text += "</div>";
					newValue = text;
				}
				else
				{
					string text2 = "<div class='alert alert-danger'>";
					text2 += HttpUtility.HtmlEncode(ex.ToString()).Replace("\r\n", "<br />");
					text2 += "</div>";
					newValue = text2;
				}
			}
		}
		string text3 = MVCGridHtmlGenerator.GenerateBasePageHtml(gridName, grid, pageParameters);
		text3 = text3.Replace("%%PRELOAD%%", newValue);
		ContainerRenderingModel containerRenderingModel = new ContainerRenderingModel
		{
			InnerHtmlBlock = text3
		};
		return RenderContainerHtml(helper, grid, gridName, containerRenderingModel);
	}

	private static string RenderContainerHtml(IHtmlHelper helper, IMVCGridDefinition grid, string gridName, ContainerRenderingModel containerRenderingModel)
	{
		string text = containerRenderingModel.InnerHtmlBlock;
		switch (grid.RenderingMode)
		{
		case RenderingMode.RenderingEngine:
		{
			IMVCGridRenderingEngine renderingEngineInternal = GetRenderingEngineInternal(grid);
			text = RenderContainerUsingRenderingEngine(grid, containerRenderingModel);
			break;
		}
		case RenderingMode.Controller:
			if (!string.IsNullOrWhiteSpace(grid.ContainerViewPath))
			{
				text = RenderContainerUsingController(grid, helper, containerRenderingModel);
			}
			break;
		default:
			throw new InvalidOperationException();
		}
		if (!text.Contains(containerRenderingModel.InnerHtmlBlock))
		{
			throw new Exception("When rendering a container, you must output Model.InnerHtmlBlock inside the container (Raw).");
		}
		return text;
	}

	private static string RenderPreloadedGridHtml(IHtmlHelper helper, IMVCGridDefinition grid, string gridName, string language, object pageParameters)
	{
		QueryOptions queryOptions = QueryStringParser.ParseOptions(grid, HttpContext.Current.Request);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (pageParameters != null)
		{
			foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(pageParameters))
			{
				object value = property.GetValue(pageParameters);
				dictionary.Add(property.Name, value.ToString());
			}
		}
		if (grid.PageParameterNames.Count > 0)
		{
			foreach (string pageParameterName in grid.PageParameterNames)
			{
				string value2 = "";
				if (dictionary.ContainsKey(pageParameterName))
				{
					value2 = dictionary[pageParameterName];
				}
				queryOptions.PageParameters[pageParameterName] = value2;
			}
		}
		GridContext gridContext = GridContextUtility.Create(HttpContext.Current, gridName, language, grid, queryOptions);
		GridEngine engine = new GridEngine();
		return grid.RenderingMode switch
		{
			RenderingMode.RenderingEngine => RenderUsingRenderingEngine(engine, gridContext), 
			RenderingMode.Controller => RenderUsingController(engine, gridContext, helper), 
			_ => throw new InvalidOperationException(), 
		};
	}

	private static string RenderUsingController(GridEngine engine, GridContext gridContext, IHtmlHelper helper)
	{
		return RenderPartial(helper, gridContext.GridDefinition.ViewPath, engine.GenerateModel(gridContext));
	}

	private static string RenderUsingRenderingEngine(GridEngine engine, GridContext gridContext)
	{
		IMVCGridRenderingEngine renderingEngine = GetRenderingEngine(gridContext);
		using MemoryStream memoryStream = new MemoryStream();
		using (TextWriter outputStream = new StreamWriter(memoryStream))
		{
			engine.Run(renderingEngine, gridContext, outputStream);
		}
		return LocalEncoding.GetString(memoryStream.ToArray());
	}

	private static string RenderContainerUsingController(IMVCGridDefinition grid, IHtmlHelper helper, ContainerRenderingModel model)
	{
		return RenderPartial(helper, grid.ContainerViewPath, model);
	}

	private static string RenderPartial(IHtmlHelper helper, string path, object model)
	{
		using var writer = new StringWriter();
		var content = helper.PartialAsync(path, model).GetAwaiter().GetResult();
		content.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
		return writer.ToString();
	}

	private static string RenderContainerUsingRenderingEngine(IMVCGridDefinition gridDefinition, ContainerRenderingModel model)
	{
		IMVCGridRenderingEngine renderingEngineInternal = GetRenderingEngineInternal(gridDefinition);
		using MemoryStream memoryStream = new MemoryStream();
		using (TextWriter outputStream = new StreamWriter(memoryStream))
		{
			renderingEngineInternal.RenderContainer(model, outputStream);
		}
		return LocalEncoding.GetString(memoryStream.ToArray());
	}

	public bool CheckAuthorization(GridContext gridContext)
	{
		return gridContext.GridDefinition.AuthorizationType switch
		{
			AuthorizationType.AllowAnonymous => true, 
			AuthorizationType.Authorized => gridContext.CurrentHttpContext.User.Identity.IsAuthenticated, 
			_ => throw new Exception("Unsupported AuthorizationType"), 
		};
	}
}
