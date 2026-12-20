using System;
using System.Configuration;

namespace MVCGrid.Models;

public class MVCGridBuilder<T1>
{
	private ColumnDefaults _columnDefaults = null;

	public GridDefinition<T1> GridDefinition { get; set; }

	public MVCGridBuilder()
	{
		GridDefinition = new GridDefinition<T1>();
	}

	public MVCGridBuilder(GridDefaults gridDefaults)
		: this(gridDefaults, (ColumnDefaults)null)
	{
	}

	public MVCGridBuilder(ColumnDefaults columnDefaults)
		: this((GridDefaults)null, columnDefaults)
	{
	}

	public MVCGridBuilder(GridDefaults gridDefaults, ColumnDefaults columnDefaults)
	{
		GridDefinition = new GridDefinition<T1>(gridDefaults);
		_columnDefaults = columnDefaults;
	}

	public MVCGridBuilder<T1> AddColumn(string name, string headerText, Func<T1, GridContext, string> valueExpression, bool enableSort = true, bool htmlEncode = true, Func<T1, GridContext, string> plainTextValueExpression = null, Func<T1, GridContext, string> cellCssClassExpression = null)
	{
		GridColumn<T1> gridColumn = new GridColumn<T1>();
		gridColumn.ColumnName = name;
		gridColumn.HeaderText = headerText;
		gridColumn.ValueExpression = valueExpression;
		gridColumn.HtmlEncode = htmlEncode;
		gridColumn.EnableSorting = enableSort;
		gridColumn.PlainTextValueExpression = plainTextValueExpression;
		gridColumn.CellCssClassExpression = cellCssClassExpression;
		if (_columnDefaults != null)
		{
			gridColumn.IsSearchable = _columnDefaults.IsSearchable;
		}
		GridDefinition.AddColumn(gridColumn);
		return this;
	}

	public MVCGridBuilder<T1> AddColumns(Action<GridColumnListBuilder<T1>> columns)
	{
		GridColumnListBuilder<T1> gridColumnListBuilder = new GridColumnListBuilder<T1>(_columnDefaults);
		columns(gridColumnListBuilder);
		foreach (GridColumnBuilder<T1> columnBuilder in gridColumnListBuilder.ColumnBuilders)
		{
			GridDefinition.AddColumn(columnBuilder.GridColumn);
		}
		return this;
	}

	public MVCGridBuilder<T1> AddColumn(GridColumn<T1> column)
	{
		GridDefinition.AddColumn(column);
		return this;
	}

	public MVCGridBuilder<T1> WithRetrieveDataMethod(Func<GridContext, QueryResult<T1>> retrieveData)
	{
		GridDefinition.RetrieveData = retrieveData;
		return this;
	}

	public MVCGridBuilder<T1> WithRowCssClassExpression(Func<T1, GridContext, string> rowCssClassExpression)
	{
		GridDefinition.RowCssClassExpression = rowCssClassExpression;
		return this;
	}

	public MVCGridBuilder<T1> WithRowCssClassExpression(Func<T1, string> rowCssClassExpression)
	{
		GridDefinition.RowCssClassExpression = (T1 T1, GridContext GridContext) => rowCssClassExpression(T1);
		return this;
	}

	public MVCGridBuilder<T1> WithQueryStringPrefix(string prefix)
	{
		GridDefinition.QueryStringPrefix = prefix;
		return this;
	}

	public MVCGridBuilder<T1> WithPreloadData(bool preload)
	{
		GridDefinition.PreloadData = preload;
		return this;
	}

	public MVCGridBuilder<T1> WithQueryOnPageLoad(bool queryOnPageLoad)
	{
		GridDefinition.QueryOnPageLoad = queryOnPageLoad;
		return this;
	}

	public MVCGridBuilder<T1> WithPaging(bool paging)
	{
		GridDefinition.Paging = paging;
		return this;
	}

	public MVCGridBuilder<T1> WithPaging(bool paging, int itemsPerPage)
	{
		GridDefinition.Paging = paging;
		GridDefinition.ItemsPerPage = itemsPerPage;
		return this;
	}

	public MVCGridBuilder<T1> WithPaging(bool paging, int itemsPerPage, bool allowChangePageSize, int maxItemsPerPage)
	{
		GridDefinition.Paging = paging;
		GridDefinition.ItemsPerPage = itemsPerPage;
		GridDefinition.AllowChangingPageSize = allowChangePageSize;
		GridDefinition.MaxItemsPerPage = maxItemsPerPage;
		return this;
	}

	public MVCGridBuilder<T1> WithItemsPerPage(int itemsPerPage)
	{
		GridDefinition.ItemsPerPage = itemsPerPage;
		return this;
	}

	public MVCGridBuilder<T1> WithSorting(bool sorting)
	{
		GridDefinition.Sorting = sorting;
		return this;
	}

	public MVCGridBuilder<T1> WithSorting(bool sorting, string defaultSortColumn)
	{
		GridDefinition.Sorting = sorting;
		GridDefinition.DefaultSortColumn = defaultSortColumn;
		return this;
	}

