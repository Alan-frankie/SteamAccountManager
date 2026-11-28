using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayTaskResult
{
	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("matches")]
	public List<ReplayMatch> Matches { get; set; } = new List<ReplayMatch>();

	[JsonProperty("added")]
	public int Added { get; set; }

	[JsonProperty("updated")]
	public int Updated { get; set; }

	[JsonProperty("queued")]
	public List<ReplayTask> Queued { get; set; } = new List<ReplayTask>();

	[JsonProperty("stats")]
	public ReplayLibraryStats? Stats { get; set; }

	[JsonProperty("fileName")]
	public string? FileName { get; set; }

	[JsonProperty("stagedPath")]
	public string? StagedPath { get; set; }

	[JsonProperty("command")]
	public string? Command { get; set; }

	[JsonProperty("method")]
	public string? Method { get; set; }

	[JsonProperty("mode")]
	public string? Mode { get; set; }

	[JsonProperty("mock")]
	public bool Mock { get; set; }

	[JsonProperty("downloaded")]
	public bool Downloaded { get; set; }

	[JsonProperty("size")]
	public long Size { get; set; }

	[JsonProperty("pid")]
	public int? Pid { get; set; }
}
