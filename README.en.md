<p align="center"><img src="logo.png" width="96" alt="PetitPlanetFPS"></p>
<h1 align="center">PetitPlanetFPS</h1>
<p align="center">An offline Windows utility for switching the 60 FPS preset in Petit Planet to 240 FPS and back.</p>
<p align="center">
  <a href="README.md">简体中文</a> · <strong>English</strong>
</p>
<p align="center">
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/releases/latest"><strong>Download for Windows</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/actions/workflows/windows.yml">Build history</a> &nbsp; · &nbsp;
  <a href="https://github.com/K4nbeK0tori/PetitPlanetFPS/issues">Report an issue</a> &nbsp; · &nbsp;
  <a href="LICENSE">MIT</a>
</p>

> [!WARNING]
> This unofficial tool has only been verified with resource build `6985709` of the mainland China Windows client. The modified file differs from the official manifest. Repairs or updates may overwrite it, and using it may lead to an account ban. Use at your own risk.

| 1 · Backup verified, ready to switch | 2 · 240 FPS target applied |
| :---: | :---: |
| ![60 FPS with the 240 FPS button enabled](BackupReady.png) | ![240 FPS with both controls locked again](Preview.png) |

Click either image to enlarge it. The left image simulates a verified backup in the v1.2 UI. Both paths are examples.

**Why does the game still say 60?** The tool changes the target behind the **60** preset. Its label and the 30 FPS preset stay the same. Select **60** in the game after switching. The large number in the tool shows the configured target. Use a GPU performance overlay to measure actual FPS. The tool does not generate frames.

## Download and verify

