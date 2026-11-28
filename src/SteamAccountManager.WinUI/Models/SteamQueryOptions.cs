namespace SteamAccountManager.WinUI.Models;

public sealed partial class SteamQueryOptions
{
	public bool QueryRank { get; init; } = true;

	public bool QueryUserInfo { get; init; } = true;

	public bool QueryBanTime { get; init; } = true;

	public bool ChangeName { get; init; }

	public string NewName { get; init; } = string.Empty;

	public bool ChangeAvatar { get; init; }

	public string AvatarPath { get; init; } = string.Empty;

	public bool ChangeSummary { get; init; }

	public string NewSummary { get; init; } = string.Empty;

	public bool HasAnyQuery
	{
		get
		{
			if (!QueryRank && !QueryUserInfo)
			{
				return QueryBanTime;
			}
			return true;
		}
	}

	public bool HasAnyChange
	{
		get
		{
			if (!ChangeName && !ChangeAvatar)
			{
				return ChangeSummary;
			}
			return true;
		}
	}
}
