using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SteamAccountManager.WinUI.Contracts;

/// <summary>
/// 第三方数据供应商适配层。
/// </summary>
/// <remarks>
/// <para>
/// 本仓库不内置任何供应商地址、密钥或线路。完整版把地址做成用户可编辑的配置项，
/// 由使用者自行填写；开源骨架里只保留适配契约。
/// </para>
/// <para>
/// 设计要点（完整版实现，未公开）：
/// </para>
/// <list type="bullet">
/// <item>输入格式识别先于网络请求：纯文本、带分隔符的行、JSON 三种走不同解析器，
/// 识别不出来直接在本地报错，不发包。</item>
/// <item>密钥（卡密）只从配置读取，不进日志、不进错误消息、不拼进可被记录的 URL；
/// 供应商只提供明文 HTTP 时，必须由用户显式授权，且授权只对本次运行有效。</item>
/// <item>响应解析要能容忍字段缺失与多余字段，供应商改版是常态。</item>
/// <item>同一批数据可能重复，去重放在导入阶段而不是解析阶段，便于用户看到重复条数。</item>
/// </list>
/// </remarks>
public interface IBlackAccountProvider
{
	/// <summary>识别输入格式。无法识别时返回 <see cref="ImportFormat.Unknown"/>，不发包。</summary>
	ImportFormat DetectFormat(string rawInput);

	/// <summary>按供应商接口取数据。失败时返回带原因的诊断，不抛异常。</summary>
	Task<ProviderOutcome> ResolveAsync(string rawInput, ProviderEndpoint endpoint, CancellationToken cancellationToken = default);
}

/// <summary>输入格式。</summary>
public enum ImportFormat
{
	Unknown,
	PlainId,
	DelimitedLine,
	Json
}

/// <summary>
/// 供应商接入点。全部由用户配置，代码中不出现任何硬编码地址。
/// </summary>
/// <param name="Name">供应商显示名。</param>
/// <param name="BaseUrl">接口根地址。</param>
/// <param name="Transport">传输方式。明文 HTTP 需要用户单独授权。</param>
public readonly record struct ProviderEndpoint(string Name, Uri BaseUrl, ProviderTransport Transport);

/// <summary>传输方式。</summary>
public enum ProviderTransport
{
	Https,
	PlainHttp
}

/// <summary>供应商返回结果。</summary>
/// <param name="Success">是否取到数据。</param>
/// <param name="Rows">解析后的行；每行是字段名 → 取值。</param>
/// <param name="Message">失败原因或部分失败的说明。</param>
public readonly record struct ProviderOutcome(bool Success, IReadOnlyList<IReadOnlyDictionary<string, string>> Rows, string Message);
