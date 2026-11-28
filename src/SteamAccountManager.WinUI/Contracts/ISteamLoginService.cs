using System;
using System.Threading;
using System.Threading.Tasks;
using SteamAccountManager.WinUI.Models;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 快速登录：把账号凭据交给本机 Steam 客户端完成登录。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现，未公开）：
/// <list type="bullet">
/// <item>必须先停掉 Steam 进程再改配置，否则配置文件句柄被占用、改动会被运行中的客户端回写覆盖。</item>
/// <item>全流程用进程级信号量串行化：并发触发两次登录会互相踩配置文件，表现为「登录到上一个号」。</item>
/// <item>只接受账号库内的账号。调用方传入的密码字段一律忽略，从库里按账号名重新取，
/// 防止界面层被外部数据注入凭据。</item>
/// <item>账号文件受保护且本会话未验证过时，先走一次验证，验证失败直接返回而非降级。</item>
/// <item>Steam Guard 二次验证交给 Steam 客户端处理，本服务不代收验证码。</item>
/// </list>
/// </remarks>
public interface ISteamLoginService
{
	/// <summary>登录指定账号。<paramref name="account"/> 仅用其账号名定位库内记录。</summary>
	Task<LoginOutcome> LoginAsync(AccountRecord account, CancellationToken cancellationToken = default);
}

/// <summary>登录结果。</summary>
/// <param name="Success">是否已成功向 Steam 提交登录请求。</param>
/// <param name="Message">面向用户的结果说明，可直接展示。</param>
public readonly record struct LoginOutcome(bool Success, string Message);
