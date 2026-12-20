using System;
using System.Collections.Generic;
using System.Configuration;
using MVCGrid.Models;

namespace MVCGrid.Interfaces;

public interface IMVCGridDefinition
{
	string QueryStringPrefix { get; }

	bool PreloadData { get; }

	bool QueryOnPageLoad { get; set; }

	bool Paging { get; set; }

	int ItemsPerPage { get; set; }

	bool Sorting { get; set; }

	string DefaultSortColumn { get; set; }

	SortDirection DefaultSortDirection { get; set; }

	string NoResultsMessage { get; set; }

	string ClientSideLoadingMessageFunctionName { get; set; }

	string ClientSideLoadingCompleteFunctionName { get; set; }

	bool Filtering { get; set; }

	[Obsolete("RenderingEngine is obsolete. Please user RenderingEngines and DefaultRenderingEngineName")]
	Type RenderingEngine { get; set; }

	Type TemplatingEngine { get; set; }

	Dictionary<string, object> AdditionalSettings { get; set; }

	RenderingMode RenderingMode { get; set; }

	string ViewPath { get; set; }

	string ContainerViewPath { get; set; }

	string ErrorMessageHtml { get; set; }

	HashSet<string> AdditionalQueryOptionNames { get; set; }

	HashSet<string> PageParameterNames { get; set; }

	bool AllowChangingPageSize { get; set; }

	int? MaxItemsPerPage { get; set; }

	AuthorizationType AuthorizationType { get; set; }

	ProviderSettingsCollection RenderingEngines { get; set; }

	string DefaultRenderingEngineName { get; set; }

	IEnumerable<IMVCGridColumn> GetColumns();

	T GetAdditionalSetting<T>(string name, T defaultValue);
}
