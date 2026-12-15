/* HiderHook.dll — injected into a target process to make its top-level
 * window(s) hide instead of closing/minimizing, while the process keeps running.
 * Build (x86_64-windows):
 *   zig cc -target x86_64-windows-gnu -shared -O2 -o HiderHook64.dll HiderHook.c
 */
#include <windows.h>

#define MAX_HOOKS 64

typedef struct {
    HWND hwnd;
    WNDPROC orig;
} HOOKENTRY;

static HOOKENTRY g_hooks[MAX_HOOKS];
static volatile LONG g_allowClose = 0;
static UINT g_msgForceClose = 0;
static UINT g_msgUnhook = 0;

static HOOKENTRY *find_entry(HWND hwnd) {
    int i;
    for (i = 0; i < MAX_HOOKS; i++) {
        if (g_hooks[i].hwnd == hwnd && g_hooks[i].orig != NULL) return &g_hooks[i];
    }
    return NULL;
}

static void remove_entry(HWND hwnd) {
    int i;
    for (i = 0; i < MAX_HOOKS; i++) {
        if (g_hooks[i].hwnd == hwnd) {
            g_hooks[i].hwnd = NULL;
            g_hooks[i].orig = NULL;
        }
    }
}

/* Manager process holds a named mutex "Local\AppTrayManagerRunning".
 * If it is gone, stop hijacking closes (auto-cleanup). */
static int manager_alive(void) {
    HANDLE m = OpenMutexW(SYNCHRONIZE, FALSE, L"Local\\AppTrayManagerRunning");
    if (m) {
        CloseHandle(m);
        return 1;
    }
    return 0;
}

static LRESULT CALLBACK HookProc(HWND hwnd, UINT msg, WPARAM wParam, LPARAM lParam) {
    HOOKENTRY *e = find_entry(hwnd);
    WNDPROC orig = e ? e->orig : NULL;

    if (msg == WM_NCDESTROY) {
        LRESULT r = orig ? CallWindowProcW(orig, hwnd, msg, wParam, lParam)
                         : DefWindowProcW(hwnd, msg, wParam, lParam);
        remove_entry(hwnd);
        return r;
    }
    if (msg == g_msgForceClose && g_msgForceClose != 0) {
        InterlockedExchange(&g_allowClose, 1);
        PostMessageW(hwnd, WM_CLOSE, 0, 0);
        return 0;
    }
    if (msg == g_msgUnhook && g_msgUnhook != 0) {
        if (orig) {
            SetWindowLongPtrW(hwnd, GWLP_WNDPROC, (LONG_PTR)orig);
            remove_entry(hwnd);
        }
        return 0;
    }
    if (msg == WM_QUERYENDSESSION) {
        InterlockedExchange(&g_allowClose, 1);
        return orig ? CallWindowProcW(orig, hwnd, msg, wParam, lParam) : DefWindowProcW(hwnd, msg, wParam, lParam);
    }
    if (msg == WM_ENDSESSION && wParam == 0) {
        InterlockedExchange(&g_allowClose, 0);
    }

    if (!orig) {
        return DefWindowProcW(hwnd, msg, wParam, lParam);
    }

    if (!g_allowClose && !manager_alive()) {
        /* manager gone: unhook and behave normally */
        SetWindowLongPtrW(hwnd, GWLP_WNDPROC, (LONG_PTR)orig);
        remove_entry(hwnd);
        return CallWindowProcW(orig, hwnd, msg, wParam, lParam);
    }

    if (!g_allowClose) {
        /* Chromium/Electron 的 titleBarOverlay 窗口：WM_NCHITTEST 会把标题栏
         * 按钮报告为 HTCLOSE/HTMINBUTTON，但点击在应用内部处理、不一定再发
         * WM_CLOSE。在非客户区按下时就截住，才能真正做到"点 X 只隐藏"。
         * 普通 Win32 窗口也走这里，效果相同。 */
        if (msg == WM_NCLBUTTONDOWN || msg == WM_NCLBUTTONDBLCLK) {
            if (wParam == HTCLOSE || wParam == HTMINBUTTON) {
                ShowWindow(hwnd, SW_HIDE);
                return 0;
            }
        }
        if (msg == WM_CLOSE) {
            ShowWindow(hwnd, SW_HIDE);
            return 0;
        }
        if (msg == WM_SYSCOMMAND) {
            UINT cmd = (UINT)wParam & 0xFFF0u;
            if (cmd == SC_CLOSE) {
                /* Alt+F4 = 真正退出，不隐藏 */
                if ((GetKeyState(VK_MENU) & 0x8000) || (GetAsyncKeyState(VK_MENU) & 0x8000)) {
                    InterlockedExchange(&g_allowClose, 1);
                    return CallWindowProcW(orig, hwnd, msg, wParam, lParam);
                }
                ShowWindow(hwnd, SW_HIDE);
                return 0;
            }
            if (cmd == SC_MINIMIZE) {
                ShowWindow(hwnd, SW_HIDE);
                return 0;
            }
        }
    }
    return CallWindowProcW(orig, hwnd, msg, wParam, lParam);
}

__declspec(dllexport) DWORD WINAPI Install(LPVOID param) {
    HWND hwnd = (HWND)param;
    int i;
    HOOKENTRY *slot = NULL;

    if (!hwnd || !IsWindow(hwnd)) return 0;
    for (i = 0; i < MAX_HOOKS; i++) {
        if (g_hooks[i].hwnd == hwnd && g_hooks[i].orig != NULL) return 1;
        if (slot == NULL && g_hooks[i].hwnd == NULL) slot = &g_hooks[i];
    }
    if (slot == NULL) return 0;

    WNDPROC cur = (WNDPROC)GetWindowLongPtrW(hwnd, GWLP_WNDPROC);
    if (!cur) return 0;
    slot->hwnd = hwnd;
    slot->orig = cur;
    SetLastError(0);
    LONG_PTR prev = SetWindowLongPtrW(hwnd, GWLP_WNDPROC, (LONG_PTR)HookProc);
    if (prev == 0 && GetLastError() != 0) {
        slot->hwnd = NULL;
        slot->orig = NULL;
        return 0;
    }
    if ((WNDPROC)prev != cur && prev != 0) slot->orig = (WNDPROC)prev;
    return 1;
}

BOOL WINAPI DllMain(HINSTANCE hinst, DWORD reason, LPVOID reserved) {
    (void)hinst; (void)reserved;
    if (reason == DLL_PROCESS_ATTACH) {
        g_msgForceClose = RegisterWindowMessageW(L"AppTrayManager.ForceClose.v1");
        g_msgUnhook = RegisterWindowMessageW(L"AppTrayManager.Unhook.v1");
        DisableThreadLibraryCalls(hinst);
    }
    return TRUE;
}
