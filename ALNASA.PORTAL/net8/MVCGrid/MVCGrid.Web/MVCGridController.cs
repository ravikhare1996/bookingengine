using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Engine;
using MVCGrid.Interfaces;
using MVCGrid.Models;
using MVCGrid.Utility;

namespace MVCGrid.Web;

public class MVCGridController : Controller
{
	public ActionResult Grid()
	{
		HttpContext current = System.Web.HttpContext.Current;
		if (current.Session?["UserId"] == null) return StatusCode(401);
		string text = current.Request["Name"];
		string language = current.Request["lang"];
		IMVCGridDefinition definitionInterface = MVCGridDefinitionTable.GetDefinitionInterface(text);
		QueryOptions options = QueryStringParser.ParseOptions(definitionInterface, current.Request);
		if (options.PageParameters.ContainsKey("CompanyId")) options.PageParameters["CompanyId"] = System.Convert.ToString(current.Session["CompanyId"]);
		if (options.PageParameters.ContainsKey("UserId")) options.PageParameters["UserId"] = System.Convert.ToString(current.Session["UserId"]);
		GridContext gridContext = GridContextUtility.Create(current, text, language, definitionInterface, options);
		GridEngine gridEngine = new GridEngine();
		if (!gridEngine.CheckAuthorization(gridContext))
		{
			return StatusCode(403, "Access denied");
		}
		RenderingModel model = gridEngine.GenerateModel(gridContext);
		return PartialView(definitionInterface.ViewPath, model);
	}
}
