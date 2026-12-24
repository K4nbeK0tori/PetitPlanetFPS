<p align="center"><img src="logo.png" width="96" alt="PetitPlanetFPS"></p>
<h1 align="center">PetitPlanetFPS</h1>
<p align="center">星布谷地 Windows 帧率工具 · 备份原文件，在 60 与 240 FPS 之间切换</p>
<p align="center">
  <strong>简体中文</strong> · <a href="README.en.md">English</a>
</p>
<p align="center">
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/releases/latest"><strong>下载 Windows 版</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/actions/workflows/windows.yml">构建记录</a> &nbsp; · &nbsp;
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/issues">反馈问题</a> &nbsp; · &nbsp;
  <a href="LICENSE">MIT</a>
</p>

> [!WARNING]
> 非官方工具，仅验证过国服 Windows 资源版本 `6985709`。修改后的文件与官方清单不一致，可能触发修复、更新覆盖或账号封禁。请自行评估风险。作者不承担使用后果。

| ① 原版已备份，可以切换 | ② 已切换至 240 FPS |
| :---: | :---: |
| ![60 帧档位，240 帧按钮已启用](BackupReady.png) | ![240 帧档位，操作按钮重新锁定](Preview.png) |

点击图片可放大。左图使用 v1.2 界面模拟备份通过后的状态，两图中的安装路径均为示例。

**为什么游戏里还是显示 60？** 工具只更改「60」档对应的目标值，菜单名称和「30」档保持原样。切换后仍需在游戏内选择「60」。窗口里的大数字是配置值，实际帧率请用显卡性能监控查看。工具不提供补帧。

## 下载与校验

