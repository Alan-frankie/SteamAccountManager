using System.IO;

namespace SteamAccountManager.WinUI.Models;

public sealed partial class ParameterEntry
{
	public string Name { get; set; } = string.Empty;

	public string Code { get; set; } = string.Empty;

	public string FilePath { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	public bool HasCode => !string.IsNullOrWhiteSpace(Code);

	public bool HasFile => !string.IsNullOrWhiteSpace(FilePath);

	public string FileName
	{
		get
		{
			if (!HasFile)
			{
				return "未绑定文件";
			}
			return Path.GetFileName(FilePath);
		}
	}

	public ParameterEntry Clone()
	{
		return new ParameterEntry
		{
			Name = Name,
			Code = Code,
			FilePath = FilePath,
			Description = Description
		};
	}
}
