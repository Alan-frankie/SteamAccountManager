namespace SteamAccountManager.WinUI.Models;

public sealed partial class ReplayAccountQueryResult
{
	public bool Success { get; init; }

	public string Message { get; init; } = string.Empty;

	public ReplayAccountInfo? UpdatedAccount { get; init; }

	public int Attempts { get; init; }

	public static ReplayAccountQueryResult Failure(string message, ReplayAccountInfo? updatedAccount = null, int attempts = 0)
	{
		return new ReplayAccountQueryResult
		{
			Success = false,
			Message = message,
			UpdatedAccount = updatedAccount,
			Attempts = attempts
		};
	}
}
