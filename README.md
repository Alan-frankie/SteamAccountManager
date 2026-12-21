# Steam账号助手

> Steam 多账号的批量管理、资料查询、快速登录与回放归档工具。WinUI 3 桌面应用。

<p>
  <img alt="version" src="https://img.shields.io/badge/version-12.3.5-2f6feb?style=flat-square">
  <img alt="platform" src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078d4?style=flat-square">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10-512bd4?style=flat-square">
  <img alt="UI" src="https://img.shields.io/badge/UI-WinUI%203-0f6cbd?style=flat-square">
  <img alt="license" src="https://img.shields.io/badge/license-PolyForm%20Strict%201.0.0-c0392b?style=flat-square">
</p>

本仓库是 **架构骨架与设计文档**，只公开数据契约、通用基建与模块设计思路，不包含业务实现。
可直接使用的完整版本以编译好的单文件程序发布，见下方下载入口。

---

## 下载

| 版本 | 文件 | 说明 |
| :-- | :-- | :-- |
| **v12.13.25** | `SteamAccountManager-v12.13.25-POVswim.exe` | Windows x64 单文件，免安装，双击即用（122.2 MB） |

**下载地址** → [Releases 页面](https://github.com/Alan-frankie/SteamAccountManager/releases/latest)

运行要求：Windows 10 1809 及以上 / Windows 11，x64。首次启动会在数据目录生成配置文件，无需管理员权限。

> **首次运行需要卡密激活**：会弹出激活窗口，复制窗口里的机器码发给作者购卡后填入即可。
> 支持离线签名卡密，激活后断网仍可用，连续多日无法校验才会要求重新联网。

> **支持自动更新**：程序会读取本仓库的 Releases 检查新版本，下载后校验大小与 SHA256 再原地替换。
> 也就是说，本仓库同时是这个程序的发布源，Release 说明里的 SHA256 一行会被程序用来做完整性校验。

---

## 功能

| 模块 | 能力 |
| :-- | :-- |
| **账号管理** | 增删改查、批量导入导出、格式转换、搜索筛选、备注标签、冷却期计算、快速登录、删除撤销 |
| **Steam 查询** | 昵称、头像、Steam64 ID、VAC 状态、地区、CS2 等级与经验；结果可回写账号记录 |
| **黑号解析** | 识别 `SteamID----EYA`、纯 EYA、JSON 三种输入；供应商地址由用户自行配置 |
| **参数** | 按代码类 / 文件类归档参数片段，一键复制，支持打开参数目录 |
| **数据管理** | 数据目录迁移、备份与恢复、回收站、路径安全校验 |
| **回放下载** | 按账号拉取对局回放，任务队列、断点续传、磁盘配额 |
| **Clash 代理** | 读取本地控制器节点、批量测速、租约式切换与自动还原 |
| **授权激活** | 卡密激活、设备绑定、在线校验 / 离线签名双通道、断网宽限 |
| **日志诊断** | 一键收集版本、环境、操作记录与异常堆栈，可导出与筛选 |
| **卡密找回** | 论坛账号登录取回卡密（VIP 及以上），首次登录绑定本机机器码 |
| **自动更新** | 读 Releases 检查新版本，大小 + SHA256 双校验后原地替换，失败静默 |
| **更新内容** | 历史版本条目随程序离线内置，按类型分组，不依赖网络 |
| **设置 / 托盘** | 外观主题、数据安全、Steam 路径、网络检测、关闭到托盘 |

---

## 仓库定位

先说清楚边界，避免误会：

**这里有的**

- `Models/` —— 全部数据契约。账号记录、参数条目、代理节点、回放任务、冷却状态的完整字段定义
- `Contracts/` —— 10 个模块接口，含职责说明、调用顺序约束与失败语义
- `Services/` —— 3 个通用基建实现：原子写盘、有界并发队列、文本编码识别
- `Helpers/`、`Controls/`、`Styles/` —— 界面辅助与主题资源
- `docs/` —— 架构、模块、数据模型、安全边界、构建说明

**这里没有的**

- 登录、查询、代理切换、回放下载的具体实现
- 授权校验的客户端实现、签名公钥与发卡服务端（仅公开接口契约）
- 自动更新的下载与替换实现（仅公开接口契约）
- 任何第三方供应商的地址、密钥或线路
- 界面页面的完整实现（仅保留可运行的外壳）

> 骨架工程可以编译，但因为业务实现未包含，接口没有注册实现，运行起来只有外壳界面。
> 这不是缺陷，是有意为之。

---

## 架构一览

```
┌─────────────────────────────────────────────┐
│  Views (WinUI 3 / XAML)                     │
│  账号管理 · 查询 · 黑号 · 参数 · 数据 · 回放   │
└───────────────────┬─────────────────────────┘
                    │  ViewModel / 行模型
┌───────────────────▼─────────────────────────┐
│  Services（业务实现，未开源）                 │
│  登录 · 查询编排 · 供应商适配 · 节点轮换       │
└───────────────────┬─────────────────────────┘
                    │  Contract 接口
┌───────────────────▼─────────────────────────┐
│  Models（数据契约）+ 通用基建                 │
│  原子写盘 · 有界队列 · DPAPI · 编码识别        │
└─────────────────────────────────────────────┘
```

分层原则：界面只认契约，不认实现；业务实现只碰数据契约，不碰 XAML。
好处是查询、登录这类需要节流的流程可以独立压测，不必拉起整个界面。

细节见 [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md)。

---

## 构建

需要 .NET 10 SDK 与 Windows App SDK 运行时。

```bash
git clone https://github.com/Alan-frankie/SteamAccountManager.git
cd SteamAccountManager
dotnet build src/SteamAccountManager.WinUI/SteamAccountManager.WinUI.csproj -c Release -p:Platform=x64
```

若要产出与正式发布一致的单文件程序：

```bash
dotnet publish src/SteamAccountManager.WinUI/SteamAccountManager.WinUI.csproj \
  -c Release -p:Platform=x64 -p:PublishSingleFile=true
```

完整说明（含常见报错、PRI 资源命名坑）见 [`docs/BUILDING.md`](docs/BUILDING.md)。

---

## 数据与隐私

- 账号密码、邮箱密码、控制器密钥一律经 **Windows DPAPI** 加密后才落盘，密钥绑定当前用户账户
- 账号文件可选二次密码保护；未通过验证时进程内不加载任何明文
- 剪贴板写入带自动清除，且只清除程序自己写入的内容
- 程序不内置任何遥测、上报或第三方统计
- 所有数据留在本机数据目录，卸载即随目录一并删除

详见 [`docs/SECURITY.md`](docs/SECURITY.md)。

---

## 版权与授权

本项目由 **POVswim**（alanfrankie）与 **[My-1050Vis](https://github.com/My-1050Vis)** 共同设计、共同开发，著作权归全体作者所有。

采用 **PolyForm Strict 1.0.0** 协议：源码公开，**仅授权非商业使用，不授权修改与分发**。

| 行为 | 是否允许 |
| :-- | :-- |
| 个人非商业使用、学习、测试 | ✅ 允许 |
| 修改源码 | ❌ 不授权 |
| 分发、转载、镜像 | ❌ 不授权 |
| 商业使用、付费分发、集成进付费产品 | ❌ 需作者书面授权 |

公开源码是为了可审计、可了解实现，**不构成对修改或再分发的授权**。需要商业授权请联系作者。
完整条款见 [`LICENSE`](LICENSE)，权属、逆向条款与第三方组件说明见 [`NOTICE.md`](NOTICE.md)。

---


## 免责声明

本工具仅用于管理**本人拥有或已获授权**的账号。使用者应自行遵守 Steam 订阅协议及所在地法律法规，
因使用本工具产生的账号封禁、数据丢失或其他后果由使用者自行承担。作者不对第三方供应商的数据合法性负责。

---

## 许可

源码仅公开用于学习与参考，**保留所有权利**，未经许可不得商用、二次分发或用于闭源产品。
具体条款见 [`LICENSE`](LICENSE)。
