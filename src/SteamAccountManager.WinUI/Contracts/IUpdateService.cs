using System;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 自动更新：从发布源读取最新版本，下载并原地替换当前可执行文件。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现未公开）：
/// <list type="bullet">
/// <item>版本比较取程序集版本，不维护任何本地计数器——本地计数器一旦与发布标签失配，
/// 就会出现「每次启动都提示更新」的死循环。</item>
/// <item>检查失败一律静默：断网、限流、404 都不弹窗、不阻塞启动，只落诊断日志。
/// 更新是增强功能，不能成为启动路径上的单点故障。</item>
/// <item>下载后做两道校验：文件大小必须与发布元数据一致；发布说明里带 SHA256 时再校验哈希。
/// 任一不符立即中止并删除临时文件，绝不把未校验的二进制换进程序目录。</item>
/// <item>替换是「同卷临时文件 → 拷到目标目录 → 旧文件改名 .old → 新文件就位」，
/// 因为跨卷移动不是原子操作。旧文件在下一次启动的最早期清理。</item>
/// <item>发布源可配镜像前缀，官方接口不通时回退到镜像；镜像只换域名，路径与语义保持一致。</item>
/// <item>与授权模块完全隔离：更新流程不读也不写授权文件，避免「更新一次掉一次授权」。</item>
/// <item>只接受 <c>.exe</c> 资产，且只取第一个，避免误把校验文件或压缩包当程序下载。</item>
/// <item>检查结果缓存要区分正负：「没有新版本」会随发版迅速过期，只能短缓存；
/// 「有新版本」不会变假，可以长缓存，顺带减少接口请求。</item>
/// </list>
/// </remarks>
public interface IUpdateService
{
	/// <summary>当前版本，来自程序集元数据。</summary>
	Version CurrentVersion { get; }

	/// <summary>
	/// 检查更新。有更高版本返回信息，否则返回 null。
	/// 网络异常、限流、无可用资产同样返回 null，不抛异常。
	/// </summary>
	Task<UpdateInfo?> CheckAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);

	/// <summary>
	/// 下载并替换当前程序。成功返回 null（调用方应退出进程让新版本接管），失败返回原因。
	/// </summary>
	Task<string?> DownloadAndApplyAsync(UpdateInfo info, IProgress<double>? progress = null, CancellationToken cancellationToken = default);

	/// <summary>启动最早期调用：清理上次更新遗留的旧文件。</summary>
	void CleanupOldFiles(string[] commandLineArgs);
}

/// <summary>可用的新版本。</summary>
/// <param name="Current">当前版本。</param>
/// <param name="Latest">发布源上的版本。</param>
/// <param name="Tag">发布标签，如 <c>v12.2.6</c>。</param>
/// <param name="Notes">发布说明原文，用于展示更新内容。</param>
/// <param name="PageUrl">发布页地址，作为下载失败时的兜底入口。</param>
/// <param name="AssetName">资产文件名。</param>
/// <param name="AssetUrl">资产下载地址。</param>
/// <param name="AssetSize">资产字节数，用于下载后的大小校验。</param>
/// <param name="Sha256">发布说明中解析出的哈希；未提供时为 null，此时只做大小校验。</param>
public sealed record UpdateInfo(
	Version Current,
	Version Latest,
	string Tag,
	string Notes,
	string PageUrl,
	string AssetName,
	string AssetUrl,
	long AssetSize,
	string? Sha256);
