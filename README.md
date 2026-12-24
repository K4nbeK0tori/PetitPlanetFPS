# PetitPlanetFPS

[下载 Windows 版](https://github.com/K4nbeK0tori/PetitPlanetFPS/releases/latest) · [构建状态](https://github.com/K4nbeK0tori/PetitPlanetFPS/actions/workflows/windows.yml) · [MIT 许可证](LICENSE)

Unofficial offline Windows utility for Petit Planet. It backs up a known game resource and switches its frame rate setting between 60 and 240 FPS. It does not alter the game executable, bypass integrity checks or distribute game files. Game updates or verification may undo the change. Use at your own risk.

![星布谷地帧率工具界面](Preview.png)

新版加入原创萌芽星球图标、星光、轨道动画和按钮反馈。点击右上角可暂停动画，最小化窗口时自动停止刷新。Logo 和多尺寸图标已嵌入 EXE，运行时不需要外部图片。

星布谷地 Windows 版的离线帧率档位工具。支持经验证的国服资源版本 6985709。可在 60 和 240 FPS 之间切换，也能识别之前测试过的 220 FPS 文件。

## 使用

1. 退出游戏和启动器，解压后运行 PetitPlanetFPS.exe。程序未签名，建议先审阅源码并自行编译。
2. 核对自动识别的安装目录。如果路径不对，点击「选择游戏」，选中 PetitPlanet.exe。
3. 点击「备份原文件」。当前资源和原版 60 帧副本都通过校验后，才可选择其他档位。已修改的文件会保留当前副本，并从中生成与原版哈希一致的 60 帧备份。
4. 选择「设为 240 FPS」或「恢复 60 FPS」，阅读风险提示并确认。每次切换或重新选择目录后都需再次点击备份，已验证的备份会复用。
5. 启动游戏，在设置里选「60」。档位名称不变。恢复后该档位重新对应原版 60 FPS。

240 是目标值，实际渲染速度还取决于场景、硬件、驱动限帧和垂直同步。窗口显示的是资源配置值，实时帧率可用性能监控工具查看。程序不提供补帧。

本工具由 GPT6.3Astra 制作。使用本工具可能导致账号封禁，风险由使用者自行承担，作者不承担责任。

**风险**　非官方工具。修改后文件与官方清单不一致，可能触发修复、更新覆盖或账号风险。建议在更新前恢复原版。遇到不支持的版本请停止使用，必要时使用启动器修复。请勿分发游戏资源和个人备份。

## 原理和验证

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

## 编译与测试

在 64 位 Windows 10/11 上使用 .NET Framework 4.8 和 PowerShell。无需第三方依赖。打开项目目录后执行以下命令。

```powershell
.\build.ps1
.\test.ps1 -Sample 'D:\Samples\00000062.blk'
```

将示例路径替换为本机已验证的文件。请在游戏退出时测试。测试仅对临时副本执行切换、重复设置、备份检查和未知版本拒写检查。编译产物为 PetitPlanetFPS.exe。仓库不包含任何游戏文件。


## Windows 签名与发布

当前发布包未签名。Windows SmartScreen 可能提示发行者未知。请保留安全防护，来源或哈希不确定时不要运行。SHA256.txt 仅用于比对文件内容，不能证明发行者身份。

发布者如已取得受信任的代码签名证书，可在装有 Windows SDK 的开发者 PowerShell 中运行 sign.ps1，传入当前用户证书的 Thumbprint 和证书机构提供的 TimestampUrl。先构建，再签名与验证，最后重新计算 SHA-256 并打包。新版本即使已签名也可能触发信誉提示。详见 [Microsoft SmartScreen 说明](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation)。


## 自动构建和发布

main 分支、拉取请求和手动运行均会编译、检查嵌入资源、测试未知文件拒写并生成压缩包。CI 使用合成文件，不上传游戏资源。真实样本的往返测试由维护者在本地执行。发布时先更新 Main.cs 中的 AssemblyVersion，推送匹配的 vX.Y.Z 标签。只有源仓库的标签推送能创建 Release。下载后使用 Get-FileHash 核对压缩包与 SHA256SUMS.txt。

## 隐私、卸载与维护

程序仅在本机处理文件，不联网，不收集或发送用户信息。卸载前先在工具内恢复 60 FPS，确认正常后删除程序及不再需要的备份。如版本已变化，使用官方启动器修复。
维护者、代码审核及发布负责人为 [K4nbeK0tori](https://github.com/K4nbeK0tori)。外部贡献请提交拉取请求供审核。当前未获得 SignPath 签名。

项目按 [MIT](LICENSE) 许可发布。许可不涵盖第三方游戏资源或商标。项目与游戏厂商无关联。

