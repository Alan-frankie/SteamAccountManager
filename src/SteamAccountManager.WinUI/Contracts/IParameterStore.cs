using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 参数库：按分类归档的代码片段与文件引用，供一键复制。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>分类分两类：代码类条目直接存文本；文件类条目只存相对路径，
/// 打开前校验文件仍在，避免迁移目录后留下死链接。</item>
/// <item>数据目录可整体迁移，条目里的相对路径保持不变，由路径解析层拼上当前根目录。</item>
/// <item>复制走统一的剪贴板所有者机制：写入后延迟清除，且只清除自己写的那份内容。</item>
/// </list>
/// </remarks>
public interface IParameterStore
{
	/// <summary>读取全部分类与条目。</summary>
	Task<IReadOnlyList<ParameterCategory>> LoadAsync(CancellationToken cancellationToken = default);

	/// <summary>新增或覆盖一个条目。</summary>
	Task<bool> UpsertAsync(string categoryId, ParameterEntry entry, CancellationToken cancellationToken = default);

	/// <summary>删除条目。文件类条目只移除引用，不删除磁盘文件。</summary>
	Task<bool> RemoveAsync(string categoryId, string entryId, CancellationToken cancellationToken = default);
}

/// <summary>参数分类。</summary>
/// <param name="Id">稳定标识，重命名分类时不变。</param>
/// <param name="Name">显示名。</param>
/// <param name="Kind">分类种类。</param>
/// <param name="Entries">分类下的条目。</param>
public sealed record ParameterCategory(string Id, string Name, ParameterCategoryKind Kind, IReadOnlyList<ParameterEntry> Entries);

/// <summary>分类种类。</summary>
public enum ParameterCategoryKind
{
	Code,
	File
}

/// <summary>参数条目。</summary>
/// <param name="Id">稳定标识。</param>
/// <param name="Title">条目标题。</param>
/// <param name="Content">代码类为文本内容；文件类为相对路径。</param>
public sealed record ParameterEntry(string Id, string Title, string Content);