	public MVCGridBuilder<T1> WithSorting(bool sorting, string defaultSortColumn, SortDirection defaultSortDirection)
	{
		GridDefinition.Sorting = sorting;
		GridDefinition.DefaultSortColumn = defaultSortColumn;
		GridDefinition.DefaultSortDirection = defaultSortDirection;
		return this;
	}

	public MVCGridBuilder<T1> WithDefaultSortColumn(string defaultSortColumn)
	{
		GridDefinition.DefaultSortColumn = defaultSortColumn;
		return this;
	}

	public MVCGridBuilder<T1> WithDefaultSortDirection(SortDirection sortDirection)
	{
		GridDefinition.DefaultSortDirection = sortDirection;
		return this;
	}

	public MVCGridBuilder<T1> WithNoResultsMessage(string noResultsMessage)
	{
		GridDefinition.NoResultsMessage = noResultsMessage;
		return this;
	}

	public MVCGridBuilder<T1> WithClientSideLoadingMessageFunctionName(string name)
	{
		GridDefinition.ClientSideLoadingMessageFunctionName = name;
		return this;
	}

	public MVCGridBuilder<T1> WithClientSideLoadingCompleteFunctionName(string name)
	{
		GridDefinition.ClientSideLoadingCompleteFunctionName = name;
		return this;
	}

	public MVCGridBuilder<T1> WithFiltering(bool filtering)
	{
		GridDefinition.Filtering = filtering;
		return this;
	}

	[Obsolete("This is obsolete. Use AddRenderingEngine and WithDefaultRenderingEngineName instead.", false)]
	public MVCGridBuilder<T1> WithRenderingEngine(Type renderingEngineType)
	{
		string assemblyQualifiedName = renderingEngineType.AssemblyQualifiedName;
		string name = renderingEngineType.Name;
		GridDefinition.RenderingEngines.Add(new ProviderSettings(name, assemblyQualifiedName));
		GridDefinition.DefaultRenderingEngineName = name;
		return this;
	}

	public MVCGridBuilder<T1> WithDefaultRenderingEngineName(string renderingEngineName)
	{
		GridDefinition.DefaultRenderingEngineName = renderingEngineName;
		return this;
	}

	public MVCGridBuilder<T1> AddRenderingEngine(string name, Type renderingEngineType)
	{
		string assemblyQualifiedName = renderingEngineType.AssemblyQualifiedName;
		GridDefinition.RenderingEngines.Add(new ProviderSettings(name, assemblyQualifiedName));
		return this;
	}

	public MVCGridBuilder<T1> AddRenderingEngine(string name, string type)
	{
		GridDefinition.RenderingEngines.Add(new ProviderSettings(name, type));
		return this;
	}

	public MVCGridBuilder<T1> RemoveRenderingEngine(string name)
	{
		GridDefinition.RenderingEngines.Remove(name);
		return this;
	}

	public MVCGridBuilder<T1> WithTemplatingEngine(Type templatingEngine)
	{
		GridDefinition.TemplatingEngine = templatingEngine;
		return this;
	}

	public MVCGridBuilder<T1> WithAdditionalSetting(string name, object value)
	{
		GridDefinition.AdditionalSettings[name] = value;
		return this;
	}

	public MVCGridBuilder<T1> WithoutAdditionalSetting(string name)
	{
		if (GridDefinition.AdditionalSettings.ContainsKey(name))
		{
			GridDefinition.AdditionalSettings.Remove(name);
		}
		return this;
	}

	public MVCGridBuilder<T1> WithRenderingMode(RenderingMode mode)
	{
		GridDefinition.RenderingMode = mode;
		return this;
	}

	public MVCGridBuilder<T1> WithViewPath(string viewPath)
	{
		GridDefinition.ViewPath = viewPath;
		return this;
	}

	public MVCGridBuilder<T1> WithContainerViewPath(string containerViewPath)
	{
		GridDefinition.ContainerViewPath = containerViewPath;
		return this;
	}

	public MVCGridBuilder<T1> WithErrorMessageHtml(string errorMessageHtml)
	{
		GridDefinition.ErrorMessageHtml = errorMessageHtml;
		return this;
	}

	public MVCGridBuilder<T1> WithAdditionalQueryOptionName(string name)
	{
		GridDefinition.AdditionalQueryOptionNames.Add(name);
		return this;
	}

	public MVCGridBuilder<T1> WithAdditionalQueryOptionNames(params string[] names)
	{
		foreach (string item in names)
		{
			GridDefinition.AdditionalQueryOptionNames.Add(item);
		}
		return this;
	}

	public MVCGridBuilder<T1> WithPageParameterNames(params string[] names)
	{
		foreach (string item in names)
		{
			GridDefinition.PageParameterNames.Add(item);
		}
		return this;
	}

	public MVCGridBuilder<T1> WithAllowChangingPageSize(bool allow)
	{
		GridDefinition.AllowChangingPageSize = allow;
		return this;
	}

	public MVCGridBuilder<T1> WithMaxItemsPerPage(int maxItems)
	{
		GridDefinition.MaxItemsPerPage = maxItems;
		return this;
	}

	public MVCGridBuilder<T1> WithAuthorizationType(AuthorizationType authType)
	{
		GridDefinition.AuthorizationType = authType;
		return this;
	}
}
