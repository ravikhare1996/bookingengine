namespace MVCGrid.Models;

public class Column
{
	public string Name { get; set; }

	public string Onclick { get; set; }

	public string HeaderText { get; set; }

	public SortDirection? SortIconDirection { get; set; }

	public string Width { get; set; }

	public string TextAlignment { get; set; }
}
