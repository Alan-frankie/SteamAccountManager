using System;
using SteamAccountManager.WinUI.Models;
using SteamAccountManager.WinUI.Services;

namespace SteamAccountManager.WinUI.Helpers;

public static class BackdropHelper
{
	public static void SetBackdropMode(int mode)
	{
		SetBackdropMode(FromLegacyMode(mode));
	}

	public static void SetBackdropMode(BackdropKind kind)
	{
		AppearanceSettings settings = AppearanceSettingsService.Load().Settings;
		settings.Backdrop = NormalizeBackdrop(kind);
		settings.Normalize();
		AppearanceSettingsService.Save(settings);
		ApplyBackdropMode(settings.Backdrop);
	}

	public static void ApplyBackdropMode(BackdropKind kind)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			mainWindow.SetBackdropMode((int)NormalizeBackdrop(kind));
		}
	}

	public static BackdropKind GetCurrentBackdropKind()
	{
		return AppearanceSettingsService.Load().Settings.Backdrop;
	}

	public static int GetCurrentBackdropMode()
	{
		return (int)GetCurrentBackdropKind();
	}

	public static void SetAcrylicIntensity(int intensity)
	{
		AppearanceSettings settings = AppearanceSettingsService.Load().Settings;
		settings.AcrylicTransparency = Math.Clamp(intensity, 0, 100);
		settings.Normalize();
		AppearanceSettingsService.Save(settings);
		ApplyAcrylicIntensity(settings.AcrylicTransparency);
	}

	public static void ApplyAcrylicIntensity(int intensity)
	{
		if (App.MainWindow is MainWindow mainWindow)
		{
			mainWindow.SetAcrylicIntensity(Math.Clamp(intensity, 0, 100));
		}
	}

	public static int GetCurrentAcrylicIntensity()
	{
		return AppearanceSettingsService.Load().Settings.AcrylicTransparency;
	}

	public static void ApplyAll(AppearanceSettings settings)
	{
		AppearanceSettings appearanceSettings = settings.Clone();
		appearanceSettings.Normalize();
		ApplyBackdropMode(appearanceSettings.Backdrop);
		ApplyAcrylicIntensity(appearanceSettings.AcrylicTransparency);
	}

	private static BackdropKind NormalizeBackdrop(BackdropKind kind)
	{
		if (!Enum.IsDefined(typeof(BackdropKind), kind))
		{
			return BackdropKind.Acrylic;
		}
		return kind;
	}

	private static BackdropKind FromLegacyMode(int mode)
	{
		return mode switch
		{
			1 => BackdropKind.Mica, 
			2 => BackdropKind.Solid, 
			_ => BackdropKind.Acrylic, 
		};
	}
}
