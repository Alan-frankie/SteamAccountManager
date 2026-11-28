using System;
using System.Collections.Generic;

namespace SteamAccountManager.WinUI.Models;

public sealed record AccountBackupPreview
{
	public IReadOnlyList<AccountBackupPreviewRow> Rows { get; init; } = Array.Empty<AccountBackupPreviewRow>();

	public int TotalCount { get; init; }

	public bool IsEncrypted { get; init; }

	public string Message { get; init; } = string.Empty;

	public bool IsTruncated { get; init; }
}
