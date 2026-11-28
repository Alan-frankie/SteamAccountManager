namespace SteamAccountManager.WinUI.Models;

public sealed record ReplayAccountCredential(string Id, string? SteamId, string? AccountName, string RefreshToken)
{
	public override string ToString()
	{
		return $"ReplayAccountCredential {{ Id = {Id}, AccountName = {AccountName ?? string.Empty} }}";
	}
}
