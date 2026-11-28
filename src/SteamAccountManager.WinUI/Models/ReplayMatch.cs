using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayMatch
{
	[JsonProperty("matchId")]
	public string MatchId { get; set; } = string.Empty;

	[JsonProperty("ownerSteamId")]
	public string? OwnerSteamId { get; set; }

	[JsonProperty("shareCode")]
	public string? ShareCode { get; set; }

	[JsonProperty("date")]
	public string? Date { get; set; }

	[JsonProperty("timestamp")]
	public long Timestamp { get; set; }

	[JsonProperty("map")]
	public string? Map { get; set; }

	[JsonProperty("mapName")]
	public string? MapName { get; set; }

	[JsonProperty("mapLabel")]
	public string? MapLabel { get; set; }

	[JsonProperty("gameType")]
	public int GameType { get; set; }

	[JsonProperty("mode")]
	public string? Mode { get; set; }

	[JsonProperty("scoreCT")]
	public int? ScoreCt { get; set; }

	[JsonProperty("scoreT")]
	public int? ScoreT { get; set; }

	[JsonProperty("duration")]
	public int? Duration { get; set; }

	[JsonProperty("rounds")]
	public int? Rounds { get; set; }

	[JsonProperty("source")]
	public string? Source { get; set; }

	[JsonProperty("downloaded")]
	public bool Downloaded { get; set; }

	[JsonProperty("size")]
	public long Size { get; set; }

	[JsonProperty("fileName")]
	public string? FileName { get; set; }

	[JsonProperty("demoPath")]
	public string? DemoPath { get; set; }

	[JsonProperty("missing")]
	public bool Missing { get; set; }

	[JsonProperty("corrupted")]
	public bool Corrupted { get; set; }

	[JsonProperty("demoUrl")]
	public string? DemoUrl { get; set; }

	[JsonProperty("syncedAt")]
	public string? SyncedAt { get; set; }

	[JsonProperty("title")]
	public string? Title { get; set; }
}
