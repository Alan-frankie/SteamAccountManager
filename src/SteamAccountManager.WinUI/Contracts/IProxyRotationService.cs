using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 代理节点轮换。对接本地代理客户端的控制器接口，按需切换出口。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>切换采用「租约」语义：<see cref="AcquireAsync"/> 拿到节点后必须归还，
/// 租约期内其他调用方排队，避免两个任务互相把出口切走。</item>
/// <item>租约到期或异常退出时自动还原到切换前的节点，防止把用户的代理环境留在中间状态。</item>
/// <item>测速是可选步骤：先按延迟排序再挑，失败则退化为按配置顺序。</item>
/// <item>控制器地址与密钥均来自用户配置，密钥用 DPAPI 加密存放，不落明文。</item>
/// </list>
/// </remarks>
public interface IProxyRotationService
{
	/// <summary>拉取可选节点。</summary>
	Task<IReadOnlyList<ProxyNode>> GetNodesAsync(CancellationToken cancellationToken = default);

	/// <summary>对节点批量测速，返回「节点 → 延迟毫秒」，超时或失败记 -1。</summary>
	Task<IReadOnlyDictionary<string, int>> MeasureDelayAsync(IReadOnlyList<string> nodeNames, CancellationToken cancellationToken = default);

	/// <summary>切换出口并返回租约。调用方应在 finally 中释放租约。</summary>
	Task<IProxyLease> AcquireAsync(string nodeName, CancellationToken cancellationToken = default);
}

/// <summary>代理节点。</summary>
/// <param name="Name">节点名，控制器内唯一。</param>
/// <param name="Type">节点类型，如 ss / vmess / direct。</param>
/// <param name="Group">所属策略组。</param>
public readonly record struct ProxyNode(string Name, string Type, string Group);

/// <summary>节点租约。</summary>
public interface IProxyLease : IAsyncDisposable
{
	/// <summary>实际使用的节点名。</summary>
	string NodeName { get; }
}
