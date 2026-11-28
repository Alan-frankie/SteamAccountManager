using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SteamAccountManager.WinUI.Models;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 账号库。持有全部 <see cref="AccountRecord"/>，并负责落盘的一致性。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>启动时若账号文件被密码或文件级加密保护，<see cref="LoadAsync"/> 只返回锁状态，
/// 不返回任何明文账号；必须经 <c>VerifyAsync</c> 通过后才允许 <see cref="Snapshot"/> 取数。</item>
/// <item>写入统一走「写临时文件 → 刷盘 → 原子替换 → 保留 N 份备份」，
/// 中途崩溃不会留下半截 JSON。</item>
/// <item>去重键是账号名 + 密码 + 邮箱 + 邮箱密码的组合，而不是单看账号名，
/// 因为同一账号在不同批次里密码可能被更新。</item>
/// <item>会话级的「已验证」标记只存在于内存，进程退出即失效。</item>
/// </list>
/// </remarks>
public interface IAccountStore
{
	/// <summary>账号文件是否已成功解密并可读。</summary>
	bool IsUnlocked { get; }

	/// <summary>账号文件是否受保护（密码保护或文件级加密任一成立）。</summary>
	bool IsProtected { get; }

	/// <summary>取当前账号快照。未解锁时返回空集合，调用方不得据此判断「无账号」。</summary>
	IReadOnlyList<AccountRecord> Snapshot();

	/// <summary>加载账号文件。返回锁状态与诊断信息，不抛业务异常。</summary>
	Task<AccountLoadResult> LoadAsync(CancellationToken cancellationToken = default);

	/// <summary>整体写回。调用方需先完成字段规范化（见 <see cref="AccountRecord.NormalizeForSave"/>）。</summary>
	Task<SaveResult> SaveAsync(CancellationToken cancellationToken = default);
}

/// <summary>账号加载结果。</summary>
/// <param name="Status">加载状态：成功 / 需验证 / 文件损坏 / 不可读。</param>
/// <param name="AccountCount">成功时包含的账号数量；未成功时为 0。</param>
/// <param name="Message">面向用户的诊断文本，可直接展示。</param>
public readonly record struct AccountLoadResult(AccountLoadStatus Status, int AccountCount, string Message);

/// <summary>账号加载状态。</summary>
public enum AccountLoadStatus
{
	Success,
	RequiresVerification,
	Corrupted,
	Unavailable
}

/// <summary>写盘结果。</summary>
/// <param name="Success">是否写入成功。</param>
/// <param name="BackupPath">成功时生成的备份文件路径，失败时为 null。</param>
/// <param name="Message">失败原因。</param>
public readonly record struct SaveResult(bool Success, string? BackupPath, string Message);
