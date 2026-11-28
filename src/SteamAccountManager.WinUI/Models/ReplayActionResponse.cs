using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayActionResponse
{
	[JsonProperty("ok")]
	public bool Ok { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("path")]
	public string? Path { get; set; }

	[JsonProperty("kind")]
	public string? Kind { get; set; }

	[JsonProperty("selected")]
	public bool? Selected { get; set; }

	[JsonProperty("duplicate")]
	public bool Duplicate { get; set; }

	[JsonProperty("alreadyDownloaded")]
	public bool AlreadyDownloaded { get; set; }

	[JsonProperty("command")]
	public string? Command { get; set; }

	[JsonProperty("stagedPath")]
	public string? StagedPath { get; set; }

	[JsonProperty("task")]
	public ReplayTask? Task { get; set; }
}
