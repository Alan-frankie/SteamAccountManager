# 构建与发布

## 环境要求

| 项 | 版本 |
| :-- | :-- |
| .NET SDK | 10.0.404（见 `global.json`，`rollForward: latestPatch`） |
| Windows SDK | 10.0.26100 及以上（`Microsoft.Windows.SDK.BuildTools` 自带） |
| 系统 | Windows 10 1809+ / Windows 11 x64 |
| 工具链 | Visual Studio 2022+ 或仅命令行 + Windows App SDK |

## 构建

```bash
dotnet restore src/SteamAccountManager.WinUI/SteamAccountManager.WinUI.csproj
dotnet build src/SteamAccountManager.WinUI/SteamAccountManager.WinUI.csproj -c Release -p:Platform=x64
```

产物路径由 `Directory.Build.props` 统一固定到 `artifacts/bin/<Configuration>/`，
避免多项目互相覆盖。

## 发布单文件

```bash
dotnet publish src/SteamAccountManager.WinUI/SteamAccountManager.WinUI.csproj \
  -c Release \
  -p:Platform=x64 \
  -p:PublishSingleFile=true \
  -p:WindowsAppSDKSelfContained=true
```

关键参数已在 csproj 中固定，命令行只需覆盖需要变的部分。

## 踩过的坑

### XAML 资源解析失败（0x802B000A）

`ProjectPriFileName` 必须是 `resources.pri`。

MRT 运行时按 **exe 文件名** 查找 `<exe>.pri`。若 PRI 随程序集名命名
（`SteamAccountManager.pri`），程序一旦改名就找不到资源，抛
`XamlParseException`。单文件发布场景尤其容易踩到。

### 裁剪把 XAML 反射用到的类型裁掉

WinUI 不支持 `TrimMode=full`：XAML 靠反射解析类型，全量裁剪会把
`MainWindow.xaml` 需要的类型裁没，表现为启动即崩。

必须用 `TrimMode=partial`，只裁剪标记 `IsTrimmable` 的程序集。

### 单文件 + WinUI 的 DLL 重定向

`IncludeAllContentForSelfExtract` 和 `IncludeNativeLibrariesForSelfExtract`
两个都要开。只开一个会出现「原生库找不到」或「DLL 加载失败」。

### 未打包应用（WindowsPackageType=None）的运行时依赖

自包含 + `WindowsAppSDKSelfContained=true` 才能脱离 Windows App SDK 运行时分发。
否则用户机器上没装 Runtime 时启动无反应、无报错。

## 发布检查清单

- [ ] `dotnet publish -c Release` 无警告
- [ ] exe 改名后仍能正常启动（验证 PRI 命名）
- [ ] 干净虚拟机（未装 .NET / Windows App SDK）双击可运行
- [ ] 账号文件加密后重开程序能正常解密
- [ ] 数据目录迁移到另一个盘后功能正常
- [ ] 版本号三处一致：csproj `<Version>`、`app.manifest`、关于页
- [ ] 发布包不含 PDB、不含源码路径
- [ ] Release notes 与 `CHANGELOG.md` 对应

## 关于本仓库

本仓库是架构骨架：`Contracts/` 里的接口没有实现，`Services/` 只有 3 个通用组件。
因此 `dotnet build` 能过，但运行只有外壳界面。要产出完整程序，需要补回业务实现。
