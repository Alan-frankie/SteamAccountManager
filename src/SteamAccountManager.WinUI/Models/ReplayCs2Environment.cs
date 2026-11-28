using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayCs2Environment
{
	[JsonProperty("detected")]
	public bool Detected { get; set; }

	[JsonProperty("csgoPath")]
	public string? CsgoPath { get; set; }

	[JsonProperty("gamePath")]
	public string? GamePath { get; set; }

	[JsonProperty("installPath")]
	public string? InstallPath { get; set; }

	[JsonProperty("replaysPath")]
	public string? ReplaysPath { get; set; }

	[JsonProperty("source")]
	public string? Source { get; set; }
}
