namespace SteamAccountManager.WinUI.Models;

public sealed partial class AppearanceSaveResult
{
	public bool Success { get; }

	public string Message { get; }

	public string? FilePath { get; }

	private AppearanceSaveResult(bool success, string message, string? filePath)
	{
		Success = success;
		Message = message;
		FilePath = filePath;
	}

	public static AppearanceSaveResult Saved(string filePath)
	{
		return new AppearanceSaveResult(success: true, "外观设置已保存。", filePath);
	}

	public static AppearanceSaveResult Failed(string message, string? filePath = null)
	{
		return new AppearanceSaveResult(success: false, message, filePath);
	}
}
