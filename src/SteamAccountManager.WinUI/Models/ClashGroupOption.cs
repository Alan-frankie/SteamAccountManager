namespace SteamAccountManager.WinUI.Models;

public sealed partial class ClashGroupOption
{
	public string Name { get; init; } = string.Empty;

	public string Type { get; init; } = string.Empty;

	public int NodeCount { get; init; }

	public string DisplayText
	{
		get
		{
			if (NodeCount <= 0)
			{
				return Name + " · " + Type;
			}
			return $"{Name} · {Type} · {NodeCount} 个节点";
		}
	}
}
