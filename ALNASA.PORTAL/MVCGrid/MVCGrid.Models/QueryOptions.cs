using System;
using System.Collections.Generic;

namespace MVCGrid.Models;

public class QueryOptions
{
	private object _sortColumnData = null;

	public Dictionary<string, string> AdditionalQueryOptions { get; set; }

	public Dictionary<string, string> PageParameters { get; set; }

	public string RenderingEngineName { get; set; }

	public SortDirection SortDirection { get; set; }

	public string SortColumnName { get; set; }

	public object SortColumnData
	{
		get
		{
			if (_sortColumnData == null)
			{
				return SortColumnName;
			}
			return _sortColumnData;
		}
		set
		{
			_sortColumnData = value;
		}
	}

	public int? PageIndex { get; set; }

	public int? ItemsPerPage { get; set; }

	public Dictionary<string, string> Filters { get; set; }

	public List<ColumnVisibility> ColumnVisibility { get; set; }

	public QueryOptions()
	{
		Filters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		AdditionalQueryOptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		PageParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		ColumnVisibility = new List<ColumnVisibility>();
	}

	public T GetSortColumnData<T>()
	{
		return (T)SortColumnData;
	}

	public int? GetLimitOffset()
	{
		if (!ItemsPerPage.HasValue)
		{
			return null;
		}
		if (!PageIndex.HasValue)
		{
			PageIndex = 0;
		}
		return PageIndex * ItemsPerPage;
	}

	public int? GetLimitRowcount()
	{
		return ItemsPerPage;
	}

	public string GetFilterString(string columnName)
	{
		if (!Filters.ContainsKey(columnName))
		{
			return null;
		}
		if (string.IsNullOrWhiteSpace(Filters[columnName]))
		{
			return null;
		}
		string value = Filters[columnName].Trim();
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		return Filters[columnName];
	}

	public string GetAdditionalQueryOptionString(string name)
	{
		if (!AdditionalQueryOptions.ContainsKey(name))
		{
			return null;
		}
		if (AdditionalQueryOptions[name] == null)
		{
			return null;
		}
		string text = AdditionalQueryOptions[name].Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return text;
	}

	public string GetPageParameterString(string name)
	{
		if (!PageParameters.ContainsKey(name))
		{
			return null;
		}
		if (PageParameters[name] == null)
		{
			return null;
		}
		string text = PageParameters[name].Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return text;
	}
}
