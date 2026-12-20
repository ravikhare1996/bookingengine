using System;

namespace MVCGrid.Models;

public class GridColumnBuilder<T1>
{
	public GridColumn<T1> GridColumn { get; set; }

	public GridColumnBuilder()
		: this((string)null, (string)null, (Func<T1, string>)null, (ColumnDefaults)null)
	{
	}

	public GridColumnBuilder(string columnName)
		: this(columnName, (string)null, (Func<T1, string>)null, (ColumnDefaults)null)
	{
	}

	public GridColumnBuilder(string columnName, string headerText, Func<T1, string> valueExpression)
		: this(columnName, headerText, valueExpression, (ColumnDefaults)null)
	{
	}

	public GridColumnBuilder(string columnName, string headerText, Func<T1, string> valueExpression, ColumnDefaults columnDefaults)
	{
		Func<T1, GridContext, string> valueExpression2 = null;
		if (valueExpression != null)
		{
			valueExpression2 = (T1 T1, GridContext GridContext) => valueExpression(T1);
		}
		GridColumn = new GridColumn<T1>(columnName, headerText, valueExpression2, columnDefaults);
	}

	public GridColumnBuilder<T1> WithColumnWidth(string width)
	{
		GridColumn.ColumnWidth = width;
		return this;
	}

	public GridColumnBuilder<T1> WithTextAlignment(string alignment)
	{
		GridColumn.TextAlignment = alignment;
		return this;
	}

	public GridColumnBuilder<T1> WithColumnName(string name)
	{
		GridColumn.ColumnName = name;
		return this;
	}

	public GridColumnBuilder<T1> WithHeaderText(string text)
	{
		GridColumn.HeaderText = text;
		return this;
	}

	public GridColumnBuilder<T1> WithSorting(bool enableSorting)
	{
		GridColumn.EnableSorting = enableSorting;
		return this;
	}

	public GridColumnBuilder<T1> WithHtmlEncoding(bool htmlEncode)
	{
		GridColumn.HtmlEncode = htmlEncode;
		return this;
	}

	public GridColumnBuilder<T1> WithValueExpression(Func<T1, GridContext, string> expression)
	{
		GridColumn.ValueExpression = expression;
		return this;
	}

	public GridColumnBuilder<T1> WithValueExpression(Func<T1, string> expression)
	{
		GridColumn.ValueExpression = (T1 T1, GridContext GridContext) => expression(T1);
		return this;
	}

	public GridColumnBuilder<T1> WithPlainTextValueExpression(Func<T1, GridContext, string> expression)
	{
		GridColumn.PlainTextValueExpression = expression;
		return this;
	}

	public GridColumnBuilder<T1> WithPlainTextValueExpression(Func<T1, string> expression)
	{
		GridColumn.PlainTextValueExpression = (T1 T1, GridContext GridContext) => expression(T1);
		return this;
	}

	public GridColumnBuilder<T1> WithCellCssClassExpression(Func<T1, GridContext, string> expression)
	{
		GridColumn.CellCssClassExpression = expression;
		return this;
	}

	public GridColumnBuilder<T1> WithCellCssClassExpression(Func<T1, string> expression)
	{
		GridColumn.CellCssClassExpression = (T1 T1, GridContext GridContext) => expression(T1);
		return this;
	}

	public GridColumnBuilder<T1> WithFiltering(bool enableFiltering)
	{
		GridColumn.EnableFiltering = enableFiltering;
		return this;
	}

	public GridColumnBuilder<T1> WithVisibility(bool visible)
	{
		GridColumn.Visible = visible;
		return this;
	}

	public GridColumnBuilder<T1> WithVisibility(bool visible, bool allowChangeVisibility)
	{
		GridColumn.Visible = visible;
		GridColumn.AllowChangeVisibility = allowChangeVisibility;
		return this;
	}

	public GridColumnBuilder<T1> WithIsSearchable(bool visible)
	{
		GridColumn.IsSearchable = visible;
		return this;
	}

	public GridColumnBuilder<T1> WithValueTemplate(string template)
	{
		GridColumn.ValueTemplate = template;
		return this;
	}

	public GridColumnBuilder<T1> WithValueTemplate(string template, bool htmlEncode)
	{
		GridColumn.ValueTemplate = template;
		GridColumn.HtmlEncode = htmlEncode;
		return this;
	}

	public GridColumnBuilder<T1> WithSortColumnData(object sortColumnData)
	{
		GridColumn.SortColumnData = sortColumnData;
		return this;
	}

	public GridColumnBuilder<T1> WithAllowChangeVisibility(bool allow)
	{
		GridColumn.AllowChangeVisibility = allow;
		return this;
	}
}
