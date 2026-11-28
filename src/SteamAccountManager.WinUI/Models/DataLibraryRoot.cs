namespace SteamAccountManager.WinUI.Models;

public sealed record DataLibraryRoot(string RootPath, string Label, bool IsActive)
{
	public bool IsReadOnly { get; init; } = true;

	public bool CanDeleteRoot { get; init; }

	public string Description { get; init; } = string.Empty;
}
