using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Interfaces;

namespace MVCGrid.Models;

public class TemplateModel
{
	public string Value { get; set; }

	public IMVCGridColumn GridColumn { get; set; }

	public dynamic Item { get; set; }

	public GridContext GridContext { get; set; }

	public Row Row { get; set; }

	public IUrlHelper Url => GridContext.UrlHelper;
}
