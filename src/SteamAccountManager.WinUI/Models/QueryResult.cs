using System;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class QueryResult
{
	public string Status { get; set; } = "等待查询";

	public string QueryMessage { get; set; } = string.Empty;

	public string AccountName { get; set; } = string.Empty;

	public string Password { get; set; } = string.Empty;

	public string PersonaState { get; set; } = "-";

	public string AvatarUrl { get; set; } = string.Empty;

	public string Nickname { get; set; } = "-";

	public string Cs2Level { get; set; } = "-";

	public string SteamLevel { get; set; } = "-";

	public string Xp { get; set; } = "-";

	public string SteamId { get; set; } = "-";

	public string Steam17Id { get; set; } = "-";

	public string SteamEmail { get; set; } = "-";

	public string VacStatus { get; set; } = "-";

	public string CooldownStatus { get; set; } = "-";

	public string Region { get; set; } = "-";

	public string ChinaStatus { get; set; } = "-";

	public string LastLoginTime { get; set; } = "-";

	public string GcpdIp { get; set; } = "-";

	public string ServiceMedal { get; set; } = "-";

	public string AntiAddiction { get; set; } = "-";

	public string DetailText { get; set; } = "-";

	public DateTime QueriedAt { get; set; } = DateTime.Now;

	public bool HasCompletedData { get; set; }

	public bool NameChanged { get; set; }

	public bool AvatarChanged { get; set; }

	public bool SummaryChanged { get; set; }

	public bool ChinaSucceeded { get; set; }

	public bool BanSucceeded { get; set; }

	public bool UserInfoSucceeded { get; set; }

	public bool RankSucceeded { get; set; }

	public bool VacSucceeded { get; set; }

	public bool CooldownSucceeded { get; set; }

	public QueryResult Clone()
	{
		return (QueryResult)MemberwiseClone();
	}

	public static bool IsSuccessStatus(string? status)
	{
		if (!string.IsNullOrWhiteSpace(status))
		{
			switch (status)
			{
			default:
				return status.Contains("成功", StringComparison.CurrentCultureIgnoreCase);
			case "查询完成":
			case "名称已更改":
			case "头像已更改":
			case "简介已更改":
				return true;
			}
		}
		return false;
	}

	public static bool IsCanceledStatus(string? status)
	{
		return string.Equals(status, "已取消", StringComparison.Ordinal);
	}
}
