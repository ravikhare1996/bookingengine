using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using MVCGrid.Interfaces;
using MVCGrid.Models;

namespace MVCGrid.Rendering;

public class BootstrapRenderingEngine : IMVCGridRenderingEngine
{
	private string DefaultTableCss;

	private string HtmlImageSortAsc;

	private string HtmlImageSortDsc;

	private string HtmlImageSort;

	public const string SettingNameTableClass = "TableClass";

	public bool AllowsPaging => true;

	public BootstrapRenderingEngine()
	{
		DefaultTableCss = "table table-striped table-bordered";
	}

	public void PrepareResponse(HttpResponse response)
	{
	}

	public void Render(RenderingModel model, GridContext gridContext, TextWriter outputStream)
	{
		HtmlImageSortAsc = $"<img src='{model.HandlerPath}/sortup.png' class='pull-right' />";
		HtmlImageSortDsc = $"<img src='{model.HandlerPath}/sortdown.png' class='pull-right' />";
		HtmlImageSort = $"<img src='{model.HandlerPath}/sort.png' class='pull-right' />";
		string additionalSetting = gridContext.GridDefinition.GetAdditionalSetting("TableClass", DefaultTableCss);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<table id='{0}'", model.TableHtmlId);
		AppendCssAttribute(additionalSetting, stringBuilder);
		stringBuilder.Append(">");
		RenderHeader(model, stringBuilder);
		if (model.Rows.Count > 0)
		{
			RenderBody(model, stringBuilder);
		}
		else
		{
			stringBuilder.Append("<tbody>");
			stringBuilder.Append("<tr>");
			stringBuilder.AppendFormat("<td colspan='{0}'>", model.Columns.Count());
			stringBuilder.Append(model.NoResultsMessage);
			stringBuilder.Append("</td>");
			stringBuilder.Append("</tr>");
			stringBuilder.Append("</tbody>");
		}
		stringBuilder.AppendLine("</table>");
		RenderPaging(model, stringBuilder, gridContext);
		outputStream.Write(stringBuilder.ToString());
		outputStream.Write(model.ClientDataTransferHtmlBlock);
	}

	private void AppendCssAttribute(string classString, StringBuilder sbHtml)
	{
		if (!string.IsNullOrWhiteSpace(classString))
		{
			sbHtml.Append($" class='{classString}'");
		}
	}

	private void RenderBody(RenderingModel model, StringBuilder sbHtml)
	{
		sbHtml.AppendLine("<tbody>");
		foreach (Row row in model.Rows)
		{
			sbHtml.Append("<tr");
			AppendCssAttribute(row.CalculatedCssClass, sbHtml);
			sbHtml.AppendLine(">");
			foreach (Column column in model.Columns)
			{
				Cell cell = row.Cells[column.Name];
				sbHtml.Append("<td class='" + getCssForAlignment(column.TextAlignment) + " " + cell.CalculatedCssClass + "'");
				sbHtml.Append(">");
				sbHtml.Append(cell.HtmlText);
				sbHtml.Append("</td>");
			}
			sbHtml.AppendLine("  </tr>");
		}
		sbHtml.AppendLine("</tbody>");
	}

	private void RenderHeader(RenderingModel model, StringBuilder sbHtml)
	{
		sbHtml.AppendLine("<thead>");
		sbHtml.AppendLine("  <tr>");
		foreach (Column column in model.Columns)
		{
			sbHtml.Append("<th");
			if (column.Width != null)
			{
				sbHtml.Append(" width='" + column.Width + "'");
			}
			sbHtml.Append(" class='" + getCssForAlignment(column.TextAlignment) + "'");
			if (!string.IsNullOrWhiteSpace(column.Onclick))
			{
				sbHtml.Append(" style='cursor: pointer;'");
				sbHtml.AppendFormat(" onclick='{0}'", column.Onclick);
			}
			sbHtml.Append(">");
			sbHtml.Append(column.HeaderText);
			if (column.SortIconDirection.HasValue)
			{
				switch (column.SortIconDirection)
				{
				case SortDirection.Asc:
					sbHtml.Append(" ");
					sbHtml.Append(HtmlImageSortAsc);
					break;
				case SortDirection.Dsc:
					sbHtml.Append(" ");
					sbHtml.Append(HtmlImageSortDsc);
					break;
				case SortDirection.Unspecified:
					sbHtml.Append(" ");
					sbHtml.Append(HtmlImageSort);
					break;
				}
			}
			sbHtml.AppendLine("</th>");
		}
		sbHtml.AppendLine("  </tr>");
		sbHtml.AppendLine("</thead>");
	}

