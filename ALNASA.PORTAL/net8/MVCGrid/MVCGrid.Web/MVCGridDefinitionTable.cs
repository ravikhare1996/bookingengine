using System;
using System.Collections.Generic;
using System.Linq;
using MVCGrid.Interfaces;
using MVCGrid.Models;

namespace MVCGrid.Web;

public class MVCGridDefinitionTable
{
    private static readonly System.Threading.AsyncLocal<Dictionary<string, object>> Definitions = new();
    private static Dictionary<string, object> _table => Definitions.Value ??= new Dictionary<string, object>();

	public static void Add<T1>(string name, MVCGridBuilder<T1> builder)
	{
		Add(name, builder.GridDefinition);
	}

	public static void Add<T1>(string name, GridDefinition<T1> mapping)
	{
		if (_table.ContainsKey(name))
		{
			throw new ArgumentException($"There is already a grid definition with the name '{name}'.", "name");
		}
		if (mapping.RetrieveData == null)
		{
			throw new ArgumentException($"There is no RetrieveData expression defined for grid '{name}'.", "RetrieveData");
		}
		if (mapping.Sorting && string.IsNullOrWhiteSpace(mapping.DefaultSortColumn))
		{
			throw new Exception($"Grid '{name}': When sorting is enabled, a default sort column must be specified");
		}
		if (mapping.AdditionalQueryOptionNames.Count > 0)
		{
			HashSet<string> forbiddenNames = new HashSet<string>();
			forbiddenNames.Add("page");
			forbiddenNames.Add("sort");
			forbiddenNames.Add("dir");
			forbiddenNames.Add("engine");
			forbiddenNames.Add("pagesize");
			forbiddenNames.Add("cols");
			mapping.GetColumns().ToList().ForEach(delegate(IMVCGridColumn col)
			{
				forbiddenNames.Add(col.ColumnName);
			});
			foreach (string item in forbiddenNames)
			{
				if (mapping.AdditionalQueryOptionNames.Contains(item, StringComparer.InvariantCultureIgnoreCase))
				{
					throw new Exception($"Grid '{name}': Invalid additional query option name: '{item}'. Cannot be column name or reserved keyword.");
				}
			}
		}
		_table.Add(name, mapping);
	}

	public static GridDefinition<T1> GetDefinition<T1>(string name)
	{
		return (GridDefinition<T1>)GetDefinitionInterface(name);
	}

	internal static IMVCGridDefinition GetDefinitionInterface(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		if (!_table.ContainsKey(name))
		{
			throw new Exception($"There is no grid defined with the name '{name}'");
		}
		return (IMVCGridDefinition)_table[name];
	}

	public static void Clear()
	{
        Definitions.Value = new Dictionary<string, object>();
	}
}
