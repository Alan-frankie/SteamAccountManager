namespace SteamAccountManager.WinUI.Models;

public sealed partial class AppearanceLoadResult
{
	public AppearanceSettings Settings { get; }

	public bool LoadedFromLegacy { get; }

	public string? Warning { get; }

	public AppearanceLoadResult(AppearanceSettings settings, bool loadedFromLegacy, string? warning = null)
	{
		Settings = settings;
		LoadedFromLegacy = loadedFromLegacy;
		Warning = warning;
	}
}
