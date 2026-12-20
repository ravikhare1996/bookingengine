using MVCGrid.Interfaces;

namespace MVCGrid.Models;

public class ColumnDefaults : IMVCGridColumn
{
	public string ColumnName { get; set; }

	public string HeaderText { get; set; }

	public bool EnableSorting { get; set; }

	public bool HtmlEncode { get; set; }

	public bool EnableFiltering { get; set; }

	public bool Visible { get; set; }

	public bool IsSearchable { get; set; }

	public object SortColumnData { get; set; }

	public bool AllowChangeVisibility { get; set; }

	public string ColumnWidth { get; set; }

	public string TextAlignment { get; set; }

	public ColumnDefaults()
	{
		ColumnName = null;
		HeaderText = null;
		EnableSorting = false;
		HtmlEncode = true;
		EnableFiltering = false;
		Visible = true;
		IsSearchable = true;
		SortColumnData = null;
		AllowChangeVisibility = false;
		ColumnWidth = null;
		TextAlignment = "left";
	}
}
