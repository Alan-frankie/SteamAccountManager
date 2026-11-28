using System;
using Microsoft.UI.Xaml.Media;
using SteamAccountManager.WinUI.Models;
using SteamAccountManager.WinUI.Services;
using Windows.UI;

namespace SteamAccountManager.WinUI.Helpers;

public static class TableSurfaceHelper
{
	public static Brush CreateSurfaceBrush(bool isLight)
	{
		AppearanceSettings appearanceSettings;
		try
		{
			appearanceSettings = AppearanceSettingsService.Load().Settings.Clone();
			appearanceSettings.Normalize();
		}
		catch
		{
			appearanceSettings = AppearanceSettings.CreateDefault();
		}
		if (appearanceSettings.Backdrop == BackdropKind.Solid)
		{
			return new SolidColorBrush(isLight ? Color.FromArgb(byte.MaxValue, 246, 246, 246) : Color.FromArgb(byte.MaxValue, 32, 32, 32));
		}
		float num = (float)appearanceSettings.AcrylicTransparency / 100f;
		Color surfaceTint = DialogAppearanceService.GetSurfaceTint(isLight, appearanceSettings.AcrylicTransparency);
		float num2 = ((appearanceSettings.Backdrop == BackdropKind.Acrylic) ? 225f : 190f);
		return new SolidColorBrush(Color.FromArgb((byte)Math.Clamp((int)Math.Round(255f - num * num2), 24, 255), surfaceTint.R, surfaceTint.G, surfaceTint.B));
	}
}
