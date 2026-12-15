[English](README.md) | 简体中文

# 托盘驻留 · TrayKeep

给指定的 Windows 程序加一个开关：**点 × 或最小化 = 隐藏到系统托盘继续在后台运行**，而不是退出。

A tiny Windows utility that makes closing or minimizing selected apps hide them to the system tray instead of quitting — the app keeps running in the background. Single exe, .NET Framework 4.x (built into Windows), no installer.

![screenshot](docs/screenshot.png)

## 功能

- **关闭不退出**：为某个程序打开开关后，点击它窗口右上角的 × 或最小化按钮，窗口会隐藏到托盘，进程继续在后台运行
- **真正的退出仍然方便**：在被守护的窗口上按 `Alt + F4` 会真正退出该程序；也可以在托盘菜单 / 列表右键菜单里选「真正退出」
- **兼容自绘标题栏**：针对 Chromium / Electron 应用（`titleBarOverlay` 这类标题栏按钮不走标准 `WM_CLOSE`）做了专门处理，点 × 同样只隐藏
- **按程序聚合托盘图标**：被守护的程序在系统托盘有独立图标，双击恢复窗口，右键可恢复 / 真正退出
- **列表管理**：显示当前运行的应用与窗口标题，支持搜索（应用名 / exe 名 / 窗口标题）和筛选（全部 / 已启用 / 运行中 / 已隐藏）
- **恢复全部隐藏窗口**：面板按钮或自定义全局热键
- **其他**：开机自启开关、中英双语、深 / 浅色主题；管理器窗口自己的 × 也只是隐藏到托盘（托盘双击重新打开）
- 配置保存在 `%APPDATA%\AppTrayManager\config.json`，无任何网络功能

## 运行要求

- Windows 10 / 11（x64）
- .NET Framework 4.x（Windows 自带，无需安装）
- 无需安装，单个 `AppTrayManager.exe` 即可运行

## 使用

1. 下载仓库根目录的 `AppTrayManager.exe`（或按下方说明自行编译），双击运行
2. 打开你想守护的程序（或点左下角「添加程序…」手动选 exe）
3. 在列表里把该程序的「后台守护」开关打开
4. 之后点它的 × 或最小化 → 窗口消失，托盘出现该程序的图标，进程继续运行
5. 双击托盘图标恢复窗口；右键托盘图标可「退出 xxx（真正关闭）」
6. 可选：在「恢复全部隐藏窗口快捷键」处设置全局热键；勾选「开机自启动」

## 工作原理与安全说明（请先读）

TrayKeep 要让**其他进程**的窗口把「关闭」改成「隐藏」，做法和市面上同类工具一致：往目标程序注入一个很小的原生 DLL。

- 注入的 DLL 是 [`src/HiderHook.c`](src/HiderHook.c)（编译产物 `HiderHook64.dll`，约 220 KB，同时内嵌在 exe 资源里，首次使用时释放到 `%APPDATA%\AppTrayManager\`）
- 它只做一件事：用 `SetWindowLongPtrW(GWLP_WNDPROC)` 替换该程序顶层窗口的窗口过程，拦截 `WM_CLOSE`、`WM_SYSCOMMAND`（`SC_CLOSE` / `SC_MINIMIZE`）和非客户区 `HTCLOSE` / `HTMINBUTTON` 点击，改为 `ShowWindow(SW_HIDE)`
- 恢复窗口、真正退出、退出管理器时都会解除挂钩；DLL 还会检测管理器进程的命名互斥体 `Local\AppTrayManagerRunning`，管理器不在了就自动还原窗口过程并放行
- **只影响你在列表里显式开启开关的程序**，其余程序完全不受影响

**关于杀毒软件**：因为包含「打开其他进程 → 远程线程加载 DLL → 挂钩窗口过程」这一套行为，Windows Defender 或其他杀软**可能报毒或拦截**，这是所有 close-to-tray / 注入类工具的通病。本仓库全部源码公开（C# 管理器 + 几十行 C 的 DLL），你可以先读代码，再用 `build.ps1` 自己编译一份使用。

其他限制：

- 只支持 64 位程序（32 位进程会在列表里提示「32 位程序暂不支持」）
- 如果目标程序以管理员身份运行，TrayKeep 也需要以管理员身份运行才能注入成功
- 受保护/反作弊类程序注入会被拒绝或导致其异常，请不要对这类程序使用

## 从源码构建

系统自带的 `csc.exe` 就能编译，无需 Visual Studio：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

输出 `dist\AppTrayManager.exe`（已内嵌 `app.ico` 作为程序图标，`HiderHook64.dll` 作为资源）。

`HiderHook64.dll` 已随仓库提供。如果修改了 `src\HiderHook.c`，可以用 [zig](https://ziglang.org/) 重新编译（x64）：

```powershell
cd src
zig cc -target x86_64-windows-gnu -shared -O2 -o HiderHook64.dll HiderHook.c
```

也可以使用任何能生成 64 位 Windows DLL 的 C 编译器（需导出 `Install` 符号）。

## 文件结构

```
traykeep/
├─ src/
│  ├─ AppTrayManager.cs   # 全部管理器逻辑：窗口扫描、规则、托盘、热键、UI
│  ├─ HiderHook.c         # 注入到目标进程的窗口过程钩子（C 源码）
│  ├─ HiderHook64.dll     # 上者的编译产物（也会内嵌进 exe）
│  ├─ app.ico             # 程序图标
│  └─ app-128.png         # 图标原图
├─ build.ps1              # 用 Windows 自带的 csc 编译
├─ docs/screenshot.png
└─ LICENSE (MIT)
```

## License

[MIT](LICENSE)
