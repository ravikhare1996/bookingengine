using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using MVCGrid.Interfaces;

namespace MVCGrid.Models;

public class GridDefinition<T1> : GridDefinitionBase, IMVCGridDefinition
{
	[Obsolete("RenderingEngine is obsolete. Please user RenderingEngines and DefaultRenderingEngineName")]
	public Type RenderingEngine
	{
		get
		{
			if (RenderingEngines[DefaultRenderingEngineName] == null)
			{
				return null;
			}
			string type = RenderingEngines[DefaultRenderingEngineName].Type;
			return Type.GetType(type, throwOnError: true);
		}
		set
		{
			string assemblyQualifiedName = value.AssemblyQualifiedName;
			string name = value.Name;
			RenderingEngines.Add(new ProviderSettings(name, assemblyQualifiedName));
			DefaultRenderingEngineName = name;
		}
	}

	private List<GridColumn<T1>> Columns { get; set; }

	public Func<GridContext, QueryResult<T1>> RetrieveData { get; set; }

	public Func<T1, GridContext, string> RowCssClassExpression { get; set; }

	public string QueryStringPrefix { get; set; }

	public bool PreloadData { get; set; }

	public bool QueryOnPageLoad { get; set; }

	public bool Paging { get; set; }

	public int ItemsPerPage { get; set; }

	public bool Sorting { get; set; }

	public string DefaultSortColumn { get; set; }

	public SortDirection DefaultSortDirection { get; set; }

	public bool Filtering { get; set; }

	public string NoResultsMessage { get; set; }

	public string ClientSideLoadingMessageFunctionName { get; set; }

	public string ClientSideLoadingCompleteFunctionName { get; set; }

	public Type TemplatingEngine { get; set; }

	public Dictionary<string, object> AdditionalSettings { get; set; }

	public RenderingMode RenderingMode { get; set; }

	public string ViewPath { get; set; }

	public string ContainerViewPath { get; set; }

	public string ErrorMessageHtml { get; set; }

	public HashSet<string> AdditionalQueryOptionNames { get; set; }

	public HashSet<string> PageParameterNames { get; set; }

	public bool AllowChangingPageSize { get; set; }

	public int? MaxItemsPerPage { get; set; }

	public AuthorizationType AuthorizationType { get; set; }

	public ProviderSettingsCollection RenderingEngines { get; set; }

	public string DefaultRenderingEngineName { get; set; }

	public GridDefinition()
		: this((GridDefaults)null)
	{
	}

	public GridDefinition(GridDefaults gridDefaults)
	{
		Columns = new List<GridColumn<T1>>();
		if (gridDefaults == null)
		{
			gridDefaults = new GridDefaults();
		}
		PreloadData = gridDefaults.PreloadData;
		QueryOnPageLoad = gridDefaults.QueryOnPageLoad;
		Paging = gridDefaults.Paging;
		ItemsPerPage = gridDefaults.ItemsPerPage;
		Sorting = gridDefaults.Sorting;
		DefaultSortColumn = gridDefaults.DefaultSortColumn;
		NoResultsMessage = gridDefaults.NoResultsMessage;
		ClientSideLoadingMessageFunctionName = gridDefaults.ClientSideLoadingMessageFunctionName;
		ClientSideLoadingCompleteFunctionName = gridDefaults.ClientSideLoadingCompleteFunctionName;
		Filtering = gridDefaults.Filtering;
		TemplatingEngine = gridDefaults.TemplatingEngine;
		AdditionalSettings = gridDefaults.AdditionalSettings;
		RenderingMode = gridDefaults.RenderingMode;
		ViewPath = gridDefaults.ViewPath;
		ContainerViewPath = gridDefaults.ContainerViewPath;
		QueryStringPrefix = gridDefaults.QueryStringPrefix;
		ErrorMessageHtml = gridDefaults.ErrorMessageHtml;
		AdditionalQueryOptionNames = gridDefaults.AdditionalQueryOptionNames;
		PageParameterNames = gridDefaults.PageParameterNames;
		AllowChangingPageSize = gridDefaults.AllowChangingPageSize;
		MaxItemsPerPage = gridDefaults.MaxItemsPerPage;
		AuthorizationType = gridDefaults.AuthorizationType;
		RenderingEngines = gridDefaults.RenderingEngines;
		DefaultRenderingEngineName = gridDefaults.DefaultRenderingEngineName;
	}

	public IEnumerable<IMVCGridColumn> GetColumns()
	{
		return Columns.Cast<IMVCGridColumn>();
	}

	public void AddColumn(GridColumn<T1> column)
	{
		string columnName = column.ColumnName;
		if (string.IsNullOrWhiteSpace(columnName))
		{
			throw new ArgumentException("Please specify a unique column name for each column", "column.ColumnName");
		}
		column.ColumnName = column.ColumnName.Trim();
		if (Columns.Any((GridColumn<T1> p) => p.ColumnName.ToLower() == column.ColumnName.ToLower()))
		{
			throw new ArgumentException($"There is already a column added with the name '{column.ColumnName}'", "column.ColumnName");
		}
		if (column.ValueExpression == null && column.ValueTemplate == null)
		{
			throw new ArgumentException($"Column '{column.ColumnName}' is missing a value expression.", "column.ValueExpression");
		}
		Columns.Add(column);
	}

	internal override List<Row> GetData(GridContext context, out int? totalRecords)
	{
		List<Row> list = new List<Row>();
		QueryResult<T1> queryResult = RetrieveData(context);
		totalRecords = queryResult.TotalRecords;
		if (context.GridDefinition.Paging && !totalRecords.HasValue)
		{
			throw new Exception("When paging is enabled, QueryResult must contain the TotalRecords");
		}
		IMVCGridTemplatingEngine iMVCGridTemplatingEngine = (IMVCGridTemplatingEngine)Activator.CreateInstance(context.GridDefinition.TemplatingEngine, nonPublic: true);
		foreach (T1 item in queryResult.Items)
		{
			Row row = new Row();
			if (RowCssClassExpression != null)
			{
				string text = RowCssClassExpression(item, context);
				if (!string.IsNullOrWhiteSpace(text))
				{
					row.CalculatedCssClass = text;
				}
			}
			foreach (GridColumn<T1> column in Columns)
			{
				Cell cell = new Cell();
				row.Cells.Add(column.ColumnName, cell);
				cell.HtmlText = "";
				if (column.ValueExpression != null)
				{
					cell.HtmlText = column.ValueExpression(item, context);
				}
				if (!string.IsNullOrWhiteSpace(column.ValueTemplate))
				{
					TemplateModel model = new TemplateModel
					{
						Item = item,
						GridContext = context,
						GridColumn = column,
						Row = row,
						Value = cell.HtmlText
					};
					cell.HtmlText = iMVCGridTemplatingEngine.Process(column.ValueTemplate, model);
				}
				if (column.HtmlEncode)
				{
					cell.HtmlText = HttpUtility.HtmlEncode(cell.HtmlText);
				}
				cell.PlainText = cell.HtmlText;
				if (column.PlainTextValueExpression != null)
				{
					cell.PlainText = column.PlainTextValueExpression(item, context);
				}
				if (column.CellCssClassExpression != null)
				{
					string text2 = column.CellCssClassExpression(item, context);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						cell.CalculatedCssClass = text2;
					}
				}
			}
			list.Add(row);
		}
		return list;
	}

	public T GetAdditionalSetting<T>(string name, T defaultValue)
	{
		if (!AdditionalSettings.ContainsKey(name))
		{
			return defaultValue;
		}
		return (T)AdditionalSettings[name];
	}
}
