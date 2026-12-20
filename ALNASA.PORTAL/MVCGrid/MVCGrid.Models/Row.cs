using System.Collections.Generic;

namespace MVCGrid.Models;

public class Row
{
	public string CalculatedCssClass { get; set; }

	public Dictionary<string, Cell> Cells { get; set; }

	public Row()
	{
		Cells = new Dictionary<string, Cell>();
	}
}
