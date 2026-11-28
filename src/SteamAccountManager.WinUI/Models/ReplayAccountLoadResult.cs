using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteamAccountManager.WinUI.Models;

public sealed record ReplayAccountLoadResult(IReadOnlyList<ReplayAccountInfo> Accounts, string? ActiveAccountId, string? Error = null)
{
	public static ReplayAccountLoadResult Empty { get; } = new ReplayAccountLoadResult(Array.Empty<ReplayAccountInfo>(), null);

	[CompilerGenerated]
	private ReplayAccountLoadResult(ReplayAccountLoadResult original)
	{
		Accounts = original.Accounts;
		ActiveAccountId = original.ActiveAccountId;
		Error = original.Error;
	}
}
