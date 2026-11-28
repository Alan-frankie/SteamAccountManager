using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayLoginState
{
	[JsonProperty("phase")]
	public string Phase { get; set; } = "idle";

	[JsonProperty("kind")]
	public string? Kind { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; } = string.Empty;

	[JsonProperty("error")]
	public string? Error { get; set; }

	[JsonProperty("errorCode")]
	public string? ErrorCode { get; set; }

	[JsonProperty("qrDataUrl")]
	public string? QrDataUrl { get; set; }

	[JsonProperty("qrChallengeUrl")]
	public string? QrChallengeUrl { get; set; }

	[JsonProperty("expiresAt")]
	public long? ExpiresAt { get; set; }

	[JsonProperty("accountName")]
	public string? AccountName { get; set; }

	[JsonProperty("steamID")]
	public string? SteamId { get; set; }

	[JsonProperty("canSubmitCode")]
	public bool CanSubmitCode { get; set; }

	[JsonProperty("actions")]
	public List<ReplayLoginAction> Actions { get; set; } = new List<ReplayLoginAction>();

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }
}