1. Use 64-bit Windows 10 or 11 with .NET Framework 4.8. Let the game finish downloading its resources, then exit both the game and its launcher.
2. Open the [latest release](https://github.com/K4nbeK0tori/PetitPlanetFPS/releases/latest). Under **Assets**, download the archive ending in `-win.zip` and `SHA256SUMS.txt`. The **Source code** archives are for developers.
3. Open PowerShell in your download folder. Replace the example filename if you downloaded a different version.

```powershell
Get-FileHash .\PetitPlanetFPS-v1.2.0-win.zip -Algorithm SHA256
Get-Content .\SHA256SUMS.txt
```

Compare the two 64-character hashes, ignoring letter case. If they differ, stop and download the files again from the release page. The separate `SHA256.txt` inside the archive covers `PetitPlanetFPS.exe`.

> [!IMPORTANT]
> v1.2.0 is unsigned. Windows SmartScreen may show an unknown publisher warning. A matching hash checks file contents but cannot establish publisher identity. Keep Windows protections enabled. If you cannot verify the source, do not run the file.

## Switch to 240 FPS

The interface is in Simplified Chinese. Match the bold labels below to the buttons in the screenshots.

| Step | Action | What to expect |
| --- | --- | --- |
| 1 · Locate | Extract the ZIP into its own folder and open `PetitPlanetFPS.exe`. Check **游戏目录** (game folder). If needed, click **选择游戏** (Select game) and choose `PetitPlanet.exe`. | The original file shows **60 FPS · 原版档位**. If it already shows 240, skip to step 4. |
| 2 · Back up | Click **备份原文件** (Back up original). Wait for confirmation and note the backup location. | The button changes to **重新校验备份** (Recheck backup). **设为 240 FPS** becomes available. This step leaves the installed game file unchanged. |
| 3 · Apply | Click **设为 240 FPS** (Set to 240 FPS). Check the path, read the risk notice and confirm. | After verification the window shows **240 FPS · 已修改**. Both preset buttons lock again. |
| 4 · Verify | Close the tool, launch the game and select **60** in graphics settings. Compare the same scene during gameplay with your GPU overlay. | Performance varies with the scene, hardware, VSync and driver limits. A steady 240 FPS is not guaranteed. |

## Restore and uninstall

1. Exit the game and launcher. Open the tool and confirm the installation folder.
2. Click **备份原文件** to verify the backup again. Click **恢复 60 FPS** (Restore 60 FPS) and confirm.
3. Wait for successful verification and **60 FPS · 原版档位**. Restore before updating the game whenever possible.
4. Once the game works normally, delete the tool folder if desired. Deleting the EXE alone leaves the resource unchanged. You can keep the backups.

Paste `%LOCALAPPDATA%\PetitPlanetFPS\Backups` into File Explorer. The original backup is `6985709-60.bak`. The tool keeps one verified copy per preset. If it first sees a recognized 220 or 240 FPS file, it saves that file and reconstructs a 60 FPS copy that must match the original hash. The legacy 220 FPS file is accepted as input only.

## Troubleshooting

| Symptom | What to check |
| --- | --- |
| Both presets are disabled | Back up after opening the app, changing folders or switching presets. The current preset stays disabled after verification. |
| Missing resource or unsupported build | Select the game executable and finish downloading resources. If an update changed the file, stop using this version. Use the official launcher to repair it if needed. Never copy an old resource over an updated one. |
| Invalid backup, file changed or access denied | Preserve existing backups. Exit the game and launcher, check free space and folder permissions, then reselect the folder and verify again. Report persistent errors. |
| The tool says 240 but the overlay shows 60 or 120 | Select **60** in the game. Check VSync, driver caps and graphics workload. After exiting, reopen the tool to see whether the launcher restored the original file. |

[Report an issue](https://github.com/K4nbeK0tori/PetitPlanetFPS/issues) with the tool and resource versions, steps and exact error text. Redact personal paths and usernames. Do not upload game files or backups.

## Technical notes

<details>
<summary>How the preset works, write checks and known SHA-256 hashes</summary>

The registry stores a preset selection. Tracing `TargetFrameRateEntry` and `GM.FrameRate` led to the `UI_SETTING_GRAPHICS_FPS` record in an LZ4 sequence in this file.

`PetitPlanet_Data\Persistent\AssetBundle\blocks\00\00000062.blk`

For build 6985709, setting 20 has two values, [30, 60], with default index 1. The verified samples are 7,793,779 bytes long and differ at zero-based offset 2,673,341. The second value changes from 60 (0x3C) to 240 (0xF0). The display labels and index stay unchanged. This offset applies only to the complete files identified below.

The initial DLL-only experiment still measured 60 FPS. The tester later reported reaching 240 FPS with the original DLL and the modified resource. The tool leaves DLLs, the registry and game manifests untouched and never accesses game process memory.

| Preset | SHA-256 |
| --- | --- |
| 60 original | DF907141370EEAE30184D8A2DDFFF2FD305722A3E7871731C785AC1D44297218 |
| 220 legacy | 00C57BBE5C89647E176E9B86651EBFF4EEE79156CB22049ADA2B3876C921CDD8 |
| 240 | 7E8B17A021ECD75C507A9A02A795F6D1208C6CB286BEFEEAA4A8A91C2E2E9A76 |

Before writing, the tool checks for a running game, verifies file size, SHA-256 and the preset byte, and checks the backups. It verifies the target in memory and in a temporary file in the same directory, replaces the resource with `File.Replace`, then verifies it again from disk. Restoration must match the original SHA-256.

</details>

### Build and test

Use PowerShell on 64-bit Windows 10 or 11 with .NET Framework 4.8. No third-party dependencies are required.

```powershell
.\build.ps1
.\smoke.ps1
.\test.ps1 -Sample 'D:\Samples\00000062.blk'
```

The build produces `PetitPlanetFPS.exe`. The smoke test checks embedded assets and rejection of synthetic input without a game installation. The last command is optional. Close the game and supply a local verified sample for round-trip, repeat operation and backup checks on temporary copies. No game files are included.

GitHub Actions runs the build and smoke test on pushes to main, pull requests and manual runs. To release, update `AssemblyVersion` in `Main.cs` and push a matching `vX.Y.Z` tag to the upstream repository. The release job verifies the ZIP checksum before publishing.

<details>
<summary>Signing notes for maintainers</summary>

With a trusted code signing certificate and the Windows SDK installed, run `sign.ps1` with the current user's certificate thumbprint and the provider's timestamp URL. Sign and verify after building, then regenerate hashes and package the files. See [Microsoft's SmartScreen guidance](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation). Automated releases currently skip signing. An application to SignPath Foundation has been submitted. Approval has not been confirmed.

</details>

## Privacy and license

The app processes files locally. It does not connect to the network or collect or transmit personal data. The app credits GPT6.3Astra. [K4nbeK0tori](https://github.com/K4nbeK0tori) maintains the project, reviews contributions and manages releases. Pull requests are welcome.

The [MIT license](LICENSE) covers this project. Third-party game assets and trademarks are excluded. This project is independent of the game publisher.
