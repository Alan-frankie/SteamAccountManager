using System.Collections.Generic;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayAccountCollection
{
	[JsonProperty("schemaVersion")]
	public int SchemaVersion { get; set; } = 2;

	[JsonProperty("activeAccountId")]
	public string? ActiveAccountId { get; set; }

	[JsonProperty("accounts")]
	public List<ReplayAccountRecord> Accounts { get; set; } = new List<ReplayAccountRecord>();
}
