using System;
using System.Collections.Generic;

namespace SteamAccountManager.WinUI.Models;

public sealed record ParameterLoadResult(bool Success, string Message, IReadOnlyList<ParameterCategory> Categories)
{
	public static ParameterLoadResult Failed(string message)
	{
		return new ParameterLoadResult(Success: false, message, Array.Empty<ParameterCategory>());
	}
}
