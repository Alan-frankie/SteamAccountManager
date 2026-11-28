using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using SteamAccountManager.WinUI.Models;
using SteamAccountManager.WinUI.Services;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace SteamAccountManager.WinUI.Helpers;

public static class ThemeHelper
{
	public static void SetTheme(ElementTheme theme)
	{
		AppearanceSettings settings = AppearanceSettingsService.Load().Settings;
		settings.Theme = ToThemePreference(theme);
		AppearanceSettingsService.Save(settings);
		ApplyTheme(settings.Theme);
	}

	public static void ApplyTheme(ThemePreference theme)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			mainWindow.SetRootTheme(ToElementTheme(theme));
			RefreshTextResources(mainWindow.AppearanceRoot.ActualTheme);
		}
		else
		{
			RefreshTextResources(theme switch
			{
				ThemePreference.Light => ElementTheme.Light, 
				ThemePreference.Dark => ElementTheme.Dark, 
				_ => (Application.Current.RequestedTheme == ApplicationTheme.Light) ? ElementTheme.Light : ElementTheme.Dark, 
			});
		}
	}

	public static ElementTheme GetCurrentTheme()
	{
		return ToElementTheme(AppearanceSettingsService.Load().Settings.Theme);
	}

	public static void ApplyAccentColorOnStartup()
	{
		ApplyAccentColor(ParseAccentColor(AppearanceSettingsService.Load().Settings.AccentColor));
	}

	public static void SaveAccentColor(Color accentColor)
	{
		AppearanceSettings settings = AppearanceSettingsService.Load().Settings;
		settings.AccentColor = ToHex(accentColor);
		AppearanceSettingsService.Save(settings);
		ApplyAccentColor(accentColor);
	}

	public static void ApplyAccentColor(Color accentColor)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			mainWindow.ApplyAccentColor(accentColor);
			return;
		}
		UpdateAllAccentColorResources(accentColor);
		RefreshUIForAccentColor();
	}

	public static void UpdateCoreAccentColorResources(Color accentColor)
	{
		try
		{
			SolidColorBrush value = new SolidColorBrush(accentColor);
			SafeUpdateResource("SystemAccentColor", accentColor);
			SafeUpdateResource("SystemAccentColorLight1", LightenColor(accentColor, 0.2f));
			SafeUpdateResource("SystemAccentColorDark1", DarkenColor(accentColor, 0.2f));
			SafeUpdateResource("SystemControlHighlightAccentBrush", value);
			SafeUpdateResource("SystemControlForegroundAccentBrush", value);
			SafeUpdateResource("AccentButtonBackground", value);
			SafeUpdateResource("AccentFillColorDefaultBrush", value);
			SafeUpdateResource("ToggleSwitchFillOn", value);
			SafeUpdateResource("SliderTrackValueFill", value);
		}
		catch
		{
		}
	}

	public static void UpdateAllAccentColorResources(Color accentColor)
	{
		try
		{
			SolidColorBrush value = new SolidColorBrush(accentColor);
			SolidColorBrush value2 = new SolidColorBrush(LightenColor(accentColor, 0.2f));
			SolidColorBrush value3 = new SolidColorBrush(LightenColor(accentColor, 0.4f));
			SolidColorBrush value4 = new SolidColorBrush(DarkenColor(accentColor, 0.2f));
			SafeUpdateResource("SystemAccentColor", accentColor);
			SafeUpdateResource("SystemAccentColorLight1", LightenColor(accentColor, 0.2f));
			SafeUpdateResource("SystemAccentColorLight2", LightenColor(accentColor, 0.4f));
			SafeUpdateResource("SystemAccentColorLight3", LightenColor(accentColor, 0.6f));
			SafeUpdateResource("SystemAccentColorDark1", DarkenColor(accentColor, 0.2f));
			SafeUpdateResource("SystemAccentColorDark2", DarkenColor(accentColor, 0.4f));
			SafeUpdateResource("SystemAccentColorDark3", DarkenColor(accentColor, 0.6f));
			SafeUpdateResource("SystemControlHighlightAccentBrush", value);
			SafeUpdateResource("SystemControlForegroundAccentBrush", value);
			SafeUpdateResource("SystemControlHighlightAltAccentBrush", value);
			SafeUpdateResource("AccentButtonBackground", value);
			SafeUpdateResource("AccentFillColorDefaultBrush", value);
			SafeUpdateResource("ToggleSwitchFillOn", value);
			SafeUpdateResource("ToggleSwitchFillOnPointerOver", value2);
			SafeUpdateResource("ToggleSwitchFillOnPressed", value4);
			SafeUpdateResource("ToggleSwitchStrokeOn", value);
			SafeUpdateResource("ToggleSwitchStrokeOnPointerOver", value2);
			SafeUpdateResource("ToggleSwitchStrokeOnPressed", value4);
			SafeUpdateResource("SliderTrackValueFill", value);
			SafeUpdateResource("SliderTrackValueFillPointerOver", value2);
			SafeUpdateResource("SliderTrackValueFillPressed", value4);
			SafeUpdateResource("SliderThumbBackground", value);
			SafeUpdateResource("SliderThumbBackgroundPointerOver", value2);
			SafeUpdateResource("SliderThumbBackgroundPressed", value4);
			SafeUpdateResource("SystemControlHighlightAccentRevealBorderBrush", value2);
			SafeUpdateResource("SystemControlHighlightAccentRevealBackgroundBrush", value3);
		}
		catch
		{
		}
	}

	public static void UpdateAccentColorResources(Color accentColor)
	{
		UpdateAllAccentColorResources(accentColor);
	}

	public static void RefreshUIForAccentColor()
	{
		try
		{
			if (App.MainWindow is MainWindow mainWindow)
			{
				mainWindow.ForceRefreshUI();
				FlyoutAppearanceService.ApplyFromSettings();
			}
		}
		catch
		{
		}
	}

	public static Color GetCurrentAccentColor()
	{
		return ParseAccentColor(AppearanceSettingsService.Load().Settings.AccentColor);
	}

	public static Brush GetPrimaryTextBrush()
	{
		return GetApplicationBrush("AppTextPrimaryBrush", GetNeutralColor(primary: true));
	}

	public static Brush GetSecondaryTextBrush()
	{
		return GetApplicationBrush("AppTextSecondaryBrush", GetNeutralColor(primary: false));
	}

	public static Brush GetTertiaryTextBrush()
	{
		return GetApplicationBrush("AppTextTertiaryBrush", GetTertiaryTextColor(ResolveEffectiveTheme() == ElementTheme.Light));
	}

	public static Brush GetDisabledTextBrush()
	{
		return GetApplicationBrush("AppTextDisabledBrush", GetDisabledTextColor());
	}

	public static void RefreshTextResources(ElementTheme actualTheme)
	{
		if (actualTheme == ElementTheme.Default)
		{
			actualTheme = ResolveEffectiveTheme();
		}
		bool isLight = actualTheme == ElementTheme.Light;
		UpdateBrushResource("AppTextPrimaryBrush", GetPrimaryTextColor(isLight));
		UpdateBrushResource("AppTextSecondaryBrush", GetSecondaryTextColor(isLight));
		UpdateBrushResource("AppTextTertiaryBrush", GetTertiaryTextColor(isLight));
		UpdateBrushResource("AppTextDisabledBrush", GetDisabledTextColor());
	}

	public static Brush GetErrorTextBrush()
	{
		try
		{
			if (new AccessibilitySettings().HighContrast && Application.Current.Resources.TryGetValue("SystemControlForegroundBaseHighBrush", out var value) && value is Brush result)
			{
				return result;
			}
		}
		catch
		{
		}
		return new SolidColorBrush(IsLightTheme() ? Color.FromArgb(byte.MaxValue, 196, 43, 28) : Color.FromArgb(byte.MaxValue, byte.MaxValue, 153, 144));
	}

	public static Color ParseAccentColor(string? colorHex)
	{
		string text = AppearanceSettings.NormalizeAccentColor(colorHex);
		byte r = Convert.ToByte(text.Substring(1, 2), 16);
		byte g = Convert.ToByte(text.Substring(3, 2), 16);
		byte b = Convert.ToByte(text.Substring(5, 2), 16);
		return Color.FromArgb(byte.MaxValue, r, g, b);
	}

	public static string ToHex(Color color)
	{
		return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
	}

	public static ElementTheme ToElementTheme(ThemePreference theme)
	{
		return theme switch
		{
			ThemePreference.Light => ElementTheme.Light, 
			ThemePreference.Dark => ElementTheme.Dark, 
			_ => ElementTheme.Default, 
		};
	}

	public static ThemePreference ToThemePreference(ElementTheme theme)
	{
		return theme switch
		{
			ElementTheme.Light => ThemePreference.Light, 
			ElementTheme.Dark => ThemePreference.Dark, 
			_ => ThemePreference.System, 
		};
	}

	private static void SafeUpdateResource(string key, object value)
	{
		try
		{
			if (Application.Current.Resources.ContainsKey(key))
			{
				Application.Current.Resources[key] = value;
			}
			else
			{
				Application.Current.Resources.Add(key, value);
			}
		}
		catch
		{
		}
	}

	private static Brush GetApplicationBrush(string key, Color fallback)
	{
		try
		{
			if (Application.Current.Resources.TryGetValue(key, out var value) && value is Brush result)
			{
				return result;
			}
		}
		catch
		{
		}
		return new SolidColorBrush(fallback);
	}

	private static Color GetNeutralColor(bool primary)
	{
		bool isLight = ResolveEffectiveTheme() == ElementTheme.Light;
		if (!primary)
		{
			return GetSecondaryTextColor(isLight);
		}
		return GetPrimaryTextColor(isLight);
	}

	private static bool IsLightTheme()
	{
		return ResolveEffectiveTheme() == ElementTheme.Light;
	}

	private static Color GetPrimaryTextColor(bool isLight)
	{
		if (!isLight)
		{
			return Color.FromArgb(byte.MaxValue, 245, 245, 245);
		}
		return Color.FromArgb(byte.MaxValue, 27, 27, 27);
	}

	private static Color GetSecondaryTextColor(bool isLight)
	{
		if (!isLight)
		{
			return Color.FromArgb(byte.MaxValue, 201, 201, 201);
		}
		return Color.FromArgb(byte.MaxValue, 91, 91, 91);
	}

	private static Color GetTertiaryTextColor(bool isLight)
	{
		if (!isLight)
		{
			return Color.FromArgb(byte.MaxValue, 168, 168, 168);
		}
		return Color.FromArgb(byte.MaxValue, 107, 107, 107);
	}

	private static Color GetDisabledTextColor()
	{
		return Color.FromArgb(byte.MaxValue, 133, 133, 133);
	}

	private static ElementTheme ResolveEffectiveTheme()
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			ElementTheme actualTheme = mainWindow.AppearanceRoot.ActualTheme;
			if (actualTheme != ElementTheme.Default)
			{
				return actualTheme;
			}
		}
		if (Application.Current.RequestedTheme != ApplicationTheme.Light)
		{
			return ElementTheme.Dark;
		}
		return ElementTheme.Light;
	}

	private static void UpdateBrushResource(string key, Color color)
	{
		try
		{
			if (Application.Current.Resources.TryGetValue(key, out var value) && value is SolidColorBrush solidColorBrush)
			{
				solidColorBrush.Color = color;
				solidColorBrush.Opacity = 1.0;
				return;
			}
		}
		catch
		{
		}
		SafeUpdateResource(key, new SolidColorBrush(color));
	}

	private static Color LightenColor(Color color, float amount)
	{
		return Color.FromArgb(color.A, (byte)((float)(int)color.R + (float)(255 - color.R) * amount), (byte)((float)(int)color.G + (float)(255 - color.G) * amount), (byte)((float)(int)color.B + (float)(255 - color.B) * amount));
	}

	private static Color DarkenColor(Color color, float amount)
	{
		return Color.FromArgb(color.A, (byte)((float)(int)color.R * (1f - amount)), (byte)((float)(int)color.G * (1f - amount)), (byte)((float)(int)color.B * (1f - amount)));
	}
}
