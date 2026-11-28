namespace SteamAccountManager.WinUI.Models;

public sealed partial class ParsedEyaRecord
{
	public string SteamId { get; set; } = string.Empty;

	public string Token { get; set; } = string.Empty;

	public string AccountName { get; set; } = string.Empty;
}
