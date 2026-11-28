using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayStatusSnapshot
{
	[JsonProperty("app")]
	public ReplayAppInfo? App { get; set; }

	[JsonProperty("config")]
	public ReplayConfigInfo? Config { get; set; }

	[JsonProperty("session")]
	public ReplaySession? Session { get; set; }

	[JsonProperty("login")]
	public ReplayLoginState? Login { get; set; }

	[JsonProperty("environment")]
	public ReplayEnvironment? Environment { get; set; }

	[JsonProperty("library")]
	public ReplayLibraryStats? Library { get; set; }

	[JsonProperty("demoDirWritable")]
	public bool DemoDirWritable { get; set; }

	[JsonProperty("gcBusy")]
	public bool GcBusy { get; set; }

	[JsonProperty("profileQueriesActive")]
	public int ProfileQueriesActive { get; set; }

	[JsonProperty("activeTasks")]
	public int ActiveTasks { get; set; }

	[JsonProperty("tasks")]
	public List<ReplayTask> Tasks { get; set; } = new List<ReplayTask>();
}
