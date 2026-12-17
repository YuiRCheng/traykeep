using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Automation;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AppTrayManager
{
    internal static class Native
    {
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MODULEENTRY32W
        {
            public uint dwSize;
            public uint th32ModuleID;
            public uint th32ProcessID;
            public uint GlblcntUsage;
            public uint ProccntUsage;
            public IntPtr modBaseAddr;
            public uint modBaseSize;
            public IntPtr hModule;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szModule;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExePath;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowsHookExW(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint threadId);

        [DllImport("user32.dll")]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT p);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessageTimeoutW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern uint GetDpiForWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLengthW(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextW(IntPtr hWnd, StringBuilder sb, int max);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassNameW(IntPtr hWnd, StringBuilder sb, int max);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        public static extern IntPtr GetWindowLongPtrW(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

        [DllImport("user32.dll")]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern void SwitchToThisWindow(IntPtr hWnd, bool fAltTab);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowW(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessageW(string lpString);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr h);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr VirtualAllocEx(IntPtr hProc, IntPtr addr, uint size, uint type, uint protect);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool VirtualFreeEx(IntPtr hProc, IntPtr addr, uint size, uint type);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteProcessMemory(IntPtr hProc, IntPtr addr, byte[] buf, uint size, out uint written);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateRemoteThread(IntPtr hProc, IntPtr attrs, uint stackSize, IntPtr startAddr, IntPtr param, uint flags, out uint tid);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(IntPtr h, uint ms);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetExitCodeThread(IntPtr h, out uint code);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetModuleHandleW(string name);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool IsWow64Process(IntPtr hProc, out bool wow64);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool QueryFullProcessImageNameW(IntPtr hProc, uint flags, StringBuilder sb, ref uint size);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool Module32FirstW(IntPtr snap, ref MODULEENTRY32W me);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool Module32NextW(IntPtr snap, ref MODULEENTRY32W me);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    }

    internal static class HookApi
    {
        public static readonly uint MsgForceClose = Native.RegisterWindowMessageW("AppTrayManager.ForceClose.v1");
        public static readonly uint MsgUnhook = Native.RegisterWindowMessageW("AppTrayManager.Unhook.v1");
        public static readonly uint MsgShowManager = Native.RegisterWindowMessageW("AppTrayManager.ShowManager.v1");

        public const int SW_HIDE = 0;
        public const int SW_SHOW = 5;
        public const int SW_RESTORE = 9;

        private const uint PROCESS_NEEDED = 0x143A;
        private const uint MEM_COMMIT = 0x1000;
        private const uint MEM_RESERVE = 0x2000;
        private const uint PAGE_READWRITE = 0x04;
        private const uint MEM_RELEASE = 0x8000;

        private static string WinErr(string prefix)
        {
            int code = Marshal.GetLastWin32Error();
            return prefix + "（错误码 " + code + "）";
        }

        private static IntPtr FindRemoteModuleBase(uint pid, string moduleName)
        {
            IntPtr snap = Native.CreateToolhelp32Snapshot(0x00000018, pid);
            if (snap == IntPtr.Zero || snap == new IntPtr(-1))
                return IntPtr.Zero;
            try
            {
                Native.MODULEENTRY32W me = new Native.MODULEENTRY32W();
                me.dwSize = (uint)Marshal.SizeOf(typeof(Native.MODULEENTRY32W));
                if (Native.Module32FirstW(snap, ref me))
                {
                    do
                    {
                        if (string.Equals(me.szModule, moduleName, StringComparison.OrdinalIgnoreCase))
                            return me.modBaseAddr;
                    }
                    while (Native.Module32NextW(snap, ref me));
                }
            }
            finally
            {
                Native.CloseHandle(snap);
            }
            return IntPtr.Zero;
        }

        private static int RvaToFileOffset(byte[] b, int peOff, int rva)
        {
            ushort numSections = BitConverter.ToUInt16(b, peOff + 6);
            ushort optHeaderSize = BitConverter.ToUInt16(b, peOff + 20);
            int secOff = peOff + 24 + optHeaderSize;
            for (int i = 0; i < numSections; i++)
            {
                int off = secOff + i * 40;
                int vSize = BitConverter.ToInt32(b, off + 8);
                int vAddr = BitConverter.ToInt32(b, off + 12);
                int rawSize = BitConverter.ToInt32(b, off + 16);
                int rawPtr = BitConverter.ToInt32(b, off + 20);
                int span = Math.Max(vSize, rawSize);
                if (rva >= vAddr && rva < vAddr + span)
                    return rawPtr + (rva - vAddr);
            }
            return -1;
        }

        private static uint GetExportRva(string dllPath, string exportName)
        {
            byte[] b = File.ReadAllBytes(dllPath);
            int peOff = BitConverter.ToInt32(b, 0x3C);
            ushort magic = BitConverter.ToUInt16(b, peOff + 24);
            int expDirRvaOff = (magic == 0x20B) ? (peOff + 24 + 112) : (peOff + 24 + 96);
            int expRva = BitConverter.ToInt32(b, expDirRvaOff);
            if (expRva == 0) return 0;
            int expOff = RvaToFileOffset(b, peOff, expRva);
            if (expOff < 0) return 0;

            int numNames = BitConverter.ToInt32(b, expOff + 24);
            int addrFuncsRva = BitConverter.ToInt32(b, expOff + 28);
            int addrNamesRva = BitConverter.ToInt32(b, expOff + 32);
            int addrOrdsRva = BitConverter.ToInt32(b, expOff + 36);

            int addrFuncsOff = RvaToFileOffset(b, peOff, addrFuncsRva);
            int addrNamesOff = RvaToFileOffset(b, peOff, addrNamesRva);
            int addrOrdsOff = RvaToFileOffset(b, peOff, addrOrdsRva);

            for (int i = 0; i < numNames; i++)
            {
                int nameRva = BitConverter.ToInt32(b, addrNamesOff + i * 4);
                int nameOff = RvaToFileOffset(b, peOff, nameRva);
                if (nameOff < 0) continue;
                int end = nameOff;
                while (end < b.Length && b[end] != 0) end++;
                string name = Encoding.ASCII.GetString(b, nameOff, end - nameOff);
                if (string.Equals(name, exportName, StringComparison.Ordinal))
                {
                    ushort ord = BitConverter.ToUInt16(b, addrOrdsOff + i * 2);
                    return BitConverter.ToUInt32(b, addrFuncsOff + ord * 4);
                }
            }
            return 0;
        }

        public static bool TryHookWindow(IntPtr hwnd, uint pid, out string error)
        {
            error = null;
            IntPtr hProc = Native.OpenProcess(PROCESS_NEEDED, false, pid);
            if (hProc == IntPtr.Zero)
            {
                error = WinErr("无法注入（可能需要管理员权限）");
                return false;
            }

            IntPtr remoteMem = IntPtr.Zero;
            try
            {
                bool wow64 = false;
                if (Native.IsWow64Process(hProc, out wow64) && wow64)
                {
                    error = "32 位程序暂不支持";
                    return false;
                }

                string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HiderHook64.dll");
                if (!File.Exists(dllPath))
                {
                    string appDataDll = Path.Combine(
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AppTrayManager"),
                        "HiderHook64.dll");
                    if (!File.Exists(appDataDll))
                    {
                        using (Stream res = typeof(HookApi).Assembly.GetManifestResourceStream("HiderHook64.dll"))
                        {
                            if (res != null)
                            {
                                Directory.CreateDirectory(Path.GetDirectoryName(appDataDll));
                                using (FileStream fs = File.Create(appDataDll))
                                    res.CopyTo(fs);
                            }
                        }
                    }
                    if (File.Exists(appDataDll))
                        dllPath = appDataDll;
                }
                if (!File.Exists(dllPath))
                {
                    error = "缺少 HiderHook64.dll";
                    return false;
                }

                byte[] bytes = Encoding.Unicode.GetBytes(dllPath + "\0");
                remoteMem = Native.VirtualAllocEx(hProc, IntPtr.Zero, (uint)bytes.Length, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                if (remoteMem == IntPtr.Zero)
                {
                    error = WinErr("远程内存分配失败");
                    return false;
                }

                uint written;
                if (!Native.WriteProcessMemory(hProc, remoteMem, bytes, (uint)bytes.Length, out written))
                {
                    error = WinErr("写入 DLL 路径失败");
                    return false;
                }

                IntPtr hKernel = Native.GetModuleHandleW("kernel32.dll");
                IntPtr loadLib = Native.GetProcAddress(hKernel, "LoadLibraryW");
                if (loadLib == IntPtr.Zero)
                {
                    error = "找不到 LoadLibraryW";
                    return false;
                }

                uint tid;
                IntPtr hThread = Native.CreateRemoteThread(hProc, IntPtr.Zero, 0, loadLib, remoteMem, 0, out tid);
                if (hThread == IntPtr.Zero)
                {
                    error = WinErr("创建注入线程失败");
                    return false;
                }

                Native.WaitForSingleObject(hThread, 5000);
                uint loadExit;
                Native.GetExitCodeThread(hThread, out loadExit);
                Native.CloseHandle(hThread);

                string dllName = Path.GetFileName(dllPath);
                IntPtr remoteBase = FindRemoteModuleBase(pid, dllName);
                for (int i = 0; remoteBase == IntPtr.Zero && i < 20; i++)
                {
                    Thread.Sleep(100);
                    remoteBase = FindRemoteModuleBase(pid, dllName);
                }

                if (remoteBase == IntPtr.Zero)
                {
                    error = "DLL 注入后未找到模块";
                    return false;
                }

                uint rva = GetExportRva(dllPath, "Install");
                if (rva == 0)
                {
                    error = "DLL 缺少 Install 导出";
                    return false;
                }

                IntPtr remoteInstall = new IntPtr(remoteBase.ToInt64() + rva);
                IntPtr hInstall = Native.CreateRemoteThread(hProc, IntPtr.Zero, 0, remoteInstall, hwnd, 0, out tid);
                if (hInstall == IntPtr.Zero)
                {
                    error = WinErr("创建挂钩线程失败");
                    return false;
                }

                Native.WaitForSingleObject(hInstall, 3000);
                uint exitCode;
                Native.GetExitCodeThread(hInstall, out exitCode);
                Native.CloseHandle(hInstall);

                if (exitCode == 0)
                {
                    error = "挂钩安装失败";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                if (remoteMem != IntPtr.Zero)
                    Native.VirtualFreeEx(hProc, remoteMem, 0, MEM_RELEASE);
                Native.CloseHandle(hProc);
            }
        }

        public static void UnhookWindow(IntPtr hwnd)
        {
            if (hwnd != IntPtr.Zero && Native.IsWindow(hwnd))
                Native.PostMessageW(hwnd, MsgUnhook, IntPtr.Zero, IntPtr.Zero);
        }

        public static void ForceCloseWindow(IntPtr hwnd)
        {
            if (hwnd != IntPtr.Zero && Native.IsWindow(hwnd))
                Native.PostMessageW(hwnd, MsgForceClose, IntPtr.Zero, IntPtr.Zero);
        }

        public static void RestoreWindow(IntPtr hwnd)
        {
            if (hwnd != IntPtr.Zero && Native.IsWindow(hwnd))
            {
                Native.ShowWindowAsync(hwnd, SW_SHOW);
                Native.ShowWindowAsync(hwnd, SW_RESTORE);
                Native.SetForegroundWindow(hwnd);
                Native.SwitchToThisWindow(hwnd, true);
            }
        }
    }

    public class AppRuleCfg
    {
        public string Exe { get; set; }
        public string Path { get; set; }
    }

    public class ConfigData
    {
        public List<AppRuleCfg> Enabled { get; set; }
        public bool AutoStart { get; set; }
        public int HotkeyMods { get; set; }
        public int HotkeyVk { get; set; }
        public string Theme { get; set; }
        public string Lang { get; set; }
    }

    internal class WindowSnap
    {
        public IntPtr Hwnd;
        public uint Pid;
        public string ExeName;
        public string ExePath;
        public string Title;

        public string Key
        {
            get { return (ExeName ?? "").ToLowerInvariant(); }
        }
    }

    internal class TrackedWindow
    {
        public IntPtr Hwnd;
        public uint Pid;
        public string Key;
        public string ExePath;
        public string Title;
        public bool Hidden;
    }

    internal class AppRowItem
    {
        public string Key;
        public bool Enabled;
        public string DisplayName;
        public string ExePath;
        public string WindowTitle;
        public string StatusText;
        public int StatusKind; // 0=disabled, 1=not running, 2=hooked, 3=hidden, 4=error, 5=pending
        public int HiddenCount;
        public bool RunningNow;
    }

    internal static class UiTheme
    {
        public static bool IsDark { get; private set; }
        public static bool IsEn { get; set; }

        public static Color BgApp = Color.FromArgb(245, 247, 250);
        public static Color BgCard = Color.White;
        public static Color BgHeader = Color.White;
        public static Color BgSubtle = Color.FromArgb(248, 250, 252);
        public static Color BgHover = Color.FromArgb(241, 245, 249);
        public static Color BgSelected = Color.FromArgb(238, 242, 255);

        public static Color Border = Color.FromArgb(226, 232, 240);
        public static Color BorderStrong = Color.FromArgb(203, 213, 225);

        public static Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static Color TextSecondary = Color.FromArgb(71, 85, 105);
        public static Color TextMuted = Color.FromArgb(148, 163, 184);

        public static Color Accent = Color.FromArgb(79, 70, 229);
        public static Color AccentHover = Color.FromArgb(67, 56, 202);
        public static Color AccentSoft = Color.FromArgb(238, 242, 255);

        public static Color SuccessBg = Color.FromArgb(220, 252, 231);
        public static Color SuccessFg = Color.FromArgb(21, 128, 61);

        public static Color HiddenBg = Color.FromArgb(243, 232, 255);
        public static Color HiddenFg = Color.FromArgb(126, 34, 206);

        public static Color WarnBg = Color.FromArgb(254, 243, 199);
        public static Color WarnFg = Color.FromArgb(180, 83, 9);

        public static Color DangerBg = Color.FromArgb(254, 226, 226);
        public static Color DangerFg = Color.FromArgb(185, 28, 28);
        public static Color DangerBorder = Color.FromArgb(252, 165, 165);

        public static string T(string zh, string en)
        {
            return IsEn ? en : zh;
        }

        public static bool DetectSystemDark()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (rk != null)
                    {
                        object v = rk.GetValue("AppsUseLightTheme");
                        if (v != null && Convert.ToInt32(v) == 0) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static void SetTheme(bool dark)
        {
            IsDark = dark;
            if (dark)
            {
                BgApp = Color.FromArgb(15, 23, 42);
                BgCard = Color.FromArgb(30, 41, 59);
                BgHeader = Color.FromArgb(30, 41, 59);
                BgSubtle = Color.FromArgb(38, 51, 71);
                BgHover = Color.FromArgb(51, 65, 85);
                BgSelected = Color.FromArgb(49, 46, 129);
                Border = Color.FromArgb(51, 65, 85);
                BorderStrong = Color.FromArgb(71, 85, 105);
                TextPrimary = Color.FromArgb(248, 250, 252);
                TextSecondary = Color.FromArgb(203, 213, 225);
                TextMuted = Color.FromArgb(148, 163, 184);
                Accent = Color.FromArgb(99, 102, 241);
                AccentHover = Color.FromArgb(79, 70, 229);
                AccentSoft = Color.FromArgb(49, 46, 129);
                SuccessBg = Color.FromArgb(20, 83, 45);
                SuccessFg = Color.FromArgb(134, 239, 172);
                HiddenBg = Color.FromArgb(88, 28, 135);
                HiddenFg = Color.FromArgb(216, 180, 254);
                WarnBg = Color.FromArgb(120, 53, 15);
                WarnFg = Color.FromArgb(253, 224, 71);
                DangerBg = Color.FromArgb(127, 29, 29);
                DangerFg = Color.FromArgb(252, 165, 165);
                DangerBorder = Color.FromArgb(185, 28, 28);
            }
            else
            {
                BgApp = Color.FromArgb(245, 247, 250);
                BgCard = Color.White;
                BgHeader = Color.White;
                BgSubtle = Color.FromArgb(248, 250, 252);
                BgHover = Color.FromArgb(241, 245, 249);
                BgSelected = Color.FromArgb(238, 242, 255);
                Border = Color.FromArgb(226, 232, 240);
                BorderStrong = Color.FromArgb(203, 213, 225);
                TextPrimary = Color.FromArgb(15, 23, 42);
                TextSecondary = Color.FromArgb(71, 85, 105);
                TextMuted = Color.FromArgb(148, 163, 184);
                Accent = Color.FromArgb(79, 70, 229);
                AccentHover = Color.FromArgb(67, 56, 202);
                AccentSoft = Color.FromArgb(238, 242, 255);
                SuccessBg = Color.FromArgb(220, 252, 231);
                SuccessFg = Color.FromArgb(21, 128, 61);
                HiddenBg = Color.FromArgb(243, 232, 255);
                HiddenFg = Color.FromArgb(126, 34, 206);
                WarnBg = Color.FromArgb(254, 243, 199);
                WarnFg = Color.FromArgb(180, 83, 9);
                DangerBg = Color.FromArgb(254, 226, 226);
                DangerFg = Color.FromArgb(185, 28, 28);
                DangerBorder = Color.FromArgb(252, 165, 165);
            }
        }

        public static void ApplyWindowFrame(IntPtr hwnd)
        {
            try
            {
                int pref = 2; // DWMWCP_ROUND
                Native.DwmSetWindowAttribute(hwnd, 33, ref pref, sizeof(int));
                int dark = IsDark ? 1 : 0;
                Native.DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
            }
            catch { }
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            if (d > bounds.Width) d = bounds.Width;
            if (d > bounds.Height) d = bounds.Height;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    internal class ModernButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private int _radius = 7;

        public bool IsPrimary { get; set; }
        public bool IsDanger { get; set; }
        public bool IsPill { get; set; }
        public bool IsActiveFilter { get; set; }

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 9.25f, FontStyle.Regular);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color parentBg = (Parent != null) ? Parent.BackColor : UiTheme.BgApp;
            g.Clear(parentBg);

            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            int radius = IsPill ? (rect.Height / 2) : _radius;

            Color bg;
            Color fg;
            Color border = Color.Transparent;

            if (!Enabled)
            {
                bg = UiTheme.BgSubtle;
                fg = UiTheme.TextMuted;
                border = UiTheme.Border;
            }
            else if (IsPrimary)
            {
                bg = _pressed ? UiTheme.AccentHover : (_hover ? UiTheme.AccentHover : UiTheme.Accent);
                fg = Color.White;
            }
            else if (IsActiveFilter)
            {
                bg = UiTheme.AccentSoft;
                fg = UiTheme.IsDark ? Color.White : UiTheme.Accent;
                border = UiTheme.IsDark ? UiTheme.Accent : Color.FromArgb(199, 210, 254);
            }
            else if (IsDanger)
            {
                bg = _pressed ? UiTheme.DangerBg : (_hover ? UiTheme.DangerBg : UiTheme.BgCard);
                fg = UiTheme.DangerFg;
                border = _hover ? UiTheme.DangerBorder : UiTheme.Border;
            }
            else
            {
                bg = _pressed ? UiTheme.Border : (_hover ? UiTheme.BgHover : UiTheme.BgCard);
                fg = UiTheme.TextPrimary;
                border = UiTheme.BorderStrong;
            }

            using (GraphicsPath path = UiTheme.RoundedRect(rect, radius))
            using (SolidBrush br = new SolidBrush(bg))
            {
                g.FillPath(br, path);
                if (border != Color.Transparent)
                {
                    using (Pen pen = new Pen(border, 1f))
                        g.DrawPath(pen, path);
                }
            }

            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, Text, Font, rect, fg, flags);
        }
    }

    internal class ModernMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return UiTheme.AccentSoft; } }
        public override Color MenuItemSelectedGradientBegin { get { return UiTheme.AccentSoft; } }
        public override Color MenuItemSelectedGradientEnd { get { return UiTheme.AccentSoft; } }
        public override Color MenuItemBorder { get { return UiTheme.BorderStrong; } }
        public override Color MenuBorder { get { return UiTheme.BorderStrong; } }
        public override Color ToolStripDropDownBackground { get { return UiTheme.BgCard; } }
        public override Color ImageMarginGradientBegin { get { return UiTheme.BgCard; } }
        public override Color ImageMarginGradientMiddle { get { return UiTheme.BgCard; } }
        public override Color ImageMarginGradientEnd { get { return UiTheme.BgCard; } }
        public override Color SeparatorDark { get { return UiTheme.Border; } }
        public override Color SeparatorLight { get { return UiTheme.BgCard; } }
    }

    internal class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        public ModernMenuRenderer() : base(new ModernMenuColorTable())
        {
            RoundedEdges = true;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item != null && !e.Item.Enabled)
                e.TextColor = UiTheme.TextMuted;
            else if (e.Item != null && e.Item.Selected)
                e.TextColor = UiTheme.Accent;
            else
                e.TextColor = UiTheme.TextPrimary;
            base.OnRenderItemText(e);
        }
    }

    internal class HotkeyForm : Form
    {
        public int Mods { get; private set; }
        public int Vk { get; private set; }
        private Label _hint;
        private Label _previewBadge;

        public HotkeyForm(int curMods, int curVk)
        {
            Mods = curMods;
            Vk = curVk;

            Text = UiTheme.T("设置快捷键", "Set Hotkey");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 220);
            BackColor = UiTheme.BgApp;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            KeyPreview = true;

            DoubleBufferedPanel card = new DoubleBufferedPanel();
            card.BackColor = UiTheme.BgCard;
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(22, 20, 22, 18);
            card.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(UiTheme.Border))
                    e.Graphics.DrawLine(p, 0, card.Height - 58, card.Width, card.Height - 58);
            };

            Label title = new Label();
            title.Text = UiTheme.T("请直接按下想要的组合键", "Press your desired key combination");
            title.Font = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Bold);
            title.ForeColor = UiTheme.TextPrimary;
            title.Location = new Point(22, 18);
            title.AutoSize = true;

            Label sub = new Label();
            sub.Text = UiTheme.T("需包含 Ctrl / Alt / Shift / Win 之一，或直接使用 F1–F12", "Include Ctrl / Alt / Shift / Win, or use F1–F12");
            sub.Font = new Font("Microsoft YaHei UI", 9f);
            sub.ForeColor = UiTheme.TextSecondary;
            sub.Location = new Point(22, 46);
            sub.AutoSize = true;

            _previewBadge = new Label();
            _previewBadge.Text = ManagerForm.HotkeyToStringPublic(curMods, curVk);
            _previewBadge.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            _previewBadge.ForeColor = UiTheme.IsDark ? Color.White : UiTheme.Accent;
            _previewBadge.BackColor = UiTheme.AccentSoft;
            _previewBadge.TextAlign = ContentAlignment.MiddleCenter;
            _previewBadge.Location = new Point(22, 78);
            _previewBadge.Size = new Size(376, 44);

            _hint = new Label();
            _hint.Text = UiTheme.T("等待按键输入…（按 Esc 取消）", "Waiting for key input… (Esc to cancel)");
            _hint.Font = new Font("Microsoft YaHei UI", 8.75f);
            _hint.ForeColor = UiTheme.TextMuted;
            _hint.Location = new Point(22, 130);
            _hint.Size = new Size(376, 24);

            ModernButton btnCancel = new ModernButton();
            btnCancel.Text = UiTheme.T("取消", "Cancel");
            btnCancel.Size = new Size(88, 32);
            btnCancel.Location = new Point(310, 174);
            btnCancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };

            card.Controls.Add(title);
            card.Controls.Add(sub);
            card.Controls.Add(_previewBadge);
            card.Controls.Add(_hint);
            card.Controls.Add(btnCancel);
            Controls.Add(card);

            KeyDown += OnKeyDownCapture;
            Load += delegate { UiTheme.ApplyWindowFrame(Handle); };
        }

        private void OnKeyDownCapture(object sender, KeyEventArgs e)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;

            if (e.KeyCode == Keys.Escape && !e.Control && !e.Alt && !e.Shift)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu ||
                e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin ||
                e.KeyCode == Keys.LControlKey || e.KeyCode == Keys.RControlKey ||
                e.KeyCode == Keys.LShiftKey || e.KeyCode == Keys.RShiftKey ||
                e.KeyCode == Keys.LMenu || e.KeyCode == Keys.RMenu)
            {
                return;
            }

            int mods = 0;
            if (e.Alt) mods |= 1;
            if (e.Control) mods |= 2;
            if (e.Shift) mods |= 4;
            if (ManagerForm.IsKeyDownPublic(0x5B) || ManagerForm.IsKeyDownPublic(0x5C)) mods |= 8;

            int vk = (int)e.KeyCode;
            bool isFn = vk >= 0x70 && vk <= 0x7B;
            if (mods == 0 && !isFn)
            {
                _hint.Text = "请至少按住 Ctrl / Alt / Shift / Win 之一（或直接用 F1–F12）";
                _hint.ForeColor = UiTheme.DangerFg;
                return;
            }

            if (mods == 1 && vk == (int)Keys.F4)
            {
                _hint.Text = "Alt + F4 保留给「真正退出应用」，请换一个组合";
                _hint.ForeColor = UiTheme.DangerFg;
                return;
            }

            Mods = mods;
            Vk = vk;
            _previewBadge.Text = ManagerForm.HotkeyToStringPublic(mods, vk);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class ManagerForm : Form
    {
        private const int WH_MOUSE_LL = 14;
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID = 16724;
        private const int HTMINBUTTON = 8;
        private const int HTCLOSE = 20;
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "AppTrayManager";

        private static readonly Dictionary<string, string[]> NativeTrayAliases = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "weixin.exe", new[] { "微信", "weixin", "wechat" } },
            { "wechat.exe", new[] { "微信", "weixin", "wechat" } },
            { "qq.exe", new[] { "qq" } },
            { "tim.exe", new[] { "tim" } },
            { "doubao.exe", new[] { "豆包", "doubao" } },
            { "hermes.exe", new[] { "hermes" } },
            { "telegram.exe", new[] { "telegram" } },
            { "steam.exe", new[] { "steam" } },
            { "cloudmusic.exe", new[] { "网易云音乐", "cloudmusic" } },
            { "quark.exe", new[] { "夸克", "quark" } },
            { "kdeconnectd.exe", new[] { "kde connect", "kdeconnect" } }
        };

        private static readonly HashSet<string> SkipClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "#32770", "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd",
            "Windows.UI.Core.CoreWindow", "ApplicationFrameWindow", "IME", "MSCTFIME UI", "GDI+ Hook Window Class"
        };

        private static readonly HashSet<string> SkipExe = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "explorer.exe", "textinputhost.exe", "searchhost.exe", "startmenuexperiencehost.exe",
            "shellexperiencehost.exe", "lockapp.exe", "applicationframehost.exe"
        };

        private readonly string _exePath;
        private readonly string _exeName;
        private readonly string _configPath;
        private readonly bool _startHidden;
        private readonly Mutex _mutex;

        private ConfigData _cfg;
        private readonly Dictionary<string, AppRuleCfg> _rules = new Dictionary<string, AppRuleCfg>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<IntPtr, TrackedWindow> _tracked = new Dictionary<IntPtr, TrackedWindow>();
        private readonly Dictionary<IntPtr, DateTime> _failUntil = new Dictionary<IntPtr, DateTime>();
        private readonly Dictionary<string, string> _lastError = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private List<WindowSnap> _snaps = new List<WindowSnap>();
        private readonly List<AppRowItem> _allItems = new List<AppRowItem>();
        private readonly List<AppRowItem> _viewItems = new List<AppRowItem>();
        private readonly Dictionary<string, Bitmap> _iconCache = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

        private TableLayoutPanel _rootPanel;
        private DoubleBufferedPanel _headerPanel;
        private DoubleBufferedPanel _toolbarPanel;
        private DoubleBufferedPanel _searchWrap;
        private DoubleBufferedPanel _gridWrap;
        private DoubleBufferedPanel _gridCard;
        private DoubleBufferedPanel _settingsWrap;
        private DoubleBufferedPanel _settingsCard;
        private DoubleBufferedPanel _footerPanel;
        private Label _lblTitle;
        private Label _lblTag;
        private Label _lblSub;
        private Label _lblHkTitle;
        private Label _searchIcon;
        private ModernButton _btnTheme;
        private ModernButton _btnLang;
        private ModernButton _btnSetHk;
        private ModernButton _btnClearHk;
        private ModernButton _btnAdd;
        private ModernButton _btnRefresh;
        private ModernButton _btnExit;

        private DataGridView _grid;
        private Label _statsBadge;
        private Label _hiddenBadge;
        private Label _hotkeyLabel;
        private CheckBox _autoStartChk;
        private TextBox _searchBox;
        private ModernButton _btnClearSearch;
        private ModernButton _btnFilterAll;
        private ModernButton _btnFilterEnabled;
        private ModernButton _btnFilterRunning;
        private ModernButton _btnFilterHidden;
        private ModernButton _btnRestoreAll;
        private int _filterMode = 0; // 0=All, 1=Enabled, 2=Running, 3=Hidden
        private int _hoverRow = -1;

        private NotifyIcon _tray;
        private ContextMenuStrip _trayMenu;
        private readonly Dictionary<string, NotifyIcon> _appTrays = new Dictionary<string, NotifyIcon>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, bool> _nativeTrayCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        private System.Windows.Forms.Timer _timer;
        private Icon _icon;

        private IntPtr _mouseHook;
        private Native.LowLevelMouseProc _mouseProcRef;
        private IntPtr _keyboardHook;
        private Native.LowLevelMouseProc _kbProcRef;
        private bool _hotkeyRegistered;
        private double _uiScale = 1.0;
        private bool _swallowUp;
        private uint _swallowTick;
        private bool _exiting;
        private bool _loadingSettings;
        private bool _shownTrayTip;

        public ManagerForm(Mutex mutex, bool startHidden)
        {
            _mutex = mutex;
            _startHidden = startHidden;
            _exePath = Application.ExecutablePath;
            _exeName = Path.GetFileName(_exePath).ToLowerInvariant();

            string appDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AppTrayManager");
            Directory.CreateDirectory(appDir);
            _configPath = Path.Combine(appDir, "config.json");

            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    _uiScale = Math.Max(1.0, g.DpiX / 96.0);
                }
            }
            catch { _uiScale = 1.0; }

            LoadConfig();
            BuildUi();
            SetupTray();
            SetupMouseHook();
            SetupKeyboardHook();
            ApplyHotkey();

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000;
            _timer.Tick += delegate { ProcessTick(); };
            _timer.Start();

            FormClosing += OnFormClosing;
            ProcessTick();
            RefreshAppList();

            if (_startHidden)
            {
                WindowState = FormWindowState.Minimized;
                ShowInTaskbar = false;
                Opacity = 0;
                Shown += delegate
                {
                    Hide();
                    Opacity = 1;
                };
            }
        }

        private int S(int px)
        {
            return (int)Math.Round(px * _uiScale);
        }

        private void LoadConfig()
        {
            _cfg = new ConfigData { Enabled = new List<AppRuleCfg>() };
            try
            {
                if (File.Exists(_configPath))
                {
                    string json = File.ReadAllText(_configPath, Encoding.UTF8);
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    ConfigData loaded = ser.Deserialize<ConfigData>(json);
                    if (loaded != null) _cfg = loaded;
                }
            }
            catch { }

            if (_cfg.Enabled == null) _cfg.Enabled = new List<AppRuleCfg>();
            _rules.Clear();
            foreach (AppRuleCfg item in _cfg.Enabled)
            {
                if (item == null || string.IsNullOrEmpty(item.Exe)) continue;
                string key = item.Exe.Trim().ToLowerInvariant();
                if (!key.EndsWith(".exe")) key += ".exe";
                if (key == _exeName) continue;
                _rules[key] = new AppRuleCfg { Exe = key, Path = item.Path ?? "" };
            }

            if (IsAutoStartOn())
                _cfg.AutoStart = true;

            bool dark = string.Equals(_cfg.Theme, "dark", StringComparison.OrdinalIgnoreCase) ||
                        (string.IsNullOrEmpty(_cfg.Theme) || string.Equals(_cfg.Theme, "auto", StringComparison.OrdinalIgnoreCase)) && UiTheme.DetectSystemDark();
            UiTheme.SetTheme(dark);
            UiTheme.IsEn = string.Equals(_cfg.Lang, "en", StringComparison.OrdinalIgnoreCase);
        }

        private void SaveConfig()
        {
            try
            {
                _cfg.Enabled = _rules.Values.OrderBy(r => r.Exe).ToList();
                JavaScriptSerializer ser = new JavaScriptSerializer();
                File.WriteAllText(_configPath, ser.Serialize(_cfg), Encoding.UTF8);
            }
            catch { }
        }

        private bool IsAutoStartOn()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (rk == null) return false;
                    object val = rk.GetValue(RunValueName);
                    return val != null && !string.IsNullOrEmpty(val.ToString());
                }
            }
            catch { return false; }
        }

        private void ApplyAutoStart(bool on)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (rk == null) return;
                    if (on)
                        rk.SetValue(RunValueName, "\"" + _exePath + "\" --minimized");
                    else
                        rk.DeleteValue(RunValueName, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("设置开机自启失败：" + ex.Message, "应用后台运行管理器", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Icon MakeIcon()
        {
            using (Bitmap bmp = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Rectangle bgRect = new Rectangle(4, 4, 56, 56);
                using (GraphicsPath bgPath = UiTheme.RoundedRect(bgRect, 14))
                using (LinearGradientBrush br = new LinearGradientBrush(bgRect, Color.FromArgb(99, 102, 241), Color.FromArgb(67, 56, 202), 45f))
                {
                    g.FillPath(br, bgPath);
                }

                using (Pen p = new Pen(Color.FromArgb(245, 247, 255), 3.6f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    p.LineJoin = LineJoin.Round;
                    // Outer window frame
                    using (GraphicsPath win = UiTheme.RoundedRect(new Rectangle(15, 16, 34, 24), 5))
                        g.DrawPath(p, win);
                    // Tray dock bar at bottom
                    g.DrawLine(p, 17, 48, 47, 48);
                    // Down arrow into tray
                    g.DrawLine(p, 32, 24, 32, 41);
                    g.DrawLine(p, 26, 35, 32, 41);
                    g.DrawLine(p, 38, 35, 32, 41);
                }

                IntPtr hIcon = bmp.GetHicon();
                return (Icon)Icon.FromHandle(hIcon).Clone();
            }
        }

        private void BuildUi()
        {
            Text = UiTheme.T("托盘驻留 · TrayKeep", "TrayKeep");
            Font = new Font("Microsoft YaHei UI", 9.5f);
            ClientSize = new Size(S(900), S(600));
            MinimumSize = new Size(S(760), S(500));
            BackColor = UiTheme.BgApp;
            StartPosition = FormStartPosition.Manual;
            _icon = MakeIcon();
            Icon = _icon;

            _rootPanel = new TableLayoutPanel();
            _rootPanel.Dock = DockStyle.Fill;
            _rootPanel.ColumnCount = 1;
            _rootPanel.RowCount = 5;
            _rootPanel.BackColor = UiTheme.BgApp;
            _rootPanel.Padding = new Padding(0);
            _rootPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            _rootPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 0: Header
            _rootPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 1: Search & Filter toolbar
            _rootPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // 2: Grid card
            _rootPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 3: Settings card
            _rootPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 4: Footer bar

            // === 0. HEADER ===
            _headerPanel = new DoubleBufferedPanel();
            _headerPanel.Dock = DockStyle.Top;
            _headerPanel.BackColor = UiTheme.BgHeader;
            _headerPanel.Padding = new Padding(S(20), S(16), S(20), S(14));
            _headerPanel.Height = S(82);
            _headerPanel.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                    e.Graphics.DrawLine(pen, 0, _headerPanel.Height - 1, _headerPanel.Width, _headerPanel.Height - 1);
            };

            PictureBox logoBox = new PictureBox();
            logoBox.Size = new Size(S(40), S(40));
            logoBox.Location = new Point(S(20), S(20));
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.Image = _icon.ToBitmap();

            _lblTitle = new Label();
            _lblTitle.Font = new Font("Microsoft YaHei UI", 13.5f, FontStyle.Bold);
            _lblTitle.Location = new Point(S(70), S(16));
            _lblTitle.AutoSize = true;

            _lblTag = new Label();
            _lblTag.Font = new Font("Microsoft YaHei UI", 8.25f, FontStyle.Bold);
            _lblTag.Padding = new Padding(S(6), S(2), S(6), S(2));
            _lblTag.Location = new Point(S(254), S(20));
            _lblTag.AutoSize = true;

            _lblSub = new Label();
            _lblSub.Font = new Font("Microsoft YaHei UI", 8.75f);
            _lblSub.Location = new Point(S(70), S(46));
            _lblSub.AutoSize = true;

            _btnLang = new ModernButton();
            _btnLang.Size = new Size(S(52), S(26));
            _btnLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnLang.Click += delegate { ToggleLang(); };

            _btnTheme = new ModernButton();
            _btnTheme.Size = new Size(S(90), S(26));
            _btnTheme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnTheme.Click += delegate { ToggleTheme(); };

            _statsBadge = new Label();
            _statsBadge.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            _statsBadge.Padding = new Padding(S(10), S(4), S(10), S(4));
            _statsBadge.AutoSize = true;
            _statsBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            _hiddenBadge = new Label();
            _hiddenBadge.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            _hiddenBadge.Padding = new Padding(S(10), S(4), S(10), S(4));
            _hiddenBadge.AutoSize = true;
            _hiddenBadge.Visible = false;
            _hiddenBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            _headerPanel.Controls.Add(logoBox);
            _headerPanel.Controls.Add(_lblTitle);
            _headerPanel.Controls.Add(_lblTag);
            _headerPanel.Controls.Add(_lblSub);
            _headerPanel.Controls.Add(_btnLang);
            _headerPanel.Controls.Add(_btnTheme);
            _headerPanel.Controls.Add(_statsBadge);
            _headerPanel.Controls.Add(_hiddenBadge);
            _headerPanel.Resize += delegate { LayoutHeader(); };
            _rootPanel.Controls.Add(_headerPanel, 0, 0);

            // === 1. SEARCH & FILTER TOOLBAR ===
            _toolbarPanel = new DoubleBufferedPanel();
            _toolbarPanel.Dock = DockStyle.Top;
            _toolbarPanel.BackColor = UiTheme.BgApp;
            _toolbarPanel.Height = S(50);
            _toolbarPanel.Padding = new Padding(S(18), S(10), S(18), S(4));

            _searchWrap = new DoubleBufferedPanel();
            _searchWrap.BackColor = UiTheme.BgCard;
            _searchWrap.Size = new Size(S(260), S(32));
            _searchWrap.Location = new Point(S(18), S(10));
            _searchWrap.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, _searchWrap.Width - 1, _searchWrap.Height - 1);
                using (GraphicsPath path = UiTheme.RoundedRect(r, 7))
                using (Pen pen = new Pen(UiTheme.BorderStrong))
                    e.Graphics.DrawPath(pen, path);
            };

            _searchIcon = new Label();
            _searchIcon.Text = "🔍";
            _searchIcon.Font = new Font("Segoe UI Emoji", 9f);
            _searchIcon.ForeColor = UiTheme.TextMuted;
            _searchIcon.Location = new Point(S(8), S(7));
            _searchIcon.AutoSize = true;

            _searchBox = new TextBox();
            _searchBox.BorderStyle = BorderStyle.None;
            _searchBox.Font = new Font("Microsoft YaHei UI", 9.25f);
            _searchBox.ForeColor = UiTheme.TextMuted;
            _searchBox.BackColor = UiTheme.BgCard;
            _searchBox.Location = new Point(S(30), S(7));
            _searchBox.Width = S(200);
            _searchBox.Text = UiTheme.T("搜索应用或窗口…", "Search apps or windows…");
            _searchBox.GotFocus += delegate
            {
                if (_searchBox.ForeColor == UiTheme.TextMuted)
                {
                    _searchBox.Text = "";
                    _searchBox.ForeColor = UiTheme.TextPrimary;
                }
            };
            _searchBox.LostFocus += delegate
            {
                if (string.IsNullOrEmpty(_searchBox.Text))
                {
                    _searchBox.ForeColor = UiTheme.TextMuted;
                    _searchBox.Text = UiTheme.T("搜索应用或窗口…", "Search apps or windows…");
                }
            };
            _searchBox.TextChanged += delegate
            {
                bool hasQuery = _searchBox.ForeColor != UiTheme.TextMuted && !string.IsNullOrEmpty(_searchBox.Text);
                _btnClearSearch.Visible = hasQuery;
                ApplyFilterAndBind();
            };

            _btnClearSearch = new ModernButton();
            _btnClearSearch.Text = "×";
            _btnClearSearch.Size = new Size(S(22), S(22));
            _btnClearSearch.Location = new Point(S(232), S(5));
            _btnClearSearch.Visible = false;
            _btnClearSearch.Click += delegate
            {
                _searchBox.ForeColor = UiTheme.TextPrimary;
                _searchBox.Text = "";
                _searchBox.Focus();
            };

            _searchWrap.Controls.Add(_searchIcon);
            _searchWrap.Controls.Add(_searchBox);
            _searchWrap.Controls.Add(_btnClearSearch);

            _btnFilterAll = MakeFilterPill(UiTheme.T("全部", "All"), 0);
            _btnFilterEnabled = MakeFilterPill(UiTheme.T("已启用", "Enabled"), 1);
            _btnFilterRunning = MakeFilterPill(UiTheme.T("运行中", "Running"), 2);
            _btnFilterHidden = MakeFilterPill(UiTheme.T("已隐藏", "Hidden"), 3);

            int fx = S(292);
            foreach (ModernButton fb in new[] { _btnFilterAll, _btnFilterEnabled, _btnFilterRunning, _btnFilterHidden })
            {
                fb.Location = new Point(fx, S(11));
                _toolbarPanel.Controls.Add(fb);
                fx += fb.Width + S(8);
            }
            _toolbarPanel.Controls.Add(_searchWrap);
            _rootPanel.Controls.Add(_toolbarPanel, 0, 1);

            // === 2. GRID CARD ===
            _gridWrap = new DoubleBufferedPanel();
            _gridWrap.Dock = DockStyle.Fill;
            _gridWrap.BackColor = UiTheme.BgApp;
            _gridWrap.Padding = new Padding(S(18), S(6), S(18), S(8));

            _gridCard = new DoubleBufferedPanel();
            _gridCard.Dock = DockStyle.Fill;
            _gridCard.BackColor = UiTheme.BgCard;
            _gridCard.Padding = new Padding(1);
            _gridCard.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, _gridCard.Width - 1, _gridCard.Height - 1);
            };

            _grid = new DataGridView();
            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = UiTheme.BgCard;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.GridColor = UiTheme.Border;
            _grid.RowHeadersVisible = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.AllowUserToResizeColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.ReadOnly = true;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = S(38);
            _grid.RowTemplate.Height = S(48);
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.ShowCellToolTips = true;

            try
            {
                typeof(DataGridView).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, _grid, new object[] { true });
            }
            catch { }

            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei UI", 8.75f, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);
            _grid.DefaultCellStyle.Font = new Font("Microsoft YaHei UI", 9.25f);
            _grid.DefaultCellStyle.Padding = new Padding(S(8), 0, S(8), 0);

            DataGridViewTextBoxColumn colEnable = new DataGridViewTextBoxColumn();
            colEnable.Name = "colEnable";
            colEnable.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEnable.Width = S(84);

            DataGridViewTextBoxColumn colApp = new DataGridViewTextBoxColumn();
            colApp.Name = "colApp";
            colApp.FillWeight = 28;

            DataGridViewTextBoxColumn colWin = new DataGridViewTextBoxColumn();
            colWin.Name = "colWin";
            colWin.FillWeight = 36;

            DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn();
            colStatus.Name = "colStatus";
            colStatus.FillWeight = 36;

            _grid.Columns.AddRange(new DataGridViewColumn[] { colEnable, colApp, colWin, colStatus });

            _grid.CellPainting += OnGridCellPainting;
            _grid.CellClick += OnGridCellClick;
            _grid.CellDoubleClick += OnGridCellDoubleClick;
            _grid.CellMouseEnter += delegate(object s, DataGridViewCellEventArgs e)
            {
                _hoverRow = e.RowIndex;
                _grid.Cursor = (e.RowIndex >= 0 && e.ColumnIndex == 0) ? Cursors.Hand : Cursors.Default;
            };
            _grid.MouseLeave += delegate { _hoverRow = -1; _grid.Cursor = Cursors.Default; };
            _grid.MouseDown += OnGridMouseDown;

            _gridCard.Controls.Add(_grid);
            _gridWrap.Controls.Add(_gridCard);
            _rootPanel.Controls.Add(_gridWrap, 0, 2);

            // === 3. SETTINGS CARD ===
            _settingsWrap = new DoubleBufferedPanel();
            _settingsWrap.Dock = DockStyle.Top;
            _settingsWrap.BackColor = UiTheme.BgApp;
            _settingsWrap.Padding = new Padding(S(18), S(2), S(18), S(8));
            _settingsWrap.Height = S(62);

            _settingsCard = new DoubleBufferedPanel();
            _settingsCard.Dock = DockStyle.Fill;
            _settingsCard.BackColor = UiTheme.BgCard;
            _settingsCard.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, _settingsCard.Width - 1, _settingsCard.Height - 1);
            };

            _lblHkTitle = new Label();
            _lblHkTitle.Font = new Font("Microsoft YaHei UI", 9f);
            _lblHkTitle.Location = new Point(S(14), S(17));
            _lblHkTitle.AutoSize = true;

            _hotkeyLabel = new Label();
            _hotkeyLabel.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            _hotkeyLabel.Padding = new Padding(S(8), S(3), S(8), S(3));
            _hotkeyLabel.Location = new Point(S(190), S(14));
            _hotkeyLabel.AutoSize = true;

            _btnSetHk = new ModernButton();
            _btnSetHk.Size = new Size(S(68), S(28));
            _btnSetHk.Location = new Point(S(310), S(12));
            _btnSetHk.Click += delegate { EditHotkey(); };

            _btnClearHk = new ModernButton();
            _btnClearHk.Size = new Size(S(58), S(28));
            _btnClearHk.Location = new Point(S(386), S(12));
            _btnClearHk.Click += delegate { ClearHotkey(); };

            _autoStartChk = new CheckBox();
            _autoStartChk.Font = new Font("Microsoft YaHei UI", 9f);
            _autoStartChk.AutoSize = true;
            _autoStartChk.Cursor = Cursors.Hand;
            _autoStartChk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _loadingSettings = true;
            _autoStartChk.Checked = _cfg.AutoStart;
            _loadingSettings = false;
            _autoStartChk.CheckedChanged += delegate
            {
                if (_loadingSettings) return;
                _cfg.AutoStart = _autoStartChk.Checked;
                ApplyAutoStart(_cfg.AutoStart);
                SaveConfig();
            };

            _settingsCard.Controls.Add(_lblHkTitle);
            _settingsCard.Controls.Add(_hotkeyLabel);
            _settingsCard.Controls.Add(_btnSetHk);
            _settingsCard.Controls.Add(_btnClearHk);
            _settingsCard.Controls.Add(_autoStartChk);
            Action layoutSettings = delegate
            {
                _hotkeyLabel.Location = new Point(_lblHkTitle.Right + S(8), S(14));
                _btnSetHk.Location = new Point(_hotkeyLabel.Right + S(10), S(12));
                _btnClearHk.Location = new Point(_btnSetHk.Right + S(6), S(12));
                _autoStartChk.Location = new Point(_settingsCard.Width - _autoStartChk.Width - S(16), S(16));
            };
            _settingsCard.Resize += delegate { layoutSettings(); };
            _hotkeyLabel.SizeChanged += delegate { layoutSettings(); };
            _lblHkTitle.SizeChanged += delegate { layoutSettings(); };

            _settingsWrap.Controls.Add(_settingsCard);
            _rootPanel.Controls.Add(_settingsWrap, 0, 3);

            // === 4. FOOTER ACTION BAR ===
            _footerPanel = new DoubleBufferedPanel();
            _footerPanel.Dock = DockStyle.Bottom;
            _footerPanel.BackColor = UiTheme.BgCard;
            _footerPanel.Height = S(60);
            _footerPanel.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiTheme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
            };

            _btnAdd = new ModernButton();
            _btnAdd.IsPrimary = true;
            _btnAdd.Size = new Size(S(116), S(34));
            _btnAdd.Location = new Point(S(18), S(13));
            _btnAdd.Click += delegate { AddProgram(); };

            _btnRefresh = new ModernButton();
            _btnRefresh.Size = new Size(S(96), S(34));
            _btnRefresh.Location = new Point(S(144), S(13));
            _btnRefresh.Click += delegate { ProcessTick(); RefreshAppList(); };

            _btnRestoreAll = new ModernButton();
            _btnRestoreAll.Size = new Size(S(110), S(34));
            _btnRestoreAll.Location = new Point(S(250), S(13));
            _btnRestoreAll.Enabled = false;
            _btnRestoreAll.Click += delegate { RestoreAllHidden(); };

            _btnExit = new ModernButton();
            _btnExit.IsDanger = true;
            _btnExit.Size = new Size(S(108), S(34));
            _btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnExit.Click += delegate { ExitManager(); };

            _footerPanel.Controls.Add(_btnAdd);
            _footerPanel.Controls.Add(_btnRefresh);
            _footerPanel.Controls.Add(_btnRestoreAll);
            _footerPanel.Controls.Add(_btnExit);
            _footerPanel.Resize += delegate
            {
                _btnExit.Location = new Point(_footerPanel.Width - _btnExit.Width - S(18), S(13));
            };

            _rootPanel.Controls.Add(_footerPanel, 0, 4);
            Controls.Add(_rootPanel);

            ApplyThemeAndLang();
        }

        private void LayoutHeader()
        {
            if (_headerPanel == null) return;
            _lblTag.Left = _lblTitle.Right + S(10);
            int rightX = _headerPanel.Width - S(20);
            _btnLang.Location = new Point(rightX - _btnLang.Width, S(17));
            rightX = _btnLang.Left - S(6);
            _btnTheme.Location = new Point(rightX - _btnTheme.Width, S(17));
            rightX = _btnTheme.Left - S(8);
            if (_hiddenBadge.Visible)
            {
                _hiddenBadge.Location = new Point(rightX - _hiddenBadge.Width, S(18));
                rightX = _hiddenBadge.Left - S(8);
            }
            _statsBadge.Location = new Point(rightX - _statsBadge.Width, S(18));
        }

        private void ToggleTheme()
        {
            string cur = (_cfg.Theme ?? "auto").ToLowerInvariant();
            if (cur != "auto" && cur != "light" && cur != "dark") cur = "auto";
            string next = cur == "auto" ? "light" : (cur == "light" ? "dark" : "auto");
            _cfg.Theme = next;
            bool dark = next == "dark" || (next == "auto" && UiTheme.DetectSystemDark());
            UiTheme.SetTheme(dark);
            SaveConfig();
            ApplyThemeAndLang();
        }

        private void ToggleLang()
        {
            UiTheme.IsEn = !UiTheme.IsEn;
            _cfg.Lang = UiTheme.IsEn ? "en" : "zh";
            SaveConfig();
            ApplyThemeAndLang();
            RefreshAppList();
        }

        private void ApplyThemeAndLang()
        {
            Text = UiTheme.T("托盘驻留 · TrayKeep", "TrayKeep");
            BackColor = UiTheme.BgApp;
            if (_rootPanel != null) _rootPanel.BackColor = UiTheme.BgApp;
            if (_headerPanel != null) { _headerPanel.BackColor = UiTheme.BgHeader; _headerPanel.Invalidate(); }
            if (_toolbarPanel != null) _toolbarPanel.BackColor = UiTheme.BgApp;
            if (_searchWrap != null) { _searchWrap.BackColor = UiTheme.BgCard; _searchWrap.Invalidate(); }
            if (_gridWrap != null) _gridWrap.BackColor = UiTheme.BgApp;
            if (_gridCard != null) { _gridCard.BackColor = UiTheme.BgCard; _gridCard.Invalidate(); }
            if (_settingsWrap != null) _settingsWrap.BackColor = UiTheme.BgApp;
            if (_settingsCard != null) { _settingsCard.BackColor = UiTheme.BgCard; _settingsCard.Invalidate(); }
            if (_footerPanel != null) { _footerPanel.BackColor = UiTheme.BgCard; _footerPanel.Invalidate(); }

            if (_lblTitle != null)
            {
                _lblTitle.Text = UiTheme.T("托盘驻留 · TrayKeep", "TrayKeep");
                _lblTitle.ForeColor = UiTheme.TextPrimary;
            }
            if (_lblTag != null)
            {
                _lblTag.Text = UiTheme.T("关闭不退出", "Close to Tray");
                _lblTag.ForeColor = UiTheme.IsDark ? Color.White : UiTheme.Accent;
                _lblTag.BackColor = UiTheme.AccentSoft;
            }
            if (_lblSub != null)
            {
                _lblSub.Text = UiTheme.T(
                    "开启开关后，点击右上角 × 或最小化将隐藏至系统托盘继续运行；按 Alt+F4 或从托盘菜单可真正退出。",
                    "When enabled, clicking × or Minimize hides windows to the tray. Use Alt+F4 or tray menu to quit.");
                _lblSub.ForeColor = UiTheme.TextSecondary;
            }
            if (_btnTheme != null)
            {
                string th = (_cfg.Theme ?? "auto").ToLowerInvariant();
                if (th == "dark") _btnTheme.Text = UiTheme.T("🌙 深色", "🌙 Dark");
                else if (th == "light") _btnTheme.Text = UiTheme.T("☀ 浅色", "☀ Light");
                else _btnTheme.Text = UiTheme.T("🌓 跟随系统", "🌓 Auto");
                _btnTheme.Invalidate();
            }
            if (_btnLang != null)
            {
                _btnLang.Text = UiTheme.IsEn ? "中文" : "EN";
                _btnLang.Invalidate();
            }
            if (_statsBadge != null)
            {
                _statsBadge.ForeColor = UiTheme.IsDark ? Color.White : UiTheme.Accent;
                _statsBadge.BackColor = UiTheme.AccentSoft;
            }
            if (_hiddenBadge != null)
            {
                _hiddenBadge.ForeColor = UiTheme.HiddenFg;
                _hiddenBadge.BackColor = UiTheme.HiddenBg;
            }
            if (_searchIcon != null) _searchIcon.ForeColor = UiTheme.TextMuted;
            if (_searchBox != null)
            {
                _searchBox.BackColor = UiTheme.BgCard;
                if (_searchBox.ForeColor == UiTheme.TextMuted || _searchBox.Text == "搜索应用或窗口…" || _searchBox.Text == "Search apps or windows…")
                {
                    _searchBox.ForeColor = UiTheme.TextMuted;
                    _searchBox.Text = UiTheme.T("搜索应用或窗口…", "Search apps or windows…");
                }
                else
                {
                    _searchBox.ForeColor = UiTheme.TextPrimary;
                }
            }
            if (_btnFilterAll != null) _btnFilterAll.Text = UiTheme.T("全部", "All");
            if (_btnFilterEnabled != null) _btnFilterEnabled.Text = UiTheme.T("已启用", "Enabled");
            if (_btnFilterRunning != null) _btnFilterRunning.Text = UiTheme.T("运行中", "Running");
            if (_btnFilterHidden != null) _btnFilterHidden.Text = UiTheme.T("已隐藏", "Hidden");
            UpdateFilterPillStyles();

            if (_grid != null)
            {
                _grid.BackgroundColor = UiTheme.BgCard;
                _grid.GridColor = UiTheme.Border;
                _grid.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.BgSubtle;
                _grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.TextSecondary;
                _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.BgSubtle;
                _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.TextSecondary;
                _grid.DefaultCellStyle.BackColor = UiTheme.BgCard;
                _grid.DefaultCellStyle.ForeColor = UiTheme.TextPrimary;
                _grid.DefaultCellStyle.SelectionBackColor = UiTheme.BgSelected;
                _grid.DefaultCellStyle.SelectionForeColor = UiTheme.TextPrimary;
                _grid.Columns[0].HeaderText = UiTheme.T("后台守护", "Guard");
                _grid.Columns[1].HeaderText = UiTheme.T("应用", "App");
                _grid.Columns[2].HeaderText = UiTheme.T("当前窗口", "Window");
                _grid.Columns[3].HeaderText = UiTheme.T("运行状态", "Status");
                _grid.Invalidate();
            }

            if (_lblHkTitle != null)
            {
                _lblHkTitle.Text = UiTheme.T("恢复全部隐藏窗口快捷键：", "Restore All Hotkey:");
                _lblHkTitle.ForeColor = UiTheme.TextSecondary;
            }
            if (_btnSetHk != null) { _btnSetHk.Text = UiTheme.T("设置…", "Set…"); _btnSetHk.Invalidate(); }
            if (_btnClearHk != null) { _btnClearHk.Text = UiTheme.T("清除", "Clear"); _btnClearHk.Invalidate(); }
            if (_autoStartChk != null)
            {
                _autoStartChk.Text = UiTheme.T("开机自启动（登录后后台运行）", "Start with Windows (tray)");
                _autoStartChk.ForeColor = UiTheme.TextPrimary;
            }

            if (_btnAdd != null) { _btnAdd.Text = UiTheme.T("+ 添加程序…", "+ Add App…"); _btnAdd.Invalidate(); }
            if (_btnRefresh != null) { _btnRefresh.Text = UiTheme.T("刷新列表", "Refresh"); _btnRefresh.Invalidate(); }
            if (_btnExit != null) { _btnExit.Text = UiTheme.T("退出管理器", "Exit"); _btnExit.Invalidate(); }

            UpdateHotkeyLabel();
            UpdateStats();
            LayoutHeader();
            if (IsHandleCreated) UiTheme.ApplyWindowFrame(Handle);
        }

        private ModernButton MakeFilterPill(string text, int mode)
        {
            ModernButton btn = new ModernButton();
            btn.Text = text;
            btn.IsPill = true;
            btn.IsActiveFilter = (mode == _filterMode);
            btn.Font = new Font("Microsoft YaHei UI", 8.5f, mode == _filterMode ? FontStyle.Bold : FontStyle.Regular);
            btn.Size = new Size(S(68), S(28));
            btn.Click += delegate
            {
                _filterMode = mode;
                UpdateFilterPillStyles();
                ApplyFilterAndBind();
            };
            return btn;
        }

        private void UpdateFilterPillStyles()
        {
            ModernButton[] pills = new[] { _btnFilterAll, _btnFilterEnabled, _btnFilterRunning, _btnFilterHidden };
            for (int i = 0; i < pills.Length; i++)
            {
                pills[i].IsActiveFilter = (i == _filterMode);
                pills[i].Font = new Font("Microsoft YaHei UI", 8.5f, i == _filterMode ? FontStyle.Bold : FontStyle.Regular);
                pills[i].Invalidate();
            }
        }

        private Bitmap GetAppIconBitmap(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            Bitmap bmp;
            if (_iconCache.TryGetValue(path, out bmp)) return bmp;
            try
            {
                if (File.Exists(path))
                {
                    using (Icon ic = Icon.ExtractAssociatedIcon(path))
                    {
                        if (ic != null)
                        {
                            bmp = ic.ToBitmap();
                            _iconCache[path] = bmp;
                            return bmp;
                        }
                    }
                }
            }
            catch { }
            _iconCache[path] = null;
            return null;
        }

        private void OnGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _viewItems.Count) return;
            AppRowItem item = _viewItems[e.RowIndex];
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color rowBg = selected ? UiTheme.BgSelected : (e.RowIndex == _hoverRow ? UiTheme.BgSubtle : UiTheme.BgCard);

            using (SolidBrush bgBr = new SolidBrush(rowBg))
                g.FillRectangle(bgBr, e.CellBounds);
            using (Pen gridPen = new Pen(UiTheme.Border))
                g.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            if (e.ColumnIndex == 0)
            {
                // Draw modern toggle switch
                int swW = S(38);
                int swH = S(20);
                int swX = e.CellBounds.X + (e.CellBounds.Width - swW) / 2;
                int swY = e.CellBounds.Y + (e.CellBounds.Height - swH) / 2;
                Rectangle track = new Rectangle(swX, swY, swW, swH);

                using (GraphicsPath path = UiTheme.RoundedRect(track, swH / 2))
                using (SolidBrush trackBr = new SolidBrush(item.Enabled ? UiTheme.Accent : UiTheme.BorderStrong))
                {
                    g.FillPath(trackBr, path);
                }

                int knobD = swH - 4;
                int knobX = item.Enabled ? (swX + swW - knobD - 2) : (swX + 2);
                int knobY = swY + 2;
                using (SolidBrush knobBr = new SolidBrush(Color.White))
                    g.FillEllipse(knobBr, knobX, knobY, knobD, knobD);

                e.Handled = true;
            }
            else if (e.ColumnIndex == 1)
            {
                // App Icon + DisplayName + ExeName
                int iconSize = S(22);
                int padLeft = S(10);
                int iconY = e.CellBounds.Y + (e.CellBounds.Height - iconSize) / 2;
                Bitmap iconBmp = GetAppIconBitmap(item.ExePath);
                if (iconBmp != null)
                {
                    g.DrawImage(iconBmp, new Rectangle(e.CellBounds.X + padLeft, iconY, iconSize, iconSize));
                }
                else
                {
                    Rectangle ph = new Rectangle(e.CellBounds.X + padLeft, iconY, iconSize, iconSize);
                    using (GraphicsPath p = UiTheme.RoundedRect(ph, 5))
                    using (SolidBrush br = new SolidBrush(UiTheme.AccentSoft))
                        g.FillPath(br, p);
                }

                int textX = e.CellBounds.X + padLeft + iconSize + S(10);
                int textW = Math.Max(10, e.CellBounds.Right - textX - S(6));
                Rectangle titleRect = new Rectangle(textX, e.CellBounds.Y + S(6), textW, S(20));
                Rectangle exeRect = new Rectangle(textX, e.CellBounds.Y + S(25), textW, S(16));

                using (Font fBold = new Font("Microsoft YaHei UI", 9.25f, FontStyle.Bold))
                using (Font fSmall = new Font("Microsoft YaHei UI", 7.75f))
                {
                    TextRenderer.DrawText(g, item.DisplayName, fBold, titleRect, UiTheme.TextPrimary,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    TextRenderer.DrawText(g, item.Key, fSmall, exeRect, UiTheme.TextMuted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }

                e.Handled = true;
            }
            else if (e.ColumnIndex == 2)
            {
                Rectangle r = new Rectangle(e.CellBounds.X + S(8), e.CellBounds.Y, Math.Max(10, e.CellBounds.Width - S(16)), e.CellBounds.Height);
                Color fg = item.RunningNow ? UiTheme.TextSecondary : UiTheme.TextMuted;
                TextRenderer.DrawText(g, item.WindowTitle, _grid.DefaultCellStyle.Font, r, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                e.Handled = true;
            }
            else if (e.ColumnIndex == 3)
            {
                // Status Pill Badge
                Color bg = UiTheme.BgSubtle;
                Color fg = UiTheme.TextMuted;
                if (item.StatusKind == 1) { bg = UiTheme.BgHover; fg = UiTheme.TextSecondary; }
                else if (item.StatusKind == 2) { bg = UiTheme.SuccessBg; fg = UiTheme.SuccessFg; }
                else if (item.StatusKind == 3) { bg = UiTheme.HiddenBg; fg = UiTheme.HiddenFg; }
                else if (item.StatusKind == 4) { bg = UiTheme.DangerBg; fg = UiTheme.DangerFg; }
                else if (item.StatusKind == 5) { bg = UiTheme.WarnBg; fg = UiTheme.WarnFg; }

                using (Font pillFont = new Font("Microsoft YaHei UI", 8.25f, item.StatusKind >= 2 ? FontStyle.Bold : FontStyle.Regular))
                {
                    Size txtSz = TextRenderer.MeasureText(item.StatusText, pillFont);
                    int pillW = Math.Min(e.CellBounds.Width - S(16), txtSz.Width + S(16));
                    int pillH = S(24);
                    int pillX = e.CellBounds.X + S(8);
                    int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;
                    Rectangle pillRect = new Rectangle(pillX, pillY, Math.Max(S(40), pillW), pillH);

                    using (GraphicsPath path = UiTheme.RoundedRect(pillRect, pillH / 2))
                    using (SolidBrush br = new SolidBrush(bg))
                        g.FillPath(br, path);

                    TextRenderer.DrawText(g, item.StatusText, pillFont, pillRect, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }

                e.Handled = true;
            }
        }

        private void OnGridCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _viewItems.Count) return;
            if (e.ColumnIndex == 0)
            {
                AppRowItem item = _viewItems[e.RowIndex];
                bool nextEnabled = !item.Enabled;
                SetRuleEnabled(item.Key, nextEnabled);
                item.Enabled = nextEnabled;
                UpdateItemStatus(item);
                _grid.InvalidateRow(e.RowIndex);
            }
        }

        private void OnGridCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _viewItems.Count || e.ColumnIndex == 0) return;
            AppRowItem item = _viewItems[e.RowIndex];
            if (item.HiddenCount > 0)
            {
                ShowAppFromTray(item.Key);
            }
        }

        private void OnGridMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            DataGridView.HitTestInfo hit = _grid.HitTest(e.X, e.Y);
            if (hit.RowIndex < 0 || hit.RowIndex >= _viewItems.Count) return;
            _grid.ClearSelection();
            _grid.Rows[hit.RowIndex].Selected = true;

            AppRowItem item = _viewItems[hit.RowIndex];
            ContextMenuStrip rowMenu = new ContextMenuStrip();
            rowMenu.Renderer = new ModernMenuRenderer();
            rowMenu.Font = new Font("Microsoft YaHei UI", 9f);

            ToolStripMenuItem miToggle = new ToolStripMenuItem(item.Enabled ? "停用「关闭不退出」" : "启用「关闭不退出」");
            miToggle.Click += delegate
            {
                SetRuleEnabled(item.Key, !item.Enabled);
                RefreshAppList();
            };
            rowMenu.Items.Add(miToggle);

            if (item.HiddenCount > 0)
            {
                ToolStripMenuItem miShow = new ToolStripMenuItem("恢复隐藏窗口 (" + item.HiddenCount + ")");
                miShow.Font = new Font(rowMenu.Font, FontStyle.Bold);
                miShow.Click += delegate { ShowAppFromTray(item.Key); };
                rowMenu.Items.Add(miShow);
            }

            if (item.RunningNow)
            {
                ToolStripMenuItem miQuit = new ToolStripMenuItem("真正退出 " + item.DisplayName);
                miQuit.ForeColor = UiTheme.DangerFg;
                miQuit.Click += delegate { ForceQuitApp(item.Key); };
                rowMenu.Items.Add(miQuit);
            }

            if (!string.IsNullOrEmpty(item.ExePath) && File.Exists(item.ExePath))
            {
                rowMenu.Items.Add(new ToolStripSeparator());
                ToolStripMenuItem miFolder = new ToolStripMenuItem("打开程序所在文件夹");
                miFolder.Click += delegate
                {
                    try { Process.Start("explorer.exe", "/select,\"" + item.ExePath + "\""); } catch { }
                };
                rowMenu.Items.Add(miFolder);
            }

            rowMenu.Show(_grid, e.Location);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UiTheme.ApplyWindowFrame(Handle);
            if (!_startHidden)
            {
                Rectangle wa = Screen.FromControl(this).WorkingArea;
                Location = new Point(
                    wa.Left + Math.Max(0, (wa.Width - Width) / 2),
                    wa.Top + Math.Max(0, (wa.Height - Height) / 2));
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == HookApi.MsgShowManager)
            {
                ShowManager();
                return;
            }
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                RestoreAllHidden();
                return;
            }
            base.WndProc(ref m);
        }

        private void SetupTray()
        {
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Font = new Font("Microsoft YaHei UI", 9f);
            _trayMenu.Renderer = new ModernMenuRenderer();
            _trayMenu.Opening += delegate { BuildTrayMenu(); };

            _tray = new NotifyIcon();
            _tray.Icon = _icon;
            _tray.Text = "应用后台运行管理器";
            _tray.ContextMenuStrip = _trayMenu;
            _tray.DoubleClick += delegate { ShowManager(); };
            _tray.Visible = true;
        }

        private void SetupMouseHook()
        {
            _mouseProcRef = MouseHookProc;
            IntPtr hMod = Native.GetModuleHandleW(null);
            _mouseHook = Native.SetWindowsHookExW(WH_MOUSE_LL, _mouseProcRef, hMod, 0);
        }

        private void SetupKeyboardHook()
        {
            _kbProcRef = KeyboardHookProc;
            IntPtr hMod = Native.GetModuleHandleW(null);
            _keyboardHook = Native.SetWindowsHookExW(WH_KEYBOARD_LL, _kbProcRef, hMod, 0);
        }

        private IntPtr KeyboardHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !_exiting)
            {
                int msg = wParam.ToInt32();
                if (msg == 0x0100 || msg == 0x0104)
                {
                    Native.KBDLLHOOKSTRUCT kb = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
                    if (kb.vkCode == 0x73) // VK_F4
                    {
                        bool altDown = (kb.flags & 0x20) != 0 || (Native.GetAsyncKeyState(0x12) & 0x8000) != 0;
                        if (altDown)
                        {
                            IntPtr fg = Native.GetForegroundWindow();
                            IntPtr root = fg != IntPtr.Zero ? Native.GetAncestor(fg, 2) : IntPtr.Zero;
                            if (root != IntPtr.Zero && _tracked.ContainsKey(root))
                            {
                                HookApi.ForceCloseWindow(root);
                                return (IntPtr)1;
                            }
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
        }

        private static bool IsKeyDown(int vk)
        {
            return (Native.GetAsyncKeyState(vk) & 0x8000) != 0;
        }

        public static bool IsKeyDownPublic(int vk)
        {
            return IsKeyDown(vk);
        }

        public static string HotkeyToStringPublic(int mods, int vk)
        {
            return HotkeyToString(mods, vk);
        }

        private static string HotkeyToString(int mods, int vk)
        {
            if (vk == 0) return "未设置";
            List<string> parts = new List<string>();
            if ((mods & 2) != 0) parts.Add("Ctrl");
            if ((mods & 1) != 0) parts.Add("Alt");
            if ((mods & 4) != 0) parts.Add("Shift");
            if ((mods & 8) != 0) parts.Add("Win");

            string keyName;
            if (vk >= 0x70 && vk <= 0x7B)
                keyName = "F" + (vk - 0x6F);
            else
                keyName = ((Keys)vk).ToString();

            parts.Add(keyName);
            return string.Join(" + ", parts);
        }

        private void UpdateHotkeyLabel()
        {
            if (_hotkeyLabel != null)
            {
                _hotkeyLabel.Text = _cfg.HotkeyVk == 0 ? UiTheme.T("未设置", "Not set") : HotkeyToString(_cfg.HotkeyMods, _cfg.HotkeyVk);
                bool hasKey = _cfg.HotkeyVk != 0;
                _hotkeyLabel.ForeColor = hasKey ? (UiTheme.IsDark ? Color.White : UiTheme.Accent) : UiTheme.TextMuted;
                _hotkeyLabel.BackColor = hasKey ? UiTheme.AccentSoft : UiTheme.BgSubtle;
            }
        }

        private void ApplyHotkey()
        {
            if (_hotkeyRegistered)
            {
                Native.UnregisterHotKey(Handle, HOTKEY_ID);
                _hotkeyRegistered = false;
            }
            if (_cfg.HotkeyVk != 0)
            {
                _hotkeyRegistered = Native.RegisterHotKey(Handle, HOTKEY_ID, (uint)_cfg.HotkeyMods, (uint)_cfg.HotkeyVk);
                if (!_hotkeyRegistered)
                {
                    MessageBox.Show("快捷键注册失败，可能被其他程序占用了：" + HotkeyToString(_cfg.HotkeyMods, _cfg.HotkeyVk),
                        "应用后台运行管理器", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            UpdateHotkeyLabel();
        }

        private void EditHotkey()
        {
            using (HotkeyForm dlg = new HotkeyForm(_cfg.HotkeyMods, _cfg.HotkeyVk))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _cfg.HotkeyMods = dlg.Mods;
                    _cfg.HotkeyVk = dlg.Vk;
                    SaveConfig();
                    ApplyHotkey();
                }
            }
        }

        private void ClearHotkey()
        {
            _cfg.HotkeyMods = 0;
            _cfg.HotkeyVk = 0;
            SaveConfig();
            ApplyHotkey();
        }

        private void RestoreAllHidden()
        {
            foreach (TrackedWindow rec in _tracked.Values.ToList())
            {
                if (rec.Hidden && Native.IsWindow(rec.Hwnd))
                {
                    HookApi.RestoreWindow(rec.Hwnd);
                    rec.Hidden = false;
                }
            }
            UpdateStats();
            UpdateGridStatus();
        }

        private static string GetWindowTitleSafe(IntPtr h)
        {
            try
            {
                int len = Native.GetWindowTextLengthW(h);
                if (len <= 0) return "";
                StringBuilder sb = new StringBuilder(len + 1);
                Native.GetWindowTextW(h, sb, sb.Capacity);
                return sb.ToString();
            }
            catch { return ""; }
        }

        private IntPtr MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !_exiting)
            {
                uint now = (uint)Environment.TickCount;
                int msg = wParam.ToInt32();

                if (msg == WM_LBUTTONUP && _swallowUp)
                {
                    _swallowUp = false;
                    if (now - _swallowTick < 2000)
                        return (IntPtr)1;
                }

                if (msg == WM_LBUTTONDOWN)
                {
                    Native.MSLLHOOKSTRUCT ms = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                    Native.POINT pt = ms.pt;
                    IntPtr hWin = Native.WindowFromPoint(pt);
                    if (hWin != IntPtr.Zero)
                    {
                        IntPtr root = Native.GetAncestor(hWin, 2);
                        if (root != IntPtr.Zero)
                        {
                            uint pid;
                            Native.GetWindowThreadProcessId(root, out pid);
                            if (pid != 0 && pid != (uint)Process.GetCurrentProcess().Id)
                            {
                                string path = GetExePath(pid);
                                if (!string.IsNullOrEmpty(path))
                                {
                                    string key = Path.GetFileName(path).ToLowerInvariant();
                                    if (_rules.ContainsKey(key))
                                    {
                                        IntPtr hitRes = IntPtr.Zero;
                                        IntPtr lParamPt = new IntPtr((pt.Y << 16) | (pt.X & 0xFFFF));
                                        Native.SendMessageTimeoutW(root, 0x0084, IntPtr.Zero, lParamPt, 2, 150, out hitRes);
                                        int ht = hitRes.ToInt32();
                                        if (ht == HTCLOSE || ht == HTMINBUTTON)
                                        {
                                            Native.ShowWindowAsync(root, HookApi.SW_HIDE);
                                            _swallowUp = true;
                                            _swallowTick = now;

                                            TrackedWindow rec;
                                            if (!_tracked.TryGetValue(root, out rec))
                                            {
                                                rec = new TrackedWindow
                                                {
                                                    Hwnd = root,
                                                    Pid = pid,
                                                    Key = key,
                                                    ExePath = path,
                                                    Title = GetWindowTitleSafe(root)
                                                };
                                                _tracked[root] = rec;
                                            }
                                            rec.Hidden = true;
                                            UpdateStats();
                                            return (IntPtr)1;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        private void UnhookMouse()
        {
            if (_mouseHook != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(_mouseHook);
                _mouseHook = IntPtr.Zero;
            }
            if (_keyboardHook != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(_keyboardHook);
                _keyboardHook = IntPtr.Zero;
            }
        }

        private void BuildTrayMenu()
        {
            _trayMenu.Items.Clear();

            List<TrackedWindow> hidden = _tracked.Values
                .Where(t => t.Hidden && Native.IsWindow(t.Hwnd))
                .OrderBy(t => t.Key)
                .ToList();

            if (hidden.Count > 0)
            {
                ToolStripMenuItem hdr = new ToolStripMenuItem("后台隐藏的窗口（点击恢复）");
                hdr.Enabled = false;
                _trayMenu.Items.Add(hdr);

                foreach (TrackedWindow rec in hidden)
                {
                    TrackedWindow r = rec;
                    string label = DispNameFor(r.Key, r.ExePath) + " — " + Truncate(string.IsNullOrEmpty(r.Title) ? r.Key : r.Title, 28);
                    ToolStripMenuItem mi = new ToolStripMenuItem(label);
                    mi.Click += delegate
                    {
                        HookApi.RestoreWindow(r.Hwnd);
                        r.Hidden = false;
                        UpdateStats();
                        UpdateGridStatus();
                    };
                    _trayMenu.Items.Add(mi);
                }
                _trayMenu.Items.Add(new ToolStripSeparator());
            }

            List<string> activeKeys = new List<string>();
            foreach (string key in _rules.Keys.OrderBy(k => k))
            {
                string k = key;
                if (_tracked.Values.Any(t => t.Key == k && Native.IsWindow(t.Hwnd)))
                    activeKeys.Add(k);
            }

            if (activeKeys.Count > 0)
            {
                ToolStripMenuItem quitSub = new ToolStripMenuItem("退出应用（真正关闭）");
                foreach (string key in activeKeys)
                {
                    string k = key;
                    ToolStripMenuItem mi = new ToolStripMenuItem(DispNameFor(k, GetRulePath(k)));
                    mi.Click += delegate { ForceQuitApp(k); };
                    quitSub.DropDownItems.Add(mi);
                }
                _trayMenu.Items.Add(quitSub);
                _trayMenu.Items.Add(new ToolStripSeparator());
            }

            if (hidden.Count > 0)
            {
                ToolStripMenuItem miRestoreAll = new ToolStripMenuItem("恢复全部隐藏窗口 (" + hidden.Count + ")");
                miRestoreAll.Click += delegate { RestoreAllHidden(); };
                _trayMenu.Items.Add(miRestoreAll);
            }

            ToolStripMenuItem miOpen = new ToolStripMenuItem("打开管理器…");
            miOpen.Font = new Font(_trayMenu.Font, FontStyle.Bold);
            miOpen.Click += delegate { ShowManager(); };
            _trayMenu.Items.Add(miOpen);

            ToolStripMenuItem miExit = new ToolStripMenuItem("退出管理器");
            miExit.Click += delegate { ExitManager(); };
            _trayMenu.Items.Add(miExit);
        }

        private void ShowManager()
        {
            Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            Native.ShowWindowAsync(Handle, HookApi.SW_RESTORE);
            Activate();
            Native.SetForegroundWindow(Handle);
            ProcessTick();
            RefreshAppList();
        }

        private void ExitManager()
        {
            _exiting = true;
            Close();
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_exiting && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                ShowInTaskbar = false;
                if (!_shownTrayTip)
                {
                    _shownTrayTip = true;
                    _tray.ShowBalloonTip(1800, "应用后台运行管理器", "仍在后台托盘运行，双击右下角图标可重新打开。", ToolTipIcon.Info);
                }
            }
        }

        private void SetRuleEnabled(string key, bool enabled)
        {
            if (enabled)
            {
                if (!_rules.ContainsKey(key))
                    _rules[key] = new AppRuleCfg { Exe = key, Path = FindSnapPath(key) };
            }
            else
            {
                _rules.Remove(key);
                _lastError.Remove(key);
                DisposeAppTray(key);
                foreach (TrackedWindow rec in _tracked.Values.Where(t => t.Key == key).ToList())
                {
                    if (rec.Hidden && Native.IsWindow(rec.Hwnd))
                        HookApi.RestoreWindow(rec.Hwnd);
                    HookApi.UnhookWindow(rec.Hwnd);
                    _tracked.Remove(rec.Hwnd);
                }
            }
            SaveConfig();
            ProcessTick();
        }

        private string FindSnapPath(string key)
        {
            foreach (WindowSnap s in _snaps)
                if (s.Key == key && !string.IsNullOrEmpty(s.ExePath))
                    return s.ExePath;
            return "";
        }

        private string GetRulePath(string key)
        {
            AppRuleCfg cfg;
            if (_rules.TryGetValue(key, out cfg) && !string.IsNullOrEmpty(cfg.Path))
                return cfg.Path;
            return FindSnapPath(key);
        }

        private void AddProgram()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "选择要加入「关闭窗口不退出」的应用程序";
                dlg.Filter = "应用程序 (*.exe)|*.exe";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string key = Path.GetFileName(dlg.FileName).ToLowerInvariant();
                if (key == _exeName)
                {
                    MessageBox.Show("不能把管理器自己加入。", "应用后台运行管理器", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _rules[key] = new AppRuleCfg { Exe = key, Path = dlg.FileName };
                SaveConfig();
                ProcessTick();
                RefreshAppList();
            }
        }

        private static string GetExePath(uint pid)
        {
            IntPtr h = Native.OpenProcess(0x1000, false, pid);
            if (h == IntPtr.Zero) return null;
            try
            {
                StringBuilder sb = new StringBuilder(512);
                uint sz = (uint)sb.Capacity;
                if (Native.QueryFullProcessImageNameW(h, 0, sb, ref sz))
                    return sb.ToString();
            }
            finally
            {
                Native.CloseHandle(h);
            }
            return null;
        }

        private List<WindowSnap> ScanWindows()
        {
            List<WindowSnap> list = new List<WindowSnap>();
            IntPtr shell = Native.GetShellWindow();
            uint myPid = (uint)Process.GetCurrentProcess().Id;

            Native.EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                if (h == shell || !Native.IsWindowVisible(h)) return true;
                if (Native.GetWindow(h, 4) != IntPtr.Zero) return true;

                long exStyle = Native.GetWindowLongPtrW(h, -20).ToInt64();
                if ((exStyle & 0x00000080) != 0) return true;

                int tLen = Native.GetWindowTextLengthW(h);
                if (tLen <= 0) return true;

                StringBuilder cls = new StringBuilder(64);
                Native.GetClassNameW(h, cls, cls.Capacity);
                if (SkipClasses.Contains(cls.ToString())) return true;

                uint pid;
                Native.GetWindowThreadProcessId(h, out pid);
                if (pid == 0 || pid == myPid) return true;

                string exePath = GetExePath(pid);
                if (string.IsNullOrEmpty(exePath)) return true;

                string exeName = Path.GetFileName(exePath).ToLowerInvariant();
                if (SkipExe.Contains(exeName)) return true;

                StringBuilder title = new StringBuilder(tLen + 1);
                Native.GetWindowTextW(h, title, title.Capacity);
                string tStr = title.ToString().Trim();
                if (string.IsNullOrEmpty(tStr)) return true;

                list.Add(new WindowSnap
                {
                    Hwnd = h,
                    Pid = pid,
                    ExeName = exeName,
                    ExePath = exePath,
                    Title = tStr
                });
                return true;
            }, IntPtr.Zero);

            return list;
        }

        private string DispNameFor(string key, string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    FileVersionInfo vi = FileVersionInfo.GetVersionInfo(path);
                    if (!string.IsNullOrEmpty(vi.ProductName) && vi.ProductName.Trim().Length > 0)
                        return vi.ProductName.Trim();
                    if (!string.IsNullOrEmpty(vi.FileDescription) && vi.FileDescription.Trim().Length > 0)
                        return vi.FileDescription.Trim();
                }
            }
            catch { }
            return Path.GetFileNameWithoutExtension(key);
        }

        private static string Truncate(string s, int n)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= n ? s : s.Substring(0, n) + "…";
        }

        private void ProcessTick()
        {
            if (_exiting) return;
            _snaps = ScanWindows();

            Dictionary<IntPtr, WindowSnap> visibleMap = new Dictionary<IntPtr, WindowSnap>();
            foreach (WindowSnap s in _snaps) visibleMap[s.Hwnd] = s;

            List<IntPtr> dead = new List<IntPtr>();
            foreach (KeyValuePair<IntPtr, TrackedWindow> kv in _tracked)
            {
                TrackedWindow rec = kv.Value;
                if (!Native.IsWindow(rec.Hwnd))
                {
                    dead.Add(kv.Key);
                    continue;
                }
                WindowSnap snap;
                if (visibleMap.TryGetValue(rec.Hwnd, out snap))
                {
                    rec.Hidden = false;
                    if (!string.IsNullOrEmpty(snap.Title)) rec.Title = snap.Title;
                    rec.ExePath = snap.ExePath;
                }
                else
                {
                    rec.Hidden = !Native.IsWindowVisible(rec.Hwnd);
                }
            }

            foreach (IntPtr h in dead)
                _tracked.Remove(h);

            if (dead.Count > 0)
            {
                foreach (IntPtr h in _failUntil.Keys.ToList())
                {
                    if (!Native.IsWindow(h)) _failUntil.Remove(h);
                }
            }

            foreach (KeyValuePair<IntPtr, TrackedWindow> kv in _tracked.ToList())
            {
                if (!_rules.ContainsKey(kv.Value.Key))
                {
                    HookApi.UnhookWindow(kv.Key);
                    _tracked.Remove(kv.Key);
                }
            }

            foreach (WindowSnap s in _snaps)
            {
                string key = s.Key;
                if (!_rules.ContainsKey(key)) continue;
                if (_tracked.ContainsKey(s.Hwnd)) continue;

                DateTime until;
                if (_failUntil.TryGetValue(s.Hwnd, out until) && DateTime.UtcNow < until)
                    continue;

                string err;
                if (HookApi.TryHookWindow(s.Hwnd, s.Pid, out err))
                {
                    TrackedWindow rec = new TrackedWindow
                    {
                        Hwnd = s.Hwnd,
                        Pid = s.Pid,
                        Key = key,
                        ExePath = s.ExePath,
                        Title = s.Title,
                        Hidden = false
                    };
                    _tracked[s.Hwnd] = rec;
                    _failUntil.Remove(s.Hwnd);
                    _lastError.Remove(key);
                }
                else
                {
                    _failUntil[s.Hwnd] = DateTime.UtcNow.AddSeconds(8);
                    _lastError[key] = err;
                }
            }

            UpdateStats();
            UpdateGridStatus();
            SyncAppTrayIcons();
        }

        private void UpdateItemStatus(AppRowItem item)
        {
            if (!item.Enabled)
            {
                item.StatusText = UiTheme.T("未启用", "Disabled");
                item.StatusKind = 0;
                item.HiddenCount = 0;
                return;
            }

            List<TrackedWindow> tracked = _tracked.Values.Where(t => t.Key == item.Key && Native.IsWindow(t.Hwnd)).ToList();
            int hiddenCnt = tracked.Count(t => t.Hidden);
            item.HiddenCount = hiddenCnt;

            if (hiddenCnt > 0 && !item.RunningNow)
            {
                item.StatusText = hiddenCnt > 1
                    ? UiTheme.T("已隐藏 " + hiddenCnt + " 个窗口 · 从托盘恢复", hiddenCnt + " hidden · Restore from tray")
                    : UiTheme.T("已隐藏到后台 · 从托盘恢复", "Hidden · Restore from tray");
                item.StatusKind = 3;
                return;
            }
            if (tracked.Count > 0)
            {
                item.StatusText = hiddenCnt > 0
                    ? UiTheme.T("已接入（后台隐藏 " + hiddenCnt + " 个）", "Guarding (" + hiddenCnt + " hidden)")
                    : UiTheme.T("已接入 · 守护中", "Active · Guarding");
                item.StatusKind = hiddenCnt > 0 ? 3 : 2;
                return;
            }
            if (item.RunningNow)
            {
                string err;
                if (_lastError.TryGetValue(item.Key, out err) && !string.IsNullOrEmpty(err))
                {
                    item.StatusText = UiTheme.T("接入失败：", "Failed: ") + err;
                    item.StatusKind = 4;
                }
                else
                {
                    item.StatusText = UiTheme.T("正在接入…", "Hooking…");
                    item.StatusKind = 5;
                }
                return;
            }
            item.StatusText = UiTheme.T("未运行 · 启动后自动生效", "Idle · Auto on launch");
            item.StatusKind = 1;
        }

        private static string WindowSummary(List<WindowSnap> list)
        {
            if (list == null || list.Count == 0) return UiTheme.T("未运行", "Not running");
            if (list.Count == 1) return Truncate(list[0].Title, 38);
            return Truncate(list[0].Title, 30) + "  (+" + (list.Count - 1) + ")";
        }

        private void RefreshAppList()
        {
            Dictionary<string, List<WindowSnap>> groups = new Dictionary<string, List<WindowSnap>>(StringComparer.OrdinalIgnoreCase);
            foreach (WindowSnap s in _snaps)
            {
                List<WindowSnap> g;
                if (!groups.TryGetValue(s.Key, out g))
                {
                    g = new List<WindowSnap>();
                    groups[s.Key] = g;
                }
                g.Add(s);
            }

            HashSet<string> keys = new HashSet<string>(groups.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (string k in _rules.Keys) keys.Add(k);
            foreach (TrackedWindow t in _tracked.Values) keys.Add(t.Key);

            List<string> sorted = keys.ToList();
            sorted.Sort(delegate(string a, string b)
            {
                bool ae = _rules.ContainsKey(a);
                bool be = _rules.ContainsKey(b);
                if (ae != be) return be.CompareTo(ae);
                bool ar = groups.ContainsKey(a);
                bool br = groups.ContainsKey(b);
                if (ar != br) return br.CompareTo(ar);
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            });

            _allItems.Clear();
            foreach (string key in sorted)
            {
                List<WindowSnap> list;
                groups.TryGetValue(key, out list);
                string path = (list != null && list.Count > 0) ? list[0].ExePath : GetRulePath(key);
                AppRowItem item = new AppRowItem
                {
                    Key = key,
                    Enabled = _rules.ContainsKey(key),
                    DisplayName = DispNameFor(key, path),
                    ExePath = path,
                    RunningNow = (list != null && list.Count > 0),
                    WindowTitle = WindowSummary(list)
                };
                UpdateItemStatus(item);
                _allItems.Add(item);
            }

            ApplyFilterAndBind();
        }

        private void ApplyFilterAndBind()
        {
            if (_grid == null) return;
            string q = (_searchBox != null && _searchBox.ForeColor != UiTheme.TextMuted) ? _searchBox.Text.Trim().ToLowerInvariant() : "";

            _viewItems.Clear();
            foreach (AppRowItem item in _allItems)
            {
                if (_filterMode == 1 && !item.Enabled) continue;
                if (_filterMode == 2 && !item.RunningNow) continue;
                if (_filterMode == 3 && item.HiddenCount == 0) continue;

                if (!string.IsNullOrEmpty(q))
                {
                    bool match = item.DisplayName.ToLowerInvariant().Contains(q) ||
                                 item.Key.ToLowerInvariant().Contains(q) ||
                                 (item.WindowTitle != null && item.WindowTitle.ToLowerInvariant().Contains(q));
                    if (!match) continue;
                }
                _viewItems.Add(item);
            }

            int scrollRow = _grid.FirstDisplayedScrollingRowIndex;
            _grid.RowCount = _viewItems.Count;
            if (scrollRow >= 0 && scrollRow < _grid.RowCount)
            {
                try { _grid.FirstDisplayedScrollingRowIndex = scrollRow; } catch { }
            }
            _grid.Invalidate();
        }

        private void UpdateGridStatus()
        {
            if (_grid == null || _allItems.Count == 0) return;

            Dictionary<string, List<WindowSnap>> groups = new Dictionary<string, List<WindowSnap>>(StringComparer.OrdinalIgnoreCase);
            foreach (WindowSnap s in _snaps)
            {
                List<WindowSnap> g;
                if (!groups.TryGetValue(s.Key, out g))
                {
                    g = new List<WindowSnap>();
                    groups[s.Key] = g;
                }
                g.Add(s);
            }

            bool needRebind = false;
            foreach (WindowSnap s in _snaps)
            {
                if (!_allItems.Any(it => string.Equals(it.Key, s.Key, StringComparison.OrdinalIgnoreCase)))
                {
                    needRebind = true;
                    break;
                }
            }
            if (needRebind)
            {
                RefreshAppList();
                return;
            }

            foreach (AppRowItem item in _allItems)
            {
                List<WindowSnap> list;
                groups.TryGetValue(item.Key, out list);
                item.RunningNow = (list != null && list.Count > 0);
                item.WindowTitle = WindowSummary(list);
                if (string.IsNullOrEmpty(item.ExePath) && list != null && list.Count > 0)
                    item.ExePath = list[0].ExePath;
                UpdateItemStatus(item);
            }
            _grid.Invalidate();
        }

        private void UpdateStats()
        {
            int enabledCount = _rules.Count;
            int hiddenCount = _tracked.Values.Count(t => t.Hidden && Native.IsWindow(t.Hwnd));

            if (_statsBadge != null)
                _statsBadge.Text = UiTheme.T("已启用 " + enabledCount + " 个", enabledCount + " Enabled");

            if (_hiddenBadge != null)
            {
                _hiddenBadge.Visible = hiddenCount > 0;
                if (hiddenCount > 0)
                    _hiddenBadge.Text = UiTheme.T("后台隐藏 " + hiddenCount + " 个", hiddenCount + " Hidden");
                LayoutHeader();
            }

            if (_btnRestoreAll != null)
            {
                _btnRestoreAll.Enabled = hiddenCount > 0;
                _btnRestoreAll.Text = hiddenCount > 0
                    ? UiTheme.T("全部恢复 (" + hiddenCount + ")", "Restore All (" + hiddenCount + ")")
                    : UiTheme.T("全部恢复", "Restore All");
            }

            if (_tray != null)
                _tray.Text = hiddenCount > 0
                    ? UiTheme.T("托盘驻留 — 后台隐藏 " + hiddenCount + " 个窗口", "TrayKeep — " + hiddenCount + " hidden")
                    : UiTheme.T("托盘驻留 · TrayKeep", "TrayKeep");
        }

        private void SyncAppTrayIcons()
        {
            foreach (string k in _appTrays.Keys.ToList())
            {
                if (!_rules.ContainsKey(k))
                    DisposeAppTray(k);
            }

            foreach (string key in _rules.Keys)
            {
                if (_appTrays.ContainsKey(key)) continue;

                string path = GetRulePath(key);
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;
                if (HasNativeTrayIcon(key, path)) continue;

                NotifyIcon ni = new NotifyIcon();
                try
                {
                    ni.Icon = Icon.ExtractAssociatedIcon(path) ?? SystemIcons.Application;
                }
                catch { ni.Icon = SystemIcons.Application; }

                ni.Text = Truncate("关闭到后台：" + DispNameFor(key, path), 62);
                ContextMenuStrip menu = new ContextMenuStrip();
                menu.Font = new Font("Microsoft YaHei UI", 9f);
                menu.Renderer = new ModernMenuRenderer();
                string k = key;
                menu.Opening += delegate { BuildAppTrayMenu(menu, k); };
                ni.ContextMenuStrip = menu;
                ni.Click += delegate(object s, EventArgs ea)
                {
                    MouseEventArgs me = ea as MouseEventArgs;
                    if (me != null && me.Button == MouseButtons.Left)
                        ShowAppFromTray(k);
                };
                ni.DoubleClick += delegate { ShowAppFromTray(k); };
                ni.Visible = true;
                _appTrays[key] = ni;
            }
        }

        private void DisposeAppTray(string key)
        {
            NotifyIcon ni;
            if (_appTrays.TryGetValue(key, out ni))
            {
                ni.Visible = false;
                if (ni.ContextMenuStrip != null) ni.ContextMenuStrip.Dispose();
                ni.Dispose();
                _appTrays.Remove(key);
            }
        }

        private void DisposeAppTrays()
        {
            foreach (string k in _appTrays.Keys.ToList())
                DisposeAppTray(k);
        }

        private bool HasNativeTrayIcon(string key, string path)
        {
            bool cached;
            if (_nativeTrayCache.TryGetValue(key, out cached))
                return cached;

            bool found = false;
            try
            {
                List<string> needles = new List<string>();
                string baseName = Path.GetFileNameWithoutExtension(key);
                if (!string.IsNullOrEmpty(baseName)) needles.Add(baseName.ToLowerInvariant());
                string disp = DispNameFor(key, path);
                if (!string.IsNullOrEmpty(disp)) needles.Add(disp.ToLowerInvariant());

                if (File.Exists(path))
                {
                    FileVersionInfo vi = FileVersionInfo.GetVersionInfo(path);
                    if (!string.IsNullOrEmpty(vi.ProductName)) needles.Add(vi.ProductName.Trim().ToLowerInvariant());
                    if (!string.IsNullOrEmpty(vi.FileDescription)) needles.Add(vi.FileDescription.Trim().ToLowerInvariant());
                }

                string[] aliases;
                if (NativeTrayAliases.TryGetValue(key, out aliases))
                {
                    foreach (string a in aliases)
                        needles.Add(a.ToLowerInvariant());
                }

                Condition cond = new PropertyCondition(AutomationElement.ClassNameProperty, "NotifyItemIcon");
                AutomationElementCollection items = AutomationElement.RootElement.FindAll(TreeScope.Subtree, cond);
                for (int i = 0; i < items.Count; i++)
                {
                    string name = (items[i].Current.Name ?? "").Trim().ToLowerInvariant();
                    if (name.Length == 0) continue;
                    foreach (string n in needles)
                    {
                        if (n.Length > 0 && name.Contains(n))
                        {
                            found = true;
                            break;
                        }
                    }
                    if (found) break;
                }
            }
            catch { }

            _nativeTrayCache[key] = found;
            return found;
        }

        private void BuildAppTrayMenu(ContextMenuStrip menu, string key)
        {
            menu.Items.Clear();
            string name = DispNameFor(key, GetRulePath(key));

            ToolStripMenuItem miShow = new ToolStripMenuItem("显示 " + name);
            miShow.Font = new Font(menu.Font, FontStyle.Bold);
            miShow.Click += delegate { ShowAppFromTray(key); };
            menu.Items.Add(miShow);

            ToolStripMenuItem miQuit = new ToolStripMenuItem("退出 " + name + "（真正关闭）");
            miQuit.Click += delegate { ForceQuitApp(key); };
            menu.Items.Add(miQuit);
        }

        private void ShowAppFromTray(string key)
        {
            foreach (TrackedWindow rec in _tracked.Values.Where(t => t.Key == key).ToList())
            {
                if (Native.IsWindow(rec.Hwnd))
                {
                    HookApi.RestoreWindow(rec.Hwnd);
                    rec.Hidden = false;
                }
            }
            UpdateStats();
            UpdateGridStatus();
        }

        private void ForceQuitApp(string key)
        {
            foreach (TrackedWindow rec in _tracked.Values.Where(t => t.Key == key).ToList())
            {
                if (Native.IsWindow(rec.Hwnd))
                    HookApi.ForceCloseWindow(rec.Hwnd);
                _tracked.Remove(rec.Hwnd);
            }
            UpdateStats();
            UpdateGridStatus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _exiting = true;
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            if (_hotkeyRegistered)
            {
                Native.UnregisterHotKey(Handle, HOTKEY_ID);
                _hotkeyRegistered = false;
            }
            UnhookMouse();
            foreach (TrackedWindow rec in _tracked.Values.ToList())
            {
                if (rec.Hidden && Native.IsWindow(rec.Hwnd))
                    HookApi.RestoreWindow(rec.Hwnd);
                HookApi.UnhookWindow(rec.Hwnd);
            }
            DisposeAppTrays();
            foreach (Bitmap bmp in _iconCache.Values)
            {
                if (bmp != null) bmp.Dispose();
            }
            _iconCache.Clear();
            if (_tray != null)
            {
                _tray.Visible = false;
                _tray.Dispose();
            }
            if (_icon != null) _icon.Dispose();
            base.OnFormClosed(e);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool createdNew;
            Mutex mutex = new Mutex(true, @"Local\AppTrayManagerRunning", out createdNew);
            if (!createdNew)
            {
                uint msg = Native.RegisterWindowMessageW("AppTrayManager.ShowManager.v1");
                IntPtr existing = Native.FindWindowW(null, "托盘驻留 · TrayKeep");
                if (existing == IntPtr.Zero)
                    existing = Native.FindWindowW(null, "TrayKeep");
                if (existing != IntPtr.Zero)
                    Native.PostMessageW(existing, msg, IntPtr.Zero, IntPtr.Zero);
                else
                    Native.PostMessageW(new IntPtr(0xFFFF), msg, IntPtr.Zero, IntPtr.Zero);
                return;
            }

            try { Native.SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool startHidden = false;
            if (args != null)
            {
                foreach (string a in args)
                {
                    if (string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(a, "--hidden", StringComparison.OrdinalIgnoreCase))
                    {
                        startHidden = true;
                    }
                }
            }

            Application.Run(new ManagerForm(mutex, startHidden));
            GC.KeepAlive(mutex);
        }
    }
}
