using System;
using MVCGrid.Interfaces;

namespace MVCGrid.Models;

public class GridColumn<T1> : IMVCGridColumn
{
	private string _headerText = null;

	public string ColumnName { get; set; }

	public string HeaderText
	{
		get
		{
			if (_headerText == null)
			{
				return ColumnName;
			}
			return _headerText;
		}
		set
		{
			_headerText = value;
		}
	}

	public string ValueTemplate { get; set; }

	public Func<T1, GridContext, string> ValueExpression { get; set; }

	public Func<T1, GridContext, string> PlainTextValueExpression { get; set; }

	public Func<T1, GridContext, string> CellCssClassExpression { get; set; }

	public bool EnableSorting { get; set; }

	public bool HtmlEncode { get; set; }

	public bool EnableFiltering { get; set; }

	public bool Visible { get; set; }

	public bool IsSearchable { get; set; }

	public object SortColumnData { get; set; }

	public bool AllowChangeVisibility { get; set; }

	public string ColumnWidth { get; set; }

	public string TextAlignment { get; set; }

	public GridColumn()
		: this((string)null, (string)null, (Func<T1, GridContext, string>)null, (ColumnDefaults)null)
	{
	}

	public GridColumn(string columnName, string headerText, Func<T1, GridContext, string> valueExpression)
		: this(columnName, headerText, valueExpression, (ColumnDefaults)null)
	{
	}

	public GridColumn(string columnName, string headerText, Func<T1, GridContext, string> valueExpression, ColumnDefaults columnDefaults)
	{
		if (!string.IsNullOrWhiteSpace(columnName))
		{
			ColumnName = columnName;
		}
		if (!string.IsNullOrWhiteSpace(headerText))
		{
			HeaderText = headerText;
		}
		if (valueExpression != null)
		{
			ValueExpression = valueExpression;
		}
		if (columnDefaults == null)
		{
			columnDefaults = new ColumnDefaults();
		}
		EnableSorting = columnDefaults.EnableSorting;
		HtmlEncode = columnDefaults.HtmlEncode;
		EnableFiltering = columnDefaults.EnableFiltering;
		Visible = columnDefaults.Visible;
		SortColumnData = columnDefaults.SortColumnData;
		AllowChangeVisibility = columnDefaults.AllowChangeVisibility;
	}
}
