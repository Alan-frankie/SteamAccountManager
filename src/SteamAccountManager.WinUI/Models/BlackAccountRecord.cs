using System;
using Newtonsoft.Json;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class BlackAccountRecord
{
	public string SteamId { get; set; } = string.Empty;

	public string AccountName { get; set; } = string.Empty;

	public string Eya { get; set; } = string.Empty;

	public string PersonaName { get; set; } = "-";

	public string StatusText { get; set; } = "-";

	public string RecentGame { get; set; } = "-";

	public string Cs2Hours { get; set; } = "-";

	public string LastPlayed { get; set; } = "-";

	public string AvatarUrl { get; set; } = string.Empty;

	public DateTime ImportedAt { get; set; } = DateTime.Now;

	[JsonIgnore]
	public bool HasEya => !string.IsNullOrWhiteSpace(Eya);

	public BlackAccountRecord Clone()
	{
		return (BlackAccountRecord)MemberwiseClone();
	}
}
