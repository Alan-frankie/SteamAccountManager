using System;

namespace SteamAccountManager.WinUI.Models;

public sealed record QueryStageProgressUpdate(string Status, int CompletedStages, int TotalStages)
{
	public double Percent
	{
		get
		{
			if (TotalStages > 0)
			{
				return Math.Clamp((double)CompletedStages * 100.0 / (double)TotalStages, 0.0, 100.0);
			}
			return 0.0;
		}
	}
}
