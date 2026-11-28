using System;

namespace SteamAccountManager.WinUI.Models;

public readonly struct QuerySessionKey : IEquatable<QuerySessionKey>
{
	private readonly string? _dataPath;

	public string DataPath => _dataPath ?? string.Empty;

	public long DataGeneration { get; }

	public CredentialKey Credentials { get; }

	public QuerySessionKey(string? dataPath, long dataGeneration, CredentialKey credentials)
	{
		_dataPath = dataPath;
		DataGeneration = dataGeneration;
		Credentials = credentials;
	}

	public bool Equals(QuerySessionKey other)
	{
		if (StringComparer.Ordinal.Equals(DataPath, other.DataPath) && DataGeneration == other.DataGeneration)
		{
			return Credentials == other.Credentials;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is QuerySessionKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override string ToString()
	{
		return "QuerySessionKey";
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default(HashCode);
		hashCode.Add<string>(DataPath, StringComparer.Ordinal);
		hashCode.Add(DataGeneration);
		hashCode.Add(Credentials);
		return hashCode.ToHashCode();
	}

	public static bool operator ==(QuerySessionKey left, QuerySessionKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(QuerySessionKey left, QuerySessionKey right)
	{
		return !left.Equals(right);
	}
}
