using System;
using System.Collections.Generic;
using System.Linq;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ParameterCategory
{
	public string Name { get; set; } = string.Empty;

	public ParameterCategoryKind Kind { get; set; }

	public Dictionary<string, ParameterEntry> Parameters { get; } = new Dictionary<string, ParameterEntry>(StringComparer.OrdinalIgnoreCase);

	public bool IsCode => Kind == ParameterCategoryKind.Code;

	public bool IsFile => Kind == ParameterCategoryKind.File;

	public string TypeLabel
	{
		get
		{
			if (!IsCode)
			{
				return "文件类";
			}
			return "代码类";
		}
	}

	public int ParameterCount => Parameters.Count;

	public ParameterCategory Clone()
	{
		ParameterCategory parameterCategory = new ParameterCategory
		{
			Name = Name,
			Kind = Kind
		};
		foreach (ParameterEntry value in Parameters.Values)
		{
			ParameterEntry parameterEntry = value.Clone();
			parameterCategory.Parameters[parameterEntry.Name] = parameterEntry;
		}
		return parameterCategory;
	}

	public IReadOnlyList<ParameterEntry> GetOrderedParameters()
	{
		return (from entry in Parameters.Values.OrderBy<ParameterEntry, string>((ParameterEntry entry) => entry.Name, StringComparer.CurrentCultureIgnoreCase)
			select entry.Clone()).ToList();
	}
}
