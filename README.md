**English** | [简体中文](#简体中文)

# TrayKeep

A tiny Windows utility that adds a switch to selected apps: **clicking × or minimizing hides them to the system tray and keeps them running** instead of quitting.

Single exe, .NET Framework 4.x (built into Windows), no installer.

![screenshot](docs/screenshot-en.png)

## Features

- **Close without quitting**: enable the switch for an app, and clicking its × or minimize button hides the window to the tray while the process keeps running
- **Real quit is still easy**: press `Alt + F4` on a guarded window to actually close the app; or pick "Exit ... (really quit)" from the tray / context menu
- **Custom title bars supported**: special handling for Chromium / Electron apps (whose `titleBarOverlay` buttons don't go through standard `WM_CLOSE`) — × still only hides
- **Per-app tray icons**: each guarded app gets its own tray icon; double-click to restore, right-click to restore / really quit
- **List management**: shows running apps and window titles, with search (app name / exe name / window title) and filters (all / enabled / running / hidden)
- **Restore all hidden windows**: panel button or a custom global hotkey
- **More**: launch-at-sign-in toggle, English/Chinese UI, theme: follow system / light / dark; the manager's own × also only hides to the tray (double-click the tray icon to reopen)
- Config is stored in `%APPDATA%\AppTrayManager\config.json`; no network functionality whatsoever

## Requirements

- Windows 10 / 11 (x64)
- .NET Framework 4.x (built into Windows, no install needed)
- No installation — run the single `AppTrayManager.exe`

## Usage

1. Download `AppTrayManager.exe` from the repo root (or build it yourself, see below) and double-click to run
2. Open the app you want to guard (or click "Add program…" at the bottom left to pick an exe)
3. Turn on the "background guard" switch for that app in the list
4. Now click its × or minimize → the window disappears, its icon appears in the tray, and the process keeps running
5. Double-click the tray icon to restore the window; right-click → "Exit xxx (really quit)"
6. Optional: set a global hotkey for "restore all hidden windows"; enable "start with Windows"

## How it works & security notes (please read)

To turn another process's "close" into "hide", TrayKeep does what other close-to-tray tools do: inject a tiny native DLL into the target process.

- The injected DLL is [`src/HiderHook.c`](src/HiderHook.c) (built as `HiderHook64.dll`, ~220 KB, also embedded in the exe and extracted to `%APPDATA%\AppTrayManager\` on first use)
- It does one thing: replace the target top-level window's window procedure with `SetWindowLongPtrW(GWLP_WNDPROC)`, intercept `WM_CLOSE`, `WM_SYSCOMMAND` (`SC_CLOSE` / `SC_MINIMIZE`) and non-client `HTCLOSE` / `HTMINBUTTON` clicks, and turn them into `ShowWindow(SW_HIDE)`
- Restoring the window, really quitting, or exiting the manager all unhook it; the DLL also watches the manager's named mutex `Local\AppTrayManagerRunning` and restores the window procedure automatically if the manager is gone
- **Only affects apps you explicitly enabled in the list**; everything else is untouched

**About antivirus software**: because it does "open another process → load a DLL via remote thread → hook the window procedure", Windows Defender or other AV may flag or block it — a common trait of all close-to-tray / injection tools. All source code is in this repo (a C# manager + a few dozen lines of C for the DLL); read it first, then build your own copy with `build.ps1`.

Other limitations:

- 64-bit apps only (32-bit processes show "32-bit apps not supported yet" in the list)
- If the target app runs as administrator, TrayKeep must also run as administrator to inject successfully
- Protected / anti-cheat apps will reject injection or misbehave — do not use it on those

## Build from source

The built-in `csc.exe` is enough — no Visual Studio needed:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output: `dist\AppTrayManager.exe` (with `app.ico` embedded as the app icon and `HiderHook64.dll` as a resource).

`HiderHook64.dll` is included in the repo. If you modify `src\HiderHook.c`, rebuild it (x64) with [zig](https://ziglang.org/):

```powershell
cd src
zig cc -target x86_64-windows-gnu -shared -O2 -o HiderHook64.dll HiderHook.c
```

Any C compiler that produces a 64-bit Windows DLL works too (must export the `Install` symbol).

## Project layout

```
traykeep/
├─ src/
│  ├─ AppTrayManager.cs   # all manager logic: window scanning, rules, tray, hotkeys, UI
│  ├─ HiderHook.c         # window-procedure hook injected into target processes (C source)
│  ├─ HiderHook64.dll     # its build output (also embedded in the exe)
│  ├─ app.ico             # app icon
│  └─ app-128.png         # icon source image
├─ build.ps1              # build with the built-in csc
├─ docs/screenshot-en.png
└─ LICENSE (MIT)
```

## License

[MIT](LICENSE)

---

## 简体中文

# TrayKeep（托盘驻留）

小巧的 Windows 工具：给选定的应用加一个开关——**点 × 或最小化时隐藏到系统托盘、进程继续运行**，而不是退出。

单 exe，仅依赖系统自带的 .NET Framework 4.x，无需安装。

![screenshot](docs/screenshot.png)

## 功能

- **关闭不退出**：为某个应用打开开关后，点它的 × 或最小化按钮，窗口隐藏到托盘，进程继续运行
- **真退出依然方便**：对受托窗口按 `Alt + F4` 会真正关闭；或在托盘/右键菜单选「退出 xxx（真正退出）」
- **支持自定义标题栏**：专门处理 Chromium / Electron 应用（它们的 `titleBarOverlay` 按钮不走标准 `WM_CLOSE`）——× 只会隐藏
- **每个应用独立托盘图标**：双击恢复窗口；右键恢复 / 真正退出
- **列表管理**：显示正在运行的应用与窗口标题，支持搜索（应用名 / exe 名 / 窗口标题）和筛选（全部 / 已启用 / 运行中 / 已隐藏）
- **一键恢复所有隐藏窗口**：面板按钮或自定义全局热键
- **其他**：开机自启开关、中英语界面、主题跟随系统 / 浅色 / 深色；管理器自己的 × 也只是隐藏到托盘（双击托盘图标重新打开）
- 配置保存在 `%APPDATA%\AppTrayManager\config.json`；完全没有任何网络功能

## 环境要求

- Windows 10 / 11（x64）
- .NET Framework 4.x（系统自带，无需安装）
- 无需安装——直接运行单个 `AppTrayManager.exe`

## 使用

1. 从仓库根目录下载 `AppTrayManager.exe`（或按下文自行构建），双击运行
2. 打开想托管的应用（或点左下角「添加程序…」选择一个 exe）
3. 在列表里打开该应用的「后台守护」开关
4. 之后再点它的 × 或最小化 → 窗口消失、图标出现在托盘，进程继续运行
5. 双击托盘图标恢复窗口；右键 →「退出 xxx（真正退出）」
6. 可选：为「恢复所有隐藏窗口」设置全局热键；开启「开机自启」

## 工作原理与安全说明（请务必阅读）

为了把别的进程的「关闭」变成「隐藏」，TrayKeep 和其他关闭到托盘的工具一样：会向目标进程注入一个很小的原生 DLL。

- 被注入的 DLL 是 [`src/HiderHook.c`](src/HiderHook.c)（编译为 `HiderHook64.dll`，约 220 KB，也内嵌在 exe 里，首次使用时解压到 `%APPDATA%\AppTrayManager\`）
- 它只做一件事：用 `SetWindowLongPtrW(GWLP_WNDPROC)` 替换目标顶层窗口的窗口过程，拦截 `WM_CLOSE`、`WM_SYSCOMMAND`（`SC_CLOSE` / `SC_MINIMIZE`）以及非客户区的 `HTCLOSE` / `HTMINBUTTON` 点击，把它们变成 `ShowWindow(SW_HIDE)`
- 恢复窗口、真正退出或退出管理器时都会解除钩子；DLL 还监视管理器的命名互斥量 `Local\AppTrayManagerRunning`，如果管理器不在了会自动恢复原窗口过程
- **只影响你在列表里明确启用的应用**；其他程序完全不受影响

**关于杀毒软件**：由于它的行为是「打开另一个进程 → 通过远程线程加载 DLL → 钩住窗口过程」，Windows Defender 或其他杀毒软件可能报毒或拦截——这是所有关闭到托盘/注入类工具的共性。全部源码都在本仓库（一个 C# 管理器 + 几十行 C 的 DLL），请先读代码，再用 `build.ps1` 自行构建。

其他限制：

- 仅支持 64 位应用（32 位进程在列表里会显示「暂不支持 32 位应用」）
- 如果目标应用以管理员身份运行，TrayKeep 也需要以管理员身份运行才能注入成功
- 受保护 / 反作弊应用会拒绝注入或行为异常——不要对它们使用

## 从源码构建

系统自带的 `csc.exe` 足够，无需 Visual Studio：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

产物：`dist\AppTrayManager.exe`（内嵌 `app.ico` 图标和 `HiderHook64.dll` 资源）。

仓库自带 `HiderHook64.dll`。若修改了 `src\HiderHook.c`，用 [zig](https://ziglang.org/) 重新构建（x64）：

```powershell
cd src
zig cc -target x86_64-windows-gnu -shared -O2 -o HiderHook64.dll HiderHook.c
```

任何能产出 64 位 Windows DLL 的 C 编译器都可以（需导出 `Install` 符号）。

## 项目结构

```
traykeep/
├─ src/
│  ├─ AppTrayManager.cs   # 全部管理器逻辑：窗口扫描、规则、托盘、热键、界面
│  ├─ HiderHook.c         # 注入目标进程的窗口过程钩子（C 源码）
│  ├─ HiderHook64.dll     # 它的编译产物（也内嵌在 exe 中）
│  ├─ app.ico             # 应用图标
│  └─ app-128.png         # 图标源图
├─ build.ps1              # 用系统自带 csc 构建
├─ docs/screenshot.png
└─ LICENSE (MIT)
```

## 许可证

[MIT](LICENSE)
