using System.Linq;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayAccountInfo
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

	[JsonProperty("savedAt")]
	public string? SavedAt { get; set; }

	[JsonProperty("lastUsedAt")]
	public string? LastUsedAt { get; set; }

	[JsonProperty("isActive")]
	public bool IsActive { get; set; }

	[JsonIgnore]
	public string Nickname => FirstNonEmpty(PersonaName, AccountName, "未记录昵称");

	[JsonIgnore]
	public bool IsCurrent => IsActive;

	[JsonIgnore]
	public string DisplayName => FirstNonEmpty(PersonaName, AccountName, SteamId, "Steam 账号");

	[JsonIgnore]
	public string Detail => BuildDetail();

	public ReplayAccountInfo Clone()
	{
		return (ReplayAccountInfo)MemberwiseClone();
	}

	private string BuildDetail()
	{
		string text = FirstNonEmpty(AccountName, "未记录账号名");
		string text2 = FirstNonEmpty(SteamId, "SteamID 未记录");
		string text3 = (IsActive ? " · 当前" : string.Empty);
		return text + " · " + text2 + text3;
	}

	private static string FirstNonEmpty(params string?[] values)
	{
		return values.FirstOrDefault((string value) => !string.IsNullOrWhiteSpace(value))?.Trim() ?? string.Empty;
	}
}
