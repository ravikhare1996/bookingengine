using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVCGrid.Interfaces;
using MVCGrid.Models;

namespace MVCGrid.Web;

internal class QueryStringParser
{
	public const string QueryStringSuffix_Page = "page";

	public const string QueryStringSuffix_Sort = "sort";

	public const string QueryStringSuffix_SortDir = "dir";

	public const string QueryStringSuffix_Engine = "engine";

	public const string QueryStringSuffix_ItemsPerPage = "pagesize";

	public const string QueryStringSuffix_Columns = "cols";

	public const string QueryStringPrefix_PageParameter = "_pp_";

	public static QueryOptions ParseOptions(IMVCGridDefinition grid, HttpRequest httpRequest)
	{
		string name = grid.QueryStringPrefix + "page";
		string name2 = grid.QueryStringPrefix + "sort";
		string name3 = grid.QueryStringPrefix + "dir";
		string name4 = grid.QueryStringPrefix + "engine";
		string name5 = grid.QueryStringPrefix + "pagesize";
		string name6 = grid.QueryStringPrefix + "cols";
		QueryOptions queryOptions = new QueryOptions();
		if (httpRequest.QueryString[name4] != null)
		{
			string renderingEngineName = httpRequest.QueryString[name4];
			queryOptions.RenderingEngineName = renderingEngineName;
		}
		if (!grid.Paging)
		{
			queryOptions.ItemsPerPage = null;
			queryOptions.PageIndex = null;
		}
		else
		{
			queryOptions.ItemsPerPage = grid.ItemsPerPage;
			if (grid.AllowChangingPageSize)
			{
				if (httpRequest.QueryString[name5] != null && int.TryParse(httpRequest.QueryString[name5], out var result))
				{
					queryOptions.ItemsPerPage = result;
				}
				if (grid.MaxItemsPerPage.HasValue && grid.MaxItemsPerPage.Value < queryOptions.ItemsPerPage)
				{
					queryOptions.ItemsPerPage = grid.MaxItemsPerPage.Value;
				}
			}
			if (queryOptions.ItemsPerPage <= 0)
			{
				queryOptions.ItemsPerPage = 20;
			}
			queryOptions.PageIndex = 0;
			if (httpRequest.QueryString[name] != null && int.TryParse(httpRequest.QueryString[name], out var result2))
			{
				queryOptions.PageIndex = result2 - 1;
				if (queryOptions.PageIndex < 0)
				{
					queryOptions.PageIndex = 0;
				}
			}
		}
		if (grid.Filtering)
		{
			IEnumerable<IMVCGridColumn> enumerable = from p in grid.GetColumns()
				where p.EnableFiltering
				select p;
			foreach (IMVCGridColumn item in enumerable)
			{
				string name7 = grid.QueryStringPrefix + item.ColumnName;
				if (httpRequest.QueryString[name7] != null)
				{
					string value = httpRequest.QueryString[name7];
					if (!string.IsNullOrWhiteSpace(value))
					{
						queryOptions.Filters.Add(item.ColumnName, value);
					}
				}
			}
		}
		if (!grid.Sorting)
		{
			queryOptions.SortColumnName = null;
			queryOptions.SortColumnData = null;
			queryOptions.SortDirection = SortDirection.Unspecified;
		}
		else
		{
			queryOptions.SortColumnName = null;
			string text = null;
			if (httpRequest.QueryString[name2] != null)
			{
				text = httpRequest.QueryString[name2];
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = grid.DefaultSortColumn;
			}
			string thisSortColName = text.Trim().ToLower();
			IMVCGridColumn iMVCGridColumn = grid.GetColumns().SingleOrDefault((IMVCGridColumn p) => p.ColumnName.ToLower() == thisSortColName);
			if (iMVCGridColumn != null && !iMVCGridColumn.EnableSorting)
			{
				iMVCGridColumn = null;
			}
			if (iMVCGridColumn != null)
			{
				queryOptions.SortColumnName = iMVCGridColumn.ColumnName;
				queryOptions.SortColumnData = iMVCGridColumn.SortColumnData;
			}
			queryOptions.SortDirection = grid.DefaultSortDirection;
			if (httpRequest.QueryString[name3] != null)
			{
				string strA = httpRequest.QueryString[name3];
				if (string.Compare(strA, "dsc", ignoreCase: true) == 0)
				{
					queryOptions.SortDirection = SortDirection.Dsc;
				}
				else if (string.Compare(strA, "asc", ignoreCase: true) == 0)
				{
					queryOptions.SortDirection = SortDirection.Asc;
				}
			}
		}
		if (grid.AdditionalQueryOptionNames.Count > 0)
		{
			foreach (string additionalQueryOptionName in grid.AdditionalQueryOptionNames)
			{
				string name8 = grid.QueryStringPrefix + additionalQueryOptionName;
				string value2 = "";
				if (httpRequest.QueryString[name8] != null)
				{
					value2 = httpRequest.QueryString[name8];
				}
				queryOptions.AdditionalQueryOptions.Add(additionalQueryOptionName, value2);
			}
		}
		if (grid.PageParameterNames.Count > 0)
		{
			foreach (string pageParameterName in grid.PageParameterNames)
			{
				string name9 = "_pp_" + grid.QueryStringPrefix + pageParameterName;
				string value3 = "";
				if (httpRequest.QueryString[name9] != null)
				{
					value3 = httpRequest.QueryString[name9];
				}
				queryOptions.PageParameters.Add(pageParameterName, value3);
			}
		}
		IEnumerable<IMVCGridColumn> columns = grid.GetColumns();
		List<ColumnVisibility> list = new List<ColumnVisibility>();
		if (httpRequest.QueryString[name6] == null)
		{
			foreach (IMVCGridColumn item2 in columns)
			{
				list.Add(new ColumnVisibility
				{
					ColumnName = item2.ColumnName,
					Visible = item2.Visible
				});
			}
		}
		else
		{
			string text2 = httpRequest.QueryString[name6];
			string[] array = text2.Split(',', ';');
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				if (!string.IsNullOrWhiteSpace(text3))
				{
					string thisColPart = text3.ToLower().Trim();
					IMVCGridColumn gridColumn = columns.SingleOrDefault((IMVCGridColumn p) => p.ColumnName.ToLower() == thisColPart);
					if (gridColumn != null && list.SingleOrDefault((ColumnVisibility p) => p.ColumnName == gridColumn.ColumnName) == null)
					{
						list.Add(new ColumnVisibility
						{
							ColumnName = gridColumn.ColumnName,
							Visible = true
						});
					}
				}
			}
		}
		foreach (IMVCGridColumn gridColumn2 in columns)
		{
			ColumnVisibility columnVisibility = list.SingleOrDefault((ColumnVisibility p) => p.ColumnName == gridColumn2.ColumnName);
			if (columnVisibility == null)
			{
				columnVisibility = new ColumnVisibility
				{
					ColumnName = gridColumn2.ColumnName,
					Visible = false
				};
				list.Add(columnVisibility);
			}
			if (!columnVisibility.Visible && gridColumn2.Visible && !gridColumn2.AllowChangeVisibility)
			{
				columnVisibility.Visible = true;
			}
		}
		queryOptions.ColumnVisibility.AddRange(list);
		return queryOptions;
	}
}
