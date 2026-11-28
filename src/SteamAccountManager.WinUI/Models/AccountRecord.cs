using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class AccountRecord
{
	[JsonProperty("account")]
	public string Account { get; set; } = string.Empty;

	[JsonProperty("password")]
	public string Password { get; set; } = string.Empty;

	[JsonProperty("email")]
	public string Email { get; set; } = string.Empty;

	[JsonProperty("email_password")]
	public string EmailPassword { get; set; } = string.Empty;

	[JsonProperty("nickname")]
	public string Nickname { get; set; } = string.Empty;

	[JsonProperty("steamid")]
	public string SteamId { get; set; } = string.Empty;

	[JsonProperty("steam17_id")]
	public string Steam17Id { get; set; } = string.Empty;

	[JsonProperty("avatar_url")]
	public string AvatarUrl { get; set; } = string.Empty;

	[JsonProperty("persona_state")]
	public string PersonaState { get; set; } = string.Empty;

	[JsonProperty("vac_status")]
	public string VacStatus { get; set; } = string.Empty;

	[JsonProperty("cooldown_status")]
	public string CooldownStatus { get; set; } = string.Empty;

	[JsonProperty("steam_last_login")]
	public string SteamLastLogin { get; set; } = string.Empty;

	[JsonProperty("steam_last_login_query_time")]
	public string SteamLastLoginQueryTime { get; set; } = string.Empty;

	[JsonProperty("region")]
	public string Region { get; set; } = string.Empty;

	[JsonProperty("china_status")]
	public string ChinaStatus { get; set; } = string.Empty;

	[JsonProperty("steam_email")]
	public string SteamEmail { get; set; } = string.Empty;

	[JsonProperty("steam_level")]
	public string SteamLevel { get; set; } = string.Empty;

	[JsonProperty("cs2_rank")]
	public string Cs2Rank { get; set; } = string.Empty;

	[JsonProperty("gcpd_ip")]
	public string GcpdIp { get; set; } = string.Empty;

	[JsonProperty("service_medal")]
	public string ServiceMedal { get; set; } = string.Empty;

	[JsonProperty("xp")]
	public string Xp { get; set; } = string.Empty;

	[JsonProperty("anti_addiction")]
	public string AntiAddiction { get; set; } = string.Empty;

	[JsonProperty("status")]
	public bool Status { get; set; } = true;

	[JsonProperty("available_time")]
	public string AvailableTime { get; set; } = string.Empty;

	[JsonProperty("remarks")]
	public string Remarks { get; set; } = string.Empty;

	[JsonProperty("shortcut")]
	public string Shortcut { get; set; } = string.Empty;

	[JsonProperty("cooldown_count")]
	public int CooldownCount { get; set; }

	[JsonProperty("server")]
	public string Server { get; set; } = string.Empty;

	[JsonProperty("selected_state")]
	public bool SelectedState { get; set; }

	[JsonProperty("tag")]
	public string Tag { get; set; } = string.Empty;

	[JsonProperty("query_status")]
	public string QueryStatus { get; set; } = "等待查询";

	[JsonProperty("query_message")]
	public string QueryMessage { get; set; } = string.Empty;

	[JsonProperty("last_query_time")]
	public string LastQueryTime { get; set; } = string.Empty;

	[JsonExtensionData]
	public IDictionary<string, JToken>? AdditionalData { get; set; }

	[JsonIgnore]
	public CredentialKey CredentialKey => new CredentialKey(Account, Password, Email, EmailPassword);

	[JsonIgnore]
	public string DuplicateKey
	{
		get
		{
			return string.Join("\u001f", new string[] { Account, Password, Email, EmailPassword });
		}
	}

	[JsonIgnore]
	public bool IsInCooldown
	{
		get
		{
			DateTimeOffset now = DateTimeOffset.Now;
			if (TryParseAvailableTime(out var available) && available > now)
			{
				return true;
			}
			if (!CooldownState.IsBan(VacStatus))
			{
				return CooldownState.IsActive(CooldownStatus, now);
			}
			return true;
		}
	}

	[JsonIgnore]
	public string AvailableDisplay
	{
		get
		{
			DateTimeOffset now = DateTimeOffset.Now;
			if (!TryParseAvailableTime(out var available) || available <= now)
			{
				return "可用";
			}
			TimeSpan timeSpan = available - now;
			if (!(timeSpan.TotalDays >= 1.0))
			{
				if (!(timeSpan.TotalHours >= 1.0))
				{
					return $"{(int)Math.Max(0.0, timeSpan.TotalMinutes)}分钟后";
				}
				return $"{(int)timeSpan.TotalHours}小时 {timeSpan.Minutes}分钟后";
			}
			return $"{(int)timeSpan.TotalDays}天 {timeSpan.Hours}小时后";
		}
	}

	[JsonIgnore]
	public string MaskedPassword
	{
		get
		{
			if (!string.IsNullOrEmpty(Password))
			{
				return new string('●', Math.Min(Password.Length, 8));
			}
			return string.Empty;
		}
	}

	[JsonIgnore]
	public string MaskedEmailPassword
	{
		get
		{
			if (!string.IsNullOrEmpty(EmailPassword))
			{
				return new string('●', Math.Min(EmailPassword.Length, 8));
			}
			return string.Empty;
		}
	}

	private bool TryParseAvailableTime(out DateTimeOffset available)
	{
		if (CooldownState.TryExtractExpiration(AvailableTime, out available))
		{
			return true;
		}
		return CooldownState.TryExtractExpiration(CooldownStatus, out available);
	}

	public AccountRecord Clone()
	{
		AccountRecord obj = (AccountRecord)MemberwiseClone();
		obj.AdditionalData = ((AdditionalData == null) ? null : new Dictionary<string, JToken>(AdditionalData));
		return obj;
	}

	public static AccountRecord CreateBlank()
	{
		return new AccountRecord
		{
			Status = true,
			SelectedState = false
		};
	}

	public void NormalizeForSave()
	{
		SelectedState = false;
		CooldownCount = Math.Max(0, CooldownCount);
		if (Account == null)
		{
			string text = (Account = string.Empty);
		}
		if (Password == null)
		{
			string text = (Password = string.Empty);
		}
		if (Email == null)
		{
			string text = (Email = string.Empty);
		}
		if (EmailPassword == null)
		{
			string text = (EmailPassword = string.Empty);
		}
		if (Nickname == null)
		{
			string text = (Nickname = string.Empty);
		}
		if (SteamId == null)
		{
			string text = (SteamId = string.Empty);
		}
		if (Steam17Id == null)
		{
			string text = (Steam17Id = string.Empty);
		}
		if (AvatarUrl == null)
		{
			string text = (AvatarUrl = string.Empty);
		}
		if (PersonaState == null)
		{
			string text = (PersonaState = string.Empty);
		}
		if (VacStatus == null)
		{
			string text = (VacStatus = string.Empty);
		}
		if (CooldownStatus == null)
		{
			string text = (CooldownStatus = string.Empty);
		}
		if (SteamLastLogin == null)
		{
			string text = (SteamLastLogin = string.Empty);
		}
		if (SteamLastLoginQueryTime == null)
		{
			string text = (SteamLastLoginQueryTime = string.Empty);
		}
		if (Region == null)
		{
			string text = (Region = string.Empty);
		}
		if (ChinaStatus == null)
		{
			string text = (ChinaStatus = string.Empty);
		}
		if (SteamEmail == null)
		{
			string text = (SteamEmail = string.Empty);
		}
		if (SteamLevel == null)
		{
			string text = (SteamLevel = string.Empty);
		}
		if (Cs2Rank == null)
		{
			string text = (Cs2Rank = string.Empty);
		}
		if (GcpdIp == null)
		{
			string text = (GcpdIp = string.Empty);
		}
		if (ServiceMedal == null)
		{
			string text = (ServiceMedal = string.Empty);
		}
		if (Xp == null)
		{
			string text = (Xp = string.Empty);
		}
		if (AntiAddiction == null)
		{
			string text = (AntiAddiction = string.Empty);
		}
		if (AvailableTime == null)
		{
			string text = (AvailableTime = string.Empty);
		}
		if (Remarks == null)
		{
			string text = (Remarks = string.Empty);
		}
		if (Shortcut == null)
		{
			string text = (Shortcut = string.Empty);
		}
		if (Server == null)
		{
			string text = (Server = string.Empty);
		}
		if (Tag == null)
		{
			string text = (Tag = string.Empty);
		}
		QueryStatus = (string.IsNullOrWhiteSpace(QueryStatus) ? "等待查询" : QueryStatus.Trim());
		if (QueryMessage == null)
		{
			string text = (QueryMessage = string.Empty);
		}
		if (LastQueryTime == null)
		{
			string text = (LastQueryTime = string.Empty);
		}
	}
}
