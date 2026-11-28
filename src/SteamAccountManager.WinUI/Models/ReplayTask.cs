using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayTask
{
	[JsonProperty("id")]
	public string Id { get; set; } = string.Empty;

	[JsonProperty("type")]
	public string Type { get; set; } = string.Empty;

	[JsonProperty("label")]
	public string Label { get; set; } = string.Empty;

	[JsonProperty("matchId")]
	public string? MatchId { get; set; }

	[JsonProperty("state")]
	public string State { get; set; } = string.Empty;

	[JsonProperty("progress")]
	public int Progress { get; set; }

	[JsonProperty("phase")]
	public string? Phase { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; } = string.Empty;

	[JsonProperty("error")]
	public string? Error { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("finishedAt")]
	public string? FinishedAt { get; set; }

	[JsonProperty("result")]
	public ReplayTaskResult? Result { get; set; }
}