1. 准备 64 位 Windows 10 或 11 和 .NET Framework 4.8。先确保游戏已完成资源下载，再完全退出游戏和启动器。
2. 打开 [最新版本](https://github.com/K4nbeK0tori/PetitPlanetFPS/releases/latest)，展开 **Assets**，下载名称以 `-win.zip` 结尾的压缩包和 `SHA256SUMS.txt`。GitHub 自动生成的 **Source code** 压缩包只包含源码。
3. 在下载目录打开 PowerShell，运行以下命令。示例使用 v1.2.0，其他版本请替换文件名。

```powershell
Get-FileHash .\PetitPlanetFPS-v1.2.0-win.zip -Algorithm SHA256
Get-Content .\SHA256SUMS.txt
```

核对两行中的 64 位十六进制哈希，大小写不影响结果。若不同，请停止并从发布页重新下载。解压后，包内的 `SHA256.txt` 对应 `PetitPlanetFPS.exe`。

> [!IMPORTANT]
> v1.2.0 未签名，Windows SmartScreen 可能提示未知发行者。哈希仅用于核对文件内容，无法证明发行者身份。请保留系统防护，无法确认来源时不要运行。

## 切换到 240 FPS

| 步骤 | 操作 | 如何确认 |
| --- | --- | --- |
| 1 · 定位游戏 | 解压到独立文件夹，打开 `PetitPlanetFPS.exe`。核对「游戏目录」，识别有误时点 **选择游戏**，选中游戏本体 `PetitPlanet.exe`。 | 原版显示 **60 FPS · 原版档位**。如果已经显示 240，直接进入游戏验证即可。 |
| 2 · 备份 | 点击 **备份原文件**，等待完成提示并记下备份目录。 | 按钮变为 **重新校验备份**，同时 **设为 240 FPS** 亮起。此步不会改写游戏文件。 |
| 3 · 应用 | 点击 **设为 240 FPS**，再次核对弹窗中的路径，阅读风险提示后确认。 | 出现文件校验成功提示，主界面显示 **240 FPS · 已修改**。两个档位按钮重新锁定。 |
| 4 · 验证 | 关闭工具，启动游戏，选择画质设置中的「60」档。进入星球后，在相同场景下用显卡性能监控对比。 | 实际帧率受场景、硬件、垂直同步和驱动限帧影响，无法保证稳定达到 240。 |

## 恢复原版与卸载

1. 完全退出游戏和启动器。打开工具并核对游戏目录。
2. 点击 **备份原文件**。即使之前已备份，也需重新校验。选择 **恢复 60 FPS** 并确认。
3. 等到显示 **60 FPS · 原版档位** 和校验成功。建议在游戏更新前完成恢复。
4. 确认游戏正常后，可以删除工具目录。仅删除 EXE 不会恢复游戏。备份可按需保留。

在文件资源管理器地址栏粘贴 `%LOCALAPPDATA%\PetitPlanetFPS\Backups`。原版备份为 `6985709-60.bak`。工具按档位保存并复用校验通过的副本。若首次打开时已是已知的 220 或 240 帧版本，备份时会保留当前文件，并重建一份与原版哈希一致的 60 帧副本。220 仅兼容旧文件，无法作为新目标选择。

## 常见问题

| 现象 | 处理方法 |
| --- | --- |
| 两个档位按钮都是灰色 | 初次打开、重新选择目录或切换后都要先备份。校验通过后，当前档位仍会保持灰色。 |
| 找不到资源或版本不匹配 | 确认选择的是游戏本体，资源已下载完整。更新后若仍无法识别，请停止使用该版本。需要恢复时优先使用官方启动器修复，不要覆盖新版资源。 |
| 提示备份损坏、文件变化或拒绝访问 | 保留现有备份，退出游戏和启动器，检查磁盘空间及文件夹写入权限。重新选择目录并校验。仍失败时请提交错误提示。 |
| 工具显示 240，实测只有 60 或 120 | 确认游戏选择「60」档，检查垂直同步、驱动帧率上限和画质负载。退出后重新打开工具，确认启动器是否还原了文件。 |

如需[反馈问题](https://github.com/K4nbeK0tori/PetitPlanetFPS/issues)，请附工具版本、游戏资源版本、操作步骤与错误文字。截图请遮住用户名和私人路径。请勿上传游戏资源或备份。

## 技术说明

<details>
<summary>查看档位原理、写入流程和已验证的文件哈希</summary>

注册表保存画质设置中的档位选择。分析 TargetFrameRateEntry 和 GM.FrameRate 相关逻辑后，在以下文件的局部 LZ4 数据中找到了 UI_SETTING_GRAPHICS_FPS 对应的设置记录。

`PetitPlanet_Data\Persistent\AssetBundle\blocks\00\00000062.blk`

该版本的设置编号为 20，列表有两项，默认索引为 1。原始值是 [30, 60]。对比已验证的样本，文件长度同为 7,793,779 字节，只有从零计数的偏移 2,673,341 不同。第二档的数值由 60（0x3C）改为 240（0xF0），显示名称、第一档和索引不变。这个偏移仅适用于下列完整文件。工具不搜索替换其他 60，也不需要通用解包器。

此前单独更改 DLL 初始化值后仍测得 60 FPS。后来恢复原版 DLL，仅保留该资源改动，测试者反馈仍可达到 240 FPS。这个结果支持当前版本只修改资源的做法，不能保证其他版本或机器有相同表现。程序不改 DLL、注册表或资源清单，不接触游戏进程内存。

| 档位 | SHA-256 |
| --- | --- |
| 60 原版 | DF907141370EEAE30184D8A2DDFFF2FD305722A3E7871731C785AC1D44297218 |
| 220 旧测试版 | 00C57BBE5C89647E176E9B86651EBFF4EEE79156CB22049ADA2B3876C921CDD8 |
| 240 | 7E8B17A021ECD75C507A9A02A795F6D1208C6CB286BEFEEAA4A8A91C2E2E9A76 |

写入前检测游戏进程、文件大小、完整 SHA-256 和档位字节。程序在内存中生成目标并核对目标哈希，将当前版本备份到 `%LOCALAPPDATA%\PetitPlanetFPS\Backups`，每档保留一份。已有备份须通过校验。临时文件写入同目录，复核后通过 File.Replace 替换，再从磁盘读回验证。恢复操作同样要求结果匹配原版 SHA-256，因此已知的修改版即使没有原版备份也可恢复。出现异常时请保留备份并重新检查文件。

</details>

### 编译与测试

在 64 位 Windows 10/11 上使用 .NET Framework 4.8 和 PowerShell。无需第三方依赖。打开项目目录后执行以下命令。

```powershell
.\build.ps1
.\test.ps1 -Sample 'D:\Samples\00000062.blk'
```

将示例路径替换为本机已验证的文件。请在游戏退出时测试。测试仅对临时副本执行切换、重复设置、备份检查和未知版本拒写检查。编译产物为 PetitPlanetFPS.exe。仓库不包含任何游戏文件。

`smoke.ps1` 使用合成样本检查未知文件拒写和嵌入资源，无需安装游戏。GitHub Actions 在主分支推送、拉取请求或手动触发时编译并运行此检查。发布前更新 `Main.cs` 的 `AssemblyVersion`，再向源仓库推送匹配的 `vX.Y.Z` 标签。发布任务核对 ZIP 哈希后创建 Release。

<details>
<summary>维护者的签名说明</summary>

发布者如已取得受信任的代码签名证书，可在装有 Windows SDK 的开发者 PowerShell 中运行 sign.ps1，传入当前用户证书的 Thumbprint 和证书机构提供的 TimestampUrl。先构建，再签名与验证，最后重新计算 SHA-256 并打包。新版本即使已签名也可能触发信誉提示。详见 [Microsoft SmartScreen 说明](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation)。
自动发布流程目前不执行签名。SignPath Foundation 申请已提交，尚未确认获批。

</details>

## 隐私与许可

程序仅在本机处理文件，不联网，不收集或发送用户信息。工具制作署名为 GPT6.3Astra。[K4nbeK0tori](https://github.com/K4nbeK0tori) 负责维护、审核外部贡献和发布。欢迎通过 Pull Request 提交改进。

项目采用 [MIT 许可证](LICENSE)，不涵盖第三方游戏资源或商标。项目与游戏厂商无关联。
