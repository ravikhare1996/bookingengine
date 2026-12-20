using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCGrid.Engine;
using MVCGrid.Interfaces;
using MVCGrid.Models;
using MVCGrid.Utility;

namespace MVCGrid.Web;

public class MVCGridHandler
{
	private static object _lock = new object();

	private static bool _init = false;

	private static Dictionary<string, byte[]> _cachedBinaryResources;

	private static Dictionary<string, string> _cachedTextResources;

	public bool IsReusable => false;

	public void Init()
	{
		if (_init)
		{
			return;
		}
		lock (_lock)
		{
			if (!_init)
			{
				_cachedBinaryResources = new Dictionary<string, byte[]>();
				_cachedTextResources = new Dictionary<string, string>();
				string textResource = GetTextResource("MVCGrid.js");
				string currentExecutionFilePath = HttpContext.Current.Request.ApplicationPath.TrimEnd('/') + "/MVCGridHandler.axd";
				textResource = textResource.Replace("%%HANDLERPATH%%", currentExecutionFilePath);
				textResource = textResource.Replace("%%ERRORDETAILS%%", ConfigUtility.GetShowErrorDetailsSetting().ToString().ToLower());
				string applicationPath = HttpContext.Current.Request.ApplicationPath;
				applicationPath += "mvcgrid/grid";
				try
				{
					IUrlHelper urlHelper = MVCGrid.Utility.GridContextUtility.CreateUrlHelper();
					applicationPath = urlHelper.Action("Grid", "MVCGrid");
				}
				catch
				{
				}
				textResource = textResource.Replace("%%CONTROLLERPATH%%", applicationPath);
				_cachedTextResources.Add("MVCGrid.js", textResource);
				_cachedBinaryResources.Add("ajaxloader.gif", GetBinaryResource("ajaxloader.gif"));
				_cachedBinaryResources.Add("sort.png", GetBinaryResource("sort.png"));
				_cachedBinaryResources.Add("sortdown.png", GetBinaryResource("sortdown.png"));
				_cachedBinaryResources.Add("sortup.png", GetBinaryResource("sortup.png"));
				_init = true;
			}
		}
	}

	private static string GetTextResource(string fileSuffix)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		string name = null;
		string[] array = manifestResourceNames;
		foreach (string text in array)
		{
			if (text.Contains(fileSuffix))
			{
				name = text;
				break;
			}
		}
		string result = null;
		using (StreamReader streamReader = new StreamReader(executingAssembly.GetManifestResourceStream(name)))
		{
			result = streamReader.ReadToEnd();
		}
		return result;
	}

	private static byte[] GetBinaryResource(string fileSuffix)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		string name = null;
		string[] array = manifestResourceNames;
		foreach (string text in array)
		{
			if (text.Contains(fileSuffix))
			{
				name = text;
				break;
			}
		}
		using Stream stream = executingAssembly.GetManifestResourceStream(name);
		if (stream == null)
		{
			return null;
		}
		byte[] array2 = new byte[stream.Length];
		stream.Read(array2, 0, array2.Length);
		return array2;
	}

	public void ProcessRequest(HttpContext context)
	{
		Init();
		if (context.Request.Path.ToLower().EndsWith("/script.js"))
		{
			HandleScript(context);
		}
		else if (context.Request.Path.ToLower().EndsWith("/ajaxloader.gif"))
		{
			HandelGifImage(context, "ajaxloader.gif");
		}
		else if (context.Request.Path.ToLower().EndsWith("/sort.png"))
		{
			HandelPngImage(context, "sort.png");
		}
		else if (context.Request.Path.ToLower().EndsWith("/sortdown.png"))
		{
			HandelPngImage(context, "sortdown.png");
		}
		else if (context.Request.Path.ToLower().EndsWith("/sortup.png"))
		{
			HandelPngImage(context, "sortup.png");
		}
		else
		{
			HandleTable(context);
		}
	}

	private void HandelGifImage(HttpContext context, string imageName)
	{
		context.Response.Clear();
		context.Response.ContentType = "image/gif";
		context.Response.BinaryWrite(_cachedBinaryResources[imageName]);
		context.Response.Flush();
	}

	private void HandelPngImage(HttpContext context, string imageName)
	{
		context.Response.Clear();
		context.Response.ContentType = "image/png";
		context.Response.BinaryWrite(_cachedBinaryResources[imageName]);
		context.Response.Flush();
	}

	private void HandleTable(HttpContext context)
	{
		if (context.Session?["UserId"] == null)
		{
			context.Response.StatusCode = 401;
			return;
		}
		string text = context.Request["Name"];
		string text2 = System.Convert.ToString(context.Session["lang"]);
		setCulture(context);
		IMVCGridDefinition definitionInterface = MVCGridDefinitionTable.GetDefinitionInterface(text);
		QueryOptions options = QueryStringParser.ParseOptions(definitionInterface, context.Request);
		if (options.PageParameters.ContainsKey("CompanyId")) options.PageParameters["CompanyId"] = System.Convert.ToString(context.Session["CompanyId"]);
		if (options.PageParameters.ContainsKey("UserId")) options.PageParameters["UserId"] = System.Convert.ToString(context.Session["UserId"]);
		GridContext gridContext = GridContextUtility.Create(context, text, text2, definitionInterface, options);
		GridEngine gridEngine = new GridEngine();
		if (!gridEngine.CheckAuthorization(gridContext))
		{
			context.Response.StatusCode = 403;
			context.Response.End();
		}
		else
		{
			IMVCGridRenderingEngine renderingEngine = GridEngine.GetRenderingEngine(gridContext);
			renderingEngine.PrepareResponse(context.Response);
			gridEngine.Run(renderingEngine, gridContext, context.Response.Output);
		}
	}

	public void setCulture(HttpContext context)
	{
		string text = "";
		if (context.Session?["lang"] != null)
		{
			text = System.Convert.ToString(context.Session["lang"]);
		}
		if (text != "")
		{
			CultureInfo cultureInfo = new CultureInfo(text);
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
			Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
		}
	}

	private void HandleScript(HttpContext context)
	{
		context.Response.ContentType = "application/javascript";
		context.Response.Write(_cachedTextResources["MVCGrid.js"]);
	}
}
