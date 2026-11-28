using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SteamAccountManager.WinUI.Models;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 单账号资料查询。返回规范化后的字段，由调用方决定写回哪些列。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>查询是「尽力而为」：单个字段抓取失败不影响其余字段，失败信息落在
/// <see cref="QueryOutcome.Message"/> 而不是抛异常，因为批量场景下用户要的是部分成功。</item>
/// <item>并发不由本服务控制，交给 <see cref="ISteamQueryPolicy"/> 与有界队列统一调度。</item>
/// <item>查询过程会带上账号自身的网络出口设置，出口与账号不匹配时地区字段会失真，
/// 因此结果里保留「查询时间」，过期数据在界面上单独标记。</item>
/// <item>任何情况下都不回写密码类字段。</item>
/// </list>
/// </remarks>
public interface ISteamQueryService
{
	/// <summary>查询单个账号。取消会尽快返回，已抓到的字段不提交。</summary>
	Task<QueryOutcome> QueryAsync(AccountRecord account, CancellationToken cancellationToken = default);
}

/// <summary>查询结果。</summary>
/// <param name="Success">是否拿到至少一项有效字段。</param>
/// <param name="Fields">字段名 → 规范化取值。键与 <see cref="AccountRecord"/> 的属性语义一致。</param>
/// <param name="Message">失败或部分失败的说明。</param>
public readonly record struct QueryOutcome(bool Success, IReadOnlyDictionary<string, string> Fields, string Message);

/// <summary>
/// 查询节流策略。批量查询触发风控的代价远高于慢一点，因此并发与间隔都取保守值。
/// </summary>
public interface ISteamQueryPolicy
{
	/// <summary>同时在途的最大查询数。</summary>
	int MaxConcurrency { get; }

	/// <summary>两次发起之间的最小间隔。</summary>
	TimeSpan MinimumInterval { get; }

	/// <summary>连续失败多少次后熔断，剩余任务直接标记失败。</summary>
	int CircuitBreakThreshold { get; }
}
