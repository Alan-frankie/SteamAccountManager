namespace SteamAccountManager.WinUI.Models;

public sealed record ClashConnectionResult(bool Success, string Message, string Version = "");
