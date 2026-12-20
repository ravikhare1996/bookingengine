namespace MVCGrid.Interfaces;

public interface IMVCGridColumn
{
	string HeaderText { get; }

	string ColumnName { get; }

	bool EnableSorting { get; }

	bool HtmlEncode { get; }

	bool EnableFiltering { get; }

	bool Visible { get; }

	bool IsSearchable { get; }

	object SortColumnData { get; }

	bool AllowChangeVisibility { get; set; }

	string ColumnWidth { get; set; }

	string TextAlignment { get; set; }
}
