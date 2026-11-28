using System;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class AppearanceSettings
{
	public const string DefaultAccentColor = "#0078D7";

	public const int DefaultAcrylicTransparency = 50;

	public ThemePreference Theme { get; set; }

	public BackdropKind Backdrop { get; set; }

	public int AcrylicTransparency { get; set; } = 50;

	public string AccentColor { get; set; } = "#0078D7";

	public static AppearanceSettings CreateDefault()
	{
		return new AppearanceSettings();
	}

	public AppearanceSettings Clone()
	{
		return new AppearanceSettings
		{
			Theme = Theme,
			Backdrop = Backdrop,
			AcrylicTransparency = AcrylicTransparency,
			AccentColor = AccentColor
		};
	}

	public void Normalize()
	{
		if (!Enum.IsDefined(typeof(ThemePreference), Theme))
		{
			Theme = ThemePreference.System;
		}
		Backdrop = Backdrop switch
		{
			BackdropKind.Acrylic => BackdropKind.Acrylic, 
			BackdropKind.Solid => BackdropKind.Solid, 
			_ => BackdropKind.Acrylic, 
		};
		AcrylicTransparency = Math.Clamp(AcrylicTransparency, 0, 100);
		AccentColor = NormalizeAccentColor(AccentColor);
	}

	public static string NormalizeAccentColor(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "#0078D7";
		}
		string text = value.Trim();
		if (text.Length != 7 || text[0] != '#')
		{
			return "#0078D7";
		}
		for (int i = 1; i < text.Length; i++)
		{
			if (!Uri.IsHexDigit(text[i]))
			{
				return "#0078D7";
			}
		}
		return text.ToUpperInvariant();
	}
}
