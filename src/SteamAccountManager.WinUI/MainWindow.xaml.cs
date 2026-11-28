using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SteamAccountManager.WinUI;

public sealed partial class MainWindow : Window
{
	/// <summary>
	/// 各功能页在完整版中的职责。骨架版只渲染说明文本，
	/// 真正的界面与业务实现位于未公开的 Views / Services 中。
	/// </summary>
	private static readonly Dictionary<string, (string Title, string Subtitle, string Body)> Pages = new()
	{
		["accounts"] = (
			"账号管理",
			"账号库的增删改查、导入导出与快速登录入口。",
			"· IAccountStore —— 账号集合的加载、加密解锁、原子写回与去重\n" +
			"· ISteamLoginService —— 关闭 Steam 进程后提交登录配置，单实例串行执行\n" +
			"· 列表列宽、备注、标签、冷却与选择态均随账号记录一起持久化"),
		["query"] = (
			"Steam 查询",
			"批量抓取昵称、头像、SteamID、VAC、地区、CS2 等级等资料。",
			"· ISteamQueryService —— 单账号资料查询，返回规范化后的结果对象\n" +
			"· 并发受 ISteamQueryPolicy 约束，带退避与失败重试\n" +
			"· 查询结果通过 AccountRecord 的查询字段回写，不回写密码"),
		["black"] = (
			"黑号解析",
			"解析供应商数据并导入账号库。",
			"· IBlackAccountProvider —— 供应商适配层，接口地址来自用户配置，不内置任何站点\n" +
			"· 解析格式：SteamID----EYA、纯 EYA、JSON 三种\n" +
			"· 明文 HTTP 供应商需用户显式授权，授权仅单次运行有效"),
		["parameter"] = (
			"参数",
			"按代码类 / 文件类归档参数片段，支持一键复制。",
			"· IParameterStore —— 分类与条目的持久化，支持排序与目录映射\n" +
			"· 代码类条目直接存文本，文件类条目存相对路径并在打开时校验存在性"),
		["data"] = (
			"数据管理",
			"数据目录迁移、备份、回收站与路径安全校验。",
			"· IDataLocationService —— 跨卷迁移与引用重定向\n" +
			"· 所有删除走回收站，路径操作经过 IDataPathSafety 校验，禁止越界写入"),
		["replay"] = (
			"回放下载",
			"按账号拉取对局回放并本地归档。",
			"· IReplayService —— 任务队列 + 并发上限 + 断点续传\n" +
			"· 回放归属校验依赖账号身份，凭据只在本地内存与 DPAPI 保护下流转"),
		["proxy"] = (
			"Clash 代理",
			"对接本地 Clash 控制器，按节点测速与切换。",
			"· IProxyRotationService —— 节点枚举、延迟测速、租约式切换与还原\n" +
			"· 控制器地址与密钥来自配置，密钥使用 DPAPI 保护"),
		["settings"] = (
			"设置",
			"外观、数据安全、Steam 路径、网络检测与托盘行为。",
			"· 配置以 JSON 落地，敏感字段单独走 DPAPI\n" +
			"· 主题、背景材质、列表密度等外观项即时生效并持久化"),
		["about"] = (
			"关于",
			"版本、作者与版权信息。",
			"Steam账号助手 v12.2.5\n" +
			"改版与制作：POVswim（alanfrankie）\n" +
			"原始项目：My-1050Vis / Steam-Account-Manager\n" +
			"Copyright © 2025-2026 POVswim. All rights reserved.")
	};

	public MainWindow()
	{
		InitializeComponent();
		NavView.SelectedItem = NavView.MenuItems[0];
	}

	private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		string tag = (args.SelectedItem as NavigationViewItem)?.Tag as string ?? "accounts";
		if (!Pages.TryGetValue(tag, out var page))
		{
			return;
		}
		TitleText.Text = page.Title;
		SubtitleText.Text = page.Subtitle;
		BodyText.Text = page.Body;
	}
}
