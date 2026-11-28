using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 回放下载：按账号拉取对局回放并归档到本地。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>下载走本地回环服务中转，对外只暴露本机端口；服务随主进程启停，不留常驻后台。</item>
/// <item>任务队列有并发上限与磁盘配额，写盘前先量剩余空间，不足时拒绝入队而不是下到一半失败。</item>
/// <item>断点续传按分片记录进度，重启后从已完成分片之后继续。</item>
/// <item>回放文件与账号的归属关系单独存一份索引，不塞进账号记录，避免账号文件随回放数量膨胀。</item>
/// </list>
/// </remarks>
public interface IReplayService
{
	/// <summary>入队一个下载任务。</summary>
	Task<ReplayTask> EnqueueAsync(string accountName, Uri matchUrl, CancellationToken cancellationToken = default);

	/// <summary>取消任务。已写入的分片保留，供下次续传。</summary>
	Task CancelAsync(string taskId, CancellationToken cancellationToken = default);

	/// <summary>订阅进度变化。</summary>
	IDisposable Subscribe(Action<ReplayTask> onProgress);
}

/// <summary>回放任务。</summary>
/// <param name="Id">任务标识。</param>
/// <param name="AccountName">归属账号。</param>
/// <param name="State">任务状态。</param>
/// <param name="Percent">完成百分比，0-100。</param>
/// <param name="OutputPath">落盘路径，未完成时为 null。</param>
public sealed record ReplayTask(string Id, string AccountName, ReplayTaskState State, double Percent, string? OutputPath);

/// <summary>任务状态。</summary>
public enum ReplayTaskState
{
	Queued,
	Running,
	Completed,
	Failed,
	Canceled
}
