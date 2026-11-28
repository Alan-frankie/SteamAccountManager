using System;
using System.Globalization;

namespace SteamAccountManager.WinUI.Models;

public sealed record DataFileEntry(string FullPath, string Name, bool IsDirectory, DateTime LastWriteTime, long? SizeBytes, string TypeLabel, bool CanDelete)
{
	public string Glyph { get; init; } = IsDirectory ? "\ue8b7" : "\ue8a5";

	public bool IsLink { get; init; }

	public string SizeText
	{
		get
		{
			long? sizeBytes = SizeBytes;
			if (sizeBytes.HasValue)
			{
				long valueOrDefault = sizeBytes.GetValueOrDefault();
				return FormatSize(valueOrDefault);
			}
			return "—";
		}
	}

	public string ModifiedText => LastWriteTime.ToString("yyyy/MM/dd HH:mm", CultureInfo.CurrentCulture);

	private static string FormatSize(long size)
	{
		if (size < 1024)
		{
			return size.ToString("N0", CultureInfo.CurrentCulture) + " B";
		}
		string[] array = new string[6] { "KB", "MB", "GB", "TB", "PB", "EB" };
		double num = size;
		int num2 = -1;
		do
		{
			num /= 1024.0;
			num2++;
		}
		while (num >= 1024.0 && num2 < array.Length - 1);
		return num.ToString((num >= 100.0) ? "N0" : "N1", CultureInfo.CurrentCulture) + " " + array[num2];
	}
}
