using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Interfaces;

namespace MVCGrid.Models;

public class GridContext
{
	internal IMVCGridDefinition GridDefinition { get; set; }

	public HttpContext CurrentHttpContext { get; set; }

	public QueryOptions QueryOptions { get; set; }

	public IUrlHelper UrlHelper { get; set; }

	public string GridName { get; set; }

	public string Language { get; set; }

	public Dictionary<string, object> Items { get; set; }

	public GridContext()
	{
		Items = new Dictionary<string, object>();
	}

	public IEnumerable<IMVCGridColumn> GetVisibleColumns()
	{
		List<IMVCGridColumn> list = new List<IMVCGridColumn>();
		IEnumerable<IMVCGridColumn> columns = GridDefinition.GetColumns();
		if (QueryOptions.ColumnVisibility == null || QueryOptions.ColumnVisibility.Count == 0)
		{
			foreach (IMVCGridColumn item2 in columns)
			{
				if (item2.Visible)
				{
					list.Add(item2);
				}
			}
		}
		else
		{
			foreach (ColumnVisibility colVis in QueryOptions.ColumnVisibility)
			{
				IMVCGridColumn item = columns.SingleOrDefault((IMVCGridColumn p) => p.ColumnName == colVis.ColumnName);
				if (colVis.Visible)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(GridDefinition.GetColumns().ElementAt(0));
		}
		return list;
	}

	public string GetSearchQuery()
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerable<IMVCGridColumn> columns = GridDefinition.GetColumns();
		foreach (IMVCGridColumn item in columns)
		{
			if (item.IsSearchable)
			{
				stringBuilder.Append("isnull(convert(nvarchar," + item.ColumnName + "),'''')+");
			}
		}
		if (stringBuilder.ToString() != "")
		{
			stringBuilder.Append("''''");
		}
		return stringBuilder.ToString();
	}
}
