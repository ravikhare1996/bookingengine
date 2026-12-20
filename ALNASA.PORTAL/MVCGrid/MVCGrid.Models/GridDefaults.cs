using System;
using System.Collections.Generic;
using System.Configuration;
using MVCGrid.Interfaces;
using MVCGrid.Templating;

namespace MVCGrid.Models;

public class GridDefaults : IMVCGridDefinition
{
	public bool PreloadData { get; set; }

	public bool QueryOnPageLoad { get; set; }

	public bool Paging { get; set; }

	public int ItemsPerPage { get; set; }

	public bool Sorting { get; set; }

	public string DefaultSortColumn { get; set; }

	public SortDirection DefaultSortDirection { get; set; }

	public string NoResultsMessage { get; set; }

	public string ClientSideLoadingMessageFunctionName { get; set; }

	public string ClientSideLoadingCompleteFunctionName { get; set; }

	public bool Filtering { get; set; }

	[Obsolete("RenderingEngine is obsolete. Please user RenderingEngines and DefaultRenderingEngineName")]
	public Type RenderingEngine
	{
		get
		{
			if (RenderingEngines[DefaultRenderingEngineName] == null)
			{
				return null;
			}
			string type = RenderingEngines[DefaultRenderingEngineName].Type;
			return Type.GetType(type, throwOnError: true);
		}
		set
		{
			string assemblyQualifiedName = value.AssemblyQualifiedName;
			string name = value.Name;
			RenderingEngines.Add(new ProviderSettings(name, assemblyQualifiedName));
			DefaultRenderingEngineName = name;
		}
	}

	public Type TemplatingEngine { get; set; }

	public Dictionary<string, object> AdditionalSettings { get; set; }

	public RenderingMode RenderingMode { get; set; }

	public string ViewPath { get; set; }

	public string ContainerViewPath { get; set; }

	public string QueryStringPrefix { get; set; }

	public string ErrorMessageHtml { get; set; }

	public HashSet<string> AdditionalQueryOptionNames { get; set; }

	public HashSet<string> PageParameterNames { get; set; }

	public bool AllowChangingPageSize { get; set; }

	public int? MaxItemsPerPage { get; set; }

	public AuthorizationType AuthorizationType { get; set; }

	public ProviderSettingsCollection RenderingEngines { get; set; }

	public string DefaultRenderingEngineName { get; set; }

	public GridDefaults()
	{
		PreloadData = true;
		QueryOnPageLoad = true;
		Paging = false;
		ItemsPerPage = 20;
		Sorting = false;
		DefaultSortColumn = null;
		DefaultSortDirection = SortDirection.Unspecified;
		NoResultsMessage = "No results.";
		ClientSideLoadingMessageFunctionName = null;
		ClientSideLoadingCompleteFunctionName = null;
		Filtering = false;
		TemplatingEngine = typeof(SimpleTemplatingEngine);
		AdditionalSettings = new Dictionary<string, object>();
		RenderingMode = RenderingMode.RenderingEngine;
		ViewPath = "~/Views/MVCGrid/_Grid.cshtml";
		ContainerViewPath = null;
		ErrorMessageHtml = "<div class=\"alert alert-warning\" role=\"alert\">There was a problem loading the grid.</div>";
		AdditionalQueryOptionNames = new HashSet<string>();
		PageParameterNames = new HashSet<string>();
		AllowChangingPageSize = false;
		MaxItemsPerPage = null;
		AuthorizationType = AuthorizationType.AllowAnonymous;
		RenderingEngines = new ProviderSettingsCollection();
		RenderingEngines.Add(new ProviderSettings("BootstrapRenderingEngine", "MVCGrid.Rendering.BootstrapRenderingEngine, MVCGrid"));
		RenderingEngines.Add(new ProviderSettings("Export", "MVCGrid.Rendering.CsvRenderingEngine, MVCGrid"));
		DefaultRenderingEngineName = "BootstrapRenderingEngine";
	}

	public IEnumerable<IMVCGridColumn> GetColumns()
	{
		throw new NotImplementedException();
	}

	public T GetAdditionalSetting<T>(string name, T defaultValue)
	{
		throw new NotImplementedException();
	}
}