	private void RenderPaging(RenderingModel model, StringBuilder sbHtml, GridContext gridContext)
	{
		if (model.PagingModel == null)
		{
			return;
		}
		string text = gridContext.CurrentHttpContext.Request.Cookies["culture"].Value.ToString();
		PagingModel pagingModel = model.PagingModel;
		sbHtml.Append("<div class=\"row\" style='padding-left:15px;padding-right:15px'>");
		sbHtml.Append("<div class=\"col-xs-6\" >");
		if (text.ToLower() == "ar")
		{
			sbHtml.AppendFormat("عرض {0} إلى {1} من {2} سجلات", pagingModel.FirstRecord, pagingModel.LastRecord, pagingModel.TotalRecords);
		}
		else
		{
			sbHtml.AppendFormat("Showing {0} to {1} of {2} entries", pagingModel.FirstRecord, pagingModel.LastRecord, pagingModel.TotalRecords);
		}
		sbHtml.Append("</div>");
		sbHtml.Append("<div class=\"col-xs-6\">");
		pagingModel.CalculatePageStartAndEnd(5, out var start, out var end);
		if (text.ToLower() == "ar")
		{
			sbHtml.Append("<ul class='pagination pull-left' style='margin-top: 0;'>");
		}
		else
		{
			sbHtml.Append("<ul class='pagination pull-right' style='margin-top: 0;'>");
		}
		sbHtml.Append("<li");
		if (start == pagingModel.CurrentPage)
		{
			sbHtml.Append(" class='disabled'");
		}
		sbHtml.Append(">");
		sbHtml.Append("<a href='#' aria-label='Previous' ");
		if (start < pagingModel.CurrentPage && end >= pagingModel.CurrentPage)
		{
			sbHtml.AppendFormat("onclick='{0}'", pagingModel.PageLinks[pagingModel.CurrentPage - 1]);
		}
		else
		{
			sbHtml.AppendFormat("onclick='{0}'", "return false;");
		}
		sbHtml.Append(">");
		if (text.ToLower() == "ar")
		{
			sbHtml.Append("<span aria-hidden='true'>&laquo; السابق</span></a></li>");
		}
		else
		{
			sbHtml.Append("<span aria-hidden='true'>&laquo; Previous</span></a></li>");
		}
		for (int i = start; i <= end; i++)
		{
			sbHtml.Append("<li");
			if (i == pagingModel.CurrentPage)
			{
				sbHtml.Append(" class='active'");
			}
			sbHtml.Append(">");
			sbHtml.AppendFormat("<a href='#' onclick='{0}'>{1}</a></li>", pagingModel.PageLinks[i], i);
		}
		sbHtml.Append("<li");
		if (end == pagingModel.CurrentPage)
		{
			sbHtml.Append(" class='disabled'");
		}
		sbHtml.Append(">");
		sbHtml.Append("<a href='#' aria-label='Next' ");
		if (end > pagingModel.CurrentPage)
		{
			sbHtml.AppendFormat("onclick='{0}'", pagingModel.PageLinks[pagingModel.CurrentPage + 1]);
		}
		else
		{
			sbHtml.AppendFormat("onclick='{0}'", "return false;");
		}
		sbHtml.Append(">");
		if (text.ToLower() == "ar")
		{
			sbHtml.Append("<span aria-hidden='true'>التالي &raquo;</span></a></li>");
		}
		else
		{
			sbHtml.Append("<span aria-hidden='true'>Next &raquo;</span></a></li>");
		}
		sbHtml.Append("</ul>");
		sbHtml.Append("</div>");
		sbHtml.Append("</div>");
	}

	public void RenderContainer(ContainerRenderingModel model, TextWriter outputStream)
	{
		outputStream.Write(model.InnerHtmlBlock);
	}

	public string getCssForAlignment(string alignment)
	{
		return alignment switch
		{
			"left" => "text-left", 
			"right" => "text-right", 
			"center" => "text-center", 
			"justify" => "text-justify", 
			"nowrap" => "text-nowrap", 
			_ => "", 
		};
	}
}
