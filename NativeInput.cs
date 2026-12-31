using System.Runtime.InteropServices;

namespace NexusTpeRunner;

public static class NativeInput
{
    public const int VK_F10 = 0x79;
    private const uint INPUT_MOUSE = 0;
    private const uint INPUT_KEYBOARD = 1;
    private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
    private const uint KEYEVENTF_KEYUP = 0x0002;
    private const uint KEYEVENTF_UNICODE = 0x0004;
    private const uint KEYEVENTF_SCANCODE = 0x0008;
    private const uint MOUSEEVENTF_MOVE = 0x0001;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    private const uint MOUSEEVENTF_WHEEL = 0x0800;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx, dy;
        public uint mouseData, dwFlags, time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk, wScan;
        public uint dwFlags, time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X, Y; }

    [DllImport("user32.dll")] private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
    [DllImport("user32.dll")] private static extern uint MapVirtualKey(uint uCode, uint uMapType);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT lpPoint);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int X, int Y);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int nIndex);

    public static readonly Dictionary<string, int> KeyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        [";"] = 0xBA, ["'"] = 0xDE, [","] = 0xBC, ["."] = 0xBE, ["/"] = 0xBF,
        ["["] = 0xDB, ["]"] = 0xDD, ["\\"] = 0xDC, ["-"] = 0xBD, ["="] = 0xBB, ["`"] = 0xC0,
        ["Space"] = 0x20, ["Enter"] = 0x0D, ["Tab"] = 0x09, ["Backspace"] = 0x08,
        ["Escape"] = 0x1B, ["CapsLock"] = 0x14, ["LShift"] = 0xA0, ["RShift"] = 0xA1,
        ["LCtrl"] = 0xA2, ["RCtrl"] = 0xA3, ["LAlt"] = 0xA4, ["RAlt"] = 0xA5,
        ["Up"] = 0x26, ["Down"] = 0x28, ["Left"] = 0x25, ["Right"] = 0x27,
        ["F1"] = 0x70, ["F2"] = 0x71, ["F3"] = 0x72, ["F4"] = 0x73, ["F5"] = 0x74,
        ["F6"] = 0x75, ["F7"] = 0x76, ["F8"] = 0x77, ["F9"] = 0x78, ["F10"] = 0x79,
        ["F11"] = 0x7A, ["F12"] = 0x7B,
    };

    static NativeInput()
    {
        for (char c = 'a'; c <= 'z'; c++) KeyMap[c.ToString()] = char.ToUpperInvariant(c);
        for (char d = '0'; d <= '9'; d++) KeyMap[d.ToString()] = d;
    }

    public static int ResolveVk(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;
        if (name.Equals("Left", StringComparison.OrdinalIgnoreCase)) return 0x01;
        if (name.Equals("Right", StringComparison.OrdinalIgnoreCase)) return 0x02;
        return KeyMap.TryGetValue(name, out var vk) ? vk : 0;
    }

    public static bool IsDown(int vk) => vk != 0 && (GetAsyncKeyState(vk) & 0x8000) != 0;
    public static int ScreenWidth => GetSystemMetrics(0);
    public static int ScreenHeight => GetSystemMetrics(1);

    public static void SendVk(int vk, bool up)
    {
        var scan = (ushort)MapVirtualKey((uint)vk, 0);
        uint flags = KEYEVENTF_SCANCODE | (up ? KEYEVENTF_KEYUP : 0);
        if (vk is 0x25 or 0x26 or 0x27 or 0x28 or 0xA3 or 0xA5) flags |= KEYEVENTF_EXTENDEDKEY;
        var input = new INPUT
        {
            type = INPUT_KEYBOARD,
            U = new InputUnion { ki = new KEYBDINPUT { wVk = 0, wScan = scan, dwFlags = flags } }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    public static void SendUnicode(char ch, bool up)
    {
        uint flags = KEYEVENTF_UNICODE | (up ? KEYEVENTF_KEYUP : 0);
        var input = new INPUT
        {
            type = INPUT_KEYBOARD,
            U = new InputUnion { ki = new KEYBDINPUT { wVk = 0, wScan = ch, dwFlags = flags } }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    public static void SendMouseButton(string button, bool down)
    {
        uint flags = button.Equals("Right", StringComparison.OrdinalIgnoreCase)
            ? (down ? MOUSEEVENTF_RIGHTDOWN : MOUSEEVENTF_RIGHTUP)
            : (down ? MOUSEEVENTF_LEFTDOWN : MOUSEEVENTF_LEFTUP);
        var input = new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion { mi = new MOUSEINPUT { dwFlags = flags } }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    public static void SendWheel(string direction, int ticks = 1)
    {
        int delta = 120 * Math.Max(1, ticks);
        if (direction.Equals("WheelDown", StringComparison.OrdinalIgnoreCase)) delta = -delta;
        var input = new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion { mi = new MOUSEINPUT { mouseData = unchecked((uint)delta), dwFlags = MOUSEEVENTF_WHEEL } }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    public static void SendMoveRelative(int dx, int dy)
    {
        var input = new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion { mi = new MOUSEINPUT { dx = dx, dy = dy, dwFlags = MOUSEEVENTF_MOVE } }
        };
        SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>());
    }

    public static void EmitClick(string action)
    {
        if (action.Equals("Double", StringComparison.OrdinalIgnoreCase))
        {
            for (int i = 0; i < 2; i++)
            {
                SendMouseButton("Left", true); Thread.Sleep(25); SendMouseButton("Left", false); Thread.Sleep(40);
            }
        }
        else
        {
            SendMouseButton(action, true); Thread.Sleep(25); SendMouseButton(action, false);
        }
    }
}
