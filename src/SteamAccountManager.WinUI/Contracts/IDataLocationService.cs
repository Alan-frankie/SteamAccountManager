using System;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 数据目录定位与迁移。账号库、参数库、备份都挂在同一个受管根目录下。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>迁移是「先复制、后校验、再切换配置、最后清旧目录」四步，任何一步失败都保留旧目录，
/// 绝不出现两边都不完整的状态。</item>
/// <item>跨卷迁移不依赖 <c>Directory.Move</c>，改为逐文件复制 + 大小校验。</item>
/// <item>启动时若检测到上次迁移未完成，先跑一次收尾再加载账号，避免读到半迁移的数据。</item>
/// <item>根目录落在磁盘根、系统目录、用户配置目录等敏感位置时直接拒绝，要求用户换路径。</item>
/// </list>
/// </remarks>
public interface IDataLocationService
{
	/// <summary>当前受管根目录。</summary>
	string ManagedRoot { get; }

	/// <summary>该目录是否可安全用作数据根。</summary>
	Task<PathCheckResult> ValidateAsync(string candidatePath, CancellationToken cancellationToken = default);

	/// <summary>迁移到新目录。返回迁移结果，失败时旧目录保持可用。</summary>
	Task<MigrationResult> MigrateAsync(string targetPath, CancellationToken cancellationToken = default);
}

/// <summary>
/// 路径安全校验。所有由用户输入拼接出来的路径都必须先过这一层。
/// </summary>
/// <remarks>
/// 防的是路径穿越与符号链接绕过：归一化后必须仍位于受管根目录之下，
/// 且解析真实路径（而非字面路径）后再比较。
/// </remarks>
public interface IDataPathSafety
{
	/// <summary>把相对路径安全地解析到受管根目录下；越界返回 null。</summary>
	string? ResolveInsideRoot(string root, string relativePath);

	/// <summary>判断目标路径是否确实位于根目录内（含符号链接解析）。</summary>
	bool IsInsideRoot(string root, string fullPath);
}

/// <summary>路径校验结果。</summary>
/// <param name="Acceptable">是否可用。</param>
/// <param name="Reason">不可用时的原因，可直接展示给用户。</param>
public readonly record struct PathCheckResult(bool Acceptable, string Reason);

/// <summary>迁移结果。</summary>
/// <param name="Success">是否迁移成功。</param>
/// <param name="MovedFiles">迁移的文件数。</param>
/// <param name="Message">失败原因或提示。</param>
public readonly record struct MigrationResult(bool Success, int MovedFiles, string Message);
