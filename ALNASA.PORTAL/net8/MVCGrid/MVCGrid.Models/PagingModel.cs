using System.Collections.Generic;

namespace MVCGrid.Models;

public class PagingModel
{
	public int FirstRecord { get; set; }

	public int LastRecord { get; set; }

	public int TotalRecords { get; set; }

	public int CurrentPage { get; set; }

	public int NumberOfPages { get; set; }

	public Dictionary<int, string> PageLinks { get; set; }

	public PagingModel()
	{
		PageLinks = new Dictionary<int, string>();
	}

	public void CalculatePageStartAndEnd(int pagesToDisplay, out int start, out int end)
	{
		int num = CurrentPage - (pagesToDisplay - 1) / 2;
		if (num < 1)
		{
			num = 1;
		}
		int num2 = num + (pagesToDisplay - 1);
		if (num2 > NumberOfPages)
		{
			int num3 = num2 - NumberOfPages;
			num2 = NumberOfPages;
			num -= num3;
		}
		if (num < 1)
		{
			num = 1;
		}
		start = num;
		end = num2;
	}
}
