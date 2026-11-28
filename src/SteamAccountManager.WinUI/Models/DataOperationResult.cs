namespace SteamAccountManager.WinUI.Models;

public sealed record DataOperationResult(bool Success, string Message, int AffectedCount = 0);
