using System;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 授权校验。启动流程的第一道门：未通过不创建主窗口。
/// </summary>
/// <remarks>
/// 设计要点（完整版实现、公钥与服务端均未公开）：
/// <list type="bullet">
/// <item>双通道。在线卡密由服务端记录「卡密 ↔ 机器码」的绑定关系，到期或吊销由服务端裁决；
/// 离线签名卡密在本地验签即可运行，用于服务端不可达或私有部署场景。</item>
/// <item>机器码由本机标识派生，不回传任何可定位到人的信息，只用于设备绑定。</item>
/// <item>联网校验失败不等于拒绝启动。连续多日无法联系服务端才阻断，避免断网、
/// 机房抖动、代理异常把正常用户挡在门外。</item>
/// <item>校验结果缓存在受管数据目录，只用于加速与宽限判断，不作为可信来源：
/// 每次成功联网都会重写缓存，缓存被篡改最多影响宽限窗口。</item>
/// <item>授权信息与账号数据分开存放，两者互不依赖——授权失效不应导致账号数据不可读。</item>
/// <item>判定不依赖单一标志位：到期时间、卡密、机器码三者互相校验，任一被改动即失配，
/// 不存在「改一个布尔值就放行」的单点。</item>
/// </list>
/// </remarks>
public interface ILicenseService
{
	/// <summary>本机机器码，用于购卡后绑定设备。格式为分组的大写字母数字。</summary>
	string MachineCode { get; }

	/// <summary>当前授权状态。</summary>
	LicenseState State { get; }

	/// <summary>激活。传入卡密，成功则写入本地授权并返回剩余天数。</summary>
	Task<LicenseResult> ActivateAsync(string code, CancellationToken cancellationToken = default);

	/// <summary>
	/// 启动时校验。返回 null 表示放行；返回文本表示拦截原因，可直接展示给用户。
	/// </summary>
	Task<string?> CheckAtStartupAsync(CancellationToken cancellationToken = default);
}

/// <summary>授权状态。</summary>
public enum LicenseState
{
	/// <summary>从未激活。</summary>
	Unactivated,
	/// <summary>授权有效。</summary>
	Active,
	/// <summary>暂时联系不上服务端，处于宽限期。</summary>
	Grace,
	/// <summary>已到期。</summary>
	Expired,
	/// <summary>已吊销，通常因为换机或退款。</summary>
	Revoked
}

/// <summary>激活结果。</summary>
/// <param name="Success">是否激活成功。</param>
/// <param name="State">激活后的状态。</param>
/// <param name="RemainingDays">剩余天数；永久授权记为 <see cref="int.MaxValue"/>。</param>
/// <param name="Message">失败原因，可直接展示。</param>
public readonly record struct LicenseResult(bool Success, LicenseState State, int RemainingDays, string Message);
