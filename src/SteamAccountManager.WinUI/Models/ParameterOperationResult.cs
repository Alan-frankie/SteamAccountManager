namespace SteamAccountManager.WinUI.Models;

public sealed record ParameterOperationResult(bool Success, string Message, string? RecoveryPath = null)
{
	public static ParameterOperationResult Ok(string message, string? recoveryPath = null)
	{
		return new ParameterOperationResult(Success: true, message, recoveryPath);
	}

	public static ParameterOperationResult Fail(string message)
	{
		return new ParameterOperationResult(Success: false, message);
	}
}
