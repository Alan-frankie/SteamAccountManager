using System;

namespace SteamAccountManager.WinUI.Models;

public readonly struct CredentialKey : IEquatable<CredentialKey>
{
	private readonly string? _account;

	private readonly string? _password;

	private readonly string? _email;

	private readonly string? _emailPassword;

	public string Account => _account ?? string.Empty;

	public string Password => _password ?? string.Empty;

	public string Email => _email ?? string.Empty;

	public string EmailPassword => _emailPassword ?? string.Empty;

	public CredentialKey(string? account, string? password, string? email, string? emailPassword)
	{
		_account = account;
		_password = password;
		_email = email;
		_emailPassword = emailPassword;
	}

	public bool Equals(CredentialKey other)
	{
		if (StringComparer.Ordinal.Equals(Account, other.Account) && StringComparer.Ordinal.Equals(Password, other.Password) && StringComparer.Ordinal.Equals(Email, other.Email))
		{
			return StringComparer.Ordinal.Equals(EmailPassword, other.EmailPassword);
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is CredentialKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override string ToString()
	{
		return "CredentialKey";
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default(HashCode);
		hashCode.Add<string>(Account, StringComparer.Ordinal);
		hashCode.Add<string>(Password, StringComparer.Ordinal);
		hashCode.Add<string>(Email, StringComparer.Ordinal);
		hashCode.Add<string>(EmailPassword, StringComparer.Ordinal);
		return hashCode.ToHashCode();
	}

	public static bool operator ==(CredentialKey left, CredentialKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(CredentialKey left, CredentialKey right)
	{
		return !left.Equals(right);
	}
}
