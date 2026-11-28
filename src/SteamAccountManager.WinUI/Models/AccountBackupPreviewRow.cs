namespace SteamAccountManager.WinUI.Models;

public sealed record AccountBackupPreviewRow
{
	public string AccountName { get; init; } = string.Empty;

	public string Email { get; init; } = string.Empty;

	public string Status { get; init; } = string.Empty;

	public string Cooldown { get; init; } = string.Empty;

	public string Remark { get; init; } = string.Empty;
}
