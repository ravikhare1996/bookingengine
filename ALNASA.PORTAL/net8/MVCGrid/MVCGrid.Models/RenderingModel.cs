using System.Collections.Generic;

namespace MVCGrid.Models;

public class RenderingModel
{
	public string HandlerPath { get; set; }

	public string TableHtmlId { get; set; }

	public List<Column> Columns { get; set; }

	public List<Row> Rows { get; set; }

	public string NoResultsMessage { get; set; }

	public PagingModel PagingModel { get; set; }

	public string ClientDataTransferHtmlBlock { get; set; }

	public RenderingModel()
	{
		Columns = new List<Column>();
		Rows = new List<Row>();
	}
}
