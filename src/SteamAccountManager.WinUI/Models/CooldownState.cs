using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SteamAccountManager.WinUI.Models;

public static class CooldownState
{
	private static readonly string[] DateFormats = new string[12]
	{
		"yyyy-M-d HH:mm", "yyyy-M-d H:mm", "yyyy-M-d", "yyyy/M/d HH:mm", "yyyy/M/d H:mm", "yyyy/M/d", "yyyy年M月d日 HH:mm", "yyyy年M月d日 H:mm", "yyyy年M月d日", "yyyy-MM-dd HH:mm:ss",
		"yyyy-MM-ddTHH:mm:ss.FFFFFFFK", "yyyy-MM-ddTHH:mm:ssK"
	};

	public static string EffectiveDisplayText(string? cooldownStatus, string? availableTime)
	{
		string text = ((!string.IsNullOrWhiteSpace(cooldownStatus) && cooldownStatus.Trim() != "-") ? cooldownStatus.Trim() : ((string.IsNullOrWhiteSpace(availableTime) || availableTime.Trim() == "-") ? string.Empty : availableTime.Trim()));
		if (!string.IsNullOrWhiteSpace(text) && !IsBan(text) && TryExtractExpiration(text, out var expiration) && expiration <= DateTimeOffset.Now)
		{
			return "无冷却";
		}
		return text;
	}

	public static bool IsKnownAvailable(string? status)
	{
		return ContainsAny(status, "无冷却", "未冷却", "正常", "可交易", "已结束", "已过期", "可用", "未封禁", "无封禁");
	}

	public static bool IsBan(string? status)
	{
		if (ContainsAny(status, "未封禁", "无封禁", "未VAC", "无VAC"))
		{
			return false;
		}
		return ContainsAny(status, "永久封禁", "VAC", "封禁", "BAN");
	}

	public static bool IsActive(string? status, DateTimeOffset now)
	{
		if (string.IsNullOrWhiteSpace(status) || status.Trim() == "-")
		{
			return false;
		}
		string text = status.Trim();
		if (IsKnownAvailable(text))
		{
			return false;
		}
		if (IsBan(text))
		{
			return true;
		}
		if (TryExtractExpiration(text, out var expiration))
		{
			return expiration > now;
		}
		return ContainsAny(text, "冷却", "剩余", "到期");
	}

	public static bool TryExtractExpiration(string? status, out DateTimeOffset expiration)
	{
		expiration = default(DateTimeOffset);
		if (string.IsNullOrWhiteSpace(status))
		{
			return false;
		}
		string text = status.Trim();
		Match match = Regex.Match(text, "(?<date>\\d{4}[-/]\\d{1,2}[-/]\\d{1,2}(?:[ T]\\d{1,2}:\\d{2}(?::\\d{2})?)?)|\\d{4}年\\d{1,2}月\\d{1,2}日(?:\\s*\\d{1,2}:\\d{2})?", RegexOptions.CultureInvariant);
		string text2 = (match.Success ? match.Value : text);
		if (DateTimeOffset.TryParse(text2, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out expiration) || DateTimeOffset.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out expiration) || TryParseExactDate(text2, out expiration))
		{
			NormalizeDateOnlyExpiration(text2, ref expiration);
			return true;
		}
		return false;
	}

	private static bool TryParseExactDate(string candidate, out DateTimeOffset expiration)
	{
		string[] dateFormats = DateFormats;
		foreach (string format in dateFormats)
		{
			if (DateTime.TryParseExact(candidate, format, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var result))
			{
				expiration = new DateTimeOffset(result);
				return true;
			}
		}
		expiration = default(DateTimeOffset);
		return false;
	}

	private static void NormalizeDateOnlyExpiration(string candidate, ref DateTimeOffset expiration)
	{
		if (Regex.IsMatch(candidate.Trim(), "^\\d{4}[-/]\\d{1,2}[-/]\\d{1,2}$|^\\d{4}年\\d{1,2}月\\d{1,2}日$", RegexOptions.CultureInvariant))
		{
			DateTime dateTime = expiration.Date.AddDays(1.0).AddTicks(-1L);
			expiration = new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
		}
	}

	public static bool TryNormalizeExpiration(string? status, out string normalized)
	{
		normalized = string.Empty;
		if (!TryExtractExpiration(status, out var expiration))
		{
			return false;
		}
		normalized = expiration.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		return true;
	}

	private static bool ContainsAny(string? value, params string[] terms)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		foreach (string value2 in terms)
		{
			if (value.Contains(value2, StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
