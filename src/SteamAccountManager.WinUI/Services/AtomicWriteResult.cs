namespace SteamAccountManager.WinUI.Services;

public sealed record AtomicWriteResult(bool Success, string Message, string? BackupPath = null);
