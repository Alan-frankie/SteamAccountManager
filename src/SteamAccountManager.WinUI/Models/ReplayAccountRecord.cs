using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayAccountRecord
{
	[JsonProperty("id")]
	public string Id { get; set; } = string.Empty;

	[JsonProperty("steamID")]
	public string? SteamId { get; set; }

	[JsonProperty("steam17ID")]
	public string? Steam17Id { get; set; }

	[JsonProperty("accountName")]
	public string? AccountName { get; set; }

	[JsonProperty("personaName")]
	public string? PersonaName { get; set; }

	[JsonProperty("personaState")]
	public string? PersonaState { get; set; }

	[JsonProperty("avatarUrl")]
	public string? AvatarUrl { get; set; }

	[JsonProperty("cs2Level")]
	public string? Cs2Level { get; set; }

	[JsonProperty("steamLevel")]
	public string? SteamLevel { get; set; }

	[JsonProperty("xp")]
	public string? Xp { get; set; }

	[JsonProperty("vacStatus")]
	public string? VacStatus { get; set; }

	[JsonProperty("cooldownStatus")]
	public string? CooldownStatus { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("chinaStatus")]
	public string? ChinaStatus { get; set; }

	[JsonProperty("lastLoginTime")]
	public string? LastLoginTime { get; set; }

	[JsonProperty("steamEmail")]
	public string? SteamEmail { get; set; }

	[JsonProperty("gcpdIp")]
	public string? GcpdIp { get; set; }

	[JsonProperty("serviceMedal")]
	public string? ServiceMedal { get; set; }

	[JsonProperty("antiAddiction")]
	public string? AntiAddiction { get; set; }

	[JsonProperty("detailText")]
	public string? DetailText { get; set; }

	[JsonProperty("lastQueryTime")]
	public string? LastQueryTime { get; set; }

	[JsonProperty("querySucceeded")]
	public bool QuerySucceeded { get; set; }

	[JsonProperty("profileComplete")]
	public bool ProfileComplete { get; set; }

	[JsonProperty("queryMessage")]
	public string? QueryMessage { get; set; }

	[JsonProperty("refreshToken")]
	public string? RefreshToken { get; set; }

	[JsonProperty("steamPassword")]
	public string? SteamPassword { get; set; }

	[JsonProperty("savedAt")]
	public string? SavedAt { get; set; }

	[JsonProperty("lastUsedAt")]
	public string? LastUsedAt { get; set; }
}
