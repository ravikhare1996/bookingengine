using System;
using System.Collections.Generic;

namespace MVCGrid.Models;

public class GridColumnListBuilder<T1>
{
	private ColumnDefaults _columnDefaults = null;

	public List<GridColumnBuilder<T1>> ColumnBuilders { get; set; }

	public GridColumnListBuilder()
		: this((ColumnDefaults)null)
	{
	}

	public GridColumnListBuilder(ColumnDefaults columnDefaults)
	{
		ColumnBuilders = new List<GridColumnBuilder<T1>>();
		_columnDefaults = columnDefaults;
	}

	public GridColumnBuilder<T1> Add()
	{
		return Add(null, null, null);
	}

	public GridColumnBuilder<T1> Add(string columnName)
	{
		return Add(columnName, null, null);
	}

	public GridColumnBuilder<T1> Add(string columnName, string headerText, Func<T1, string> valueExpression)
	{
		GridColumnBuilder<T1> gridColumnBuilder = new GridColumnBuilder<T1>(columnName, headerText, valueExpression, _columnDefaults);
		ColumnBuilders.Add(gridColumnBuilder);
		return gridColumnBuilder;
	}

	public GridColumnBuilder<T1> Add(GridColumn<T1> column)
	{
		GridColumnBuilder<T1> gridColumnBuilder = new GridColumnBuilder<T1>();
		gridColumnBuilder.GridColumn = column;
		ColumnBuilders.Add(gridColumnBuilder);
		return gridColumnBuilder;
	}
}
