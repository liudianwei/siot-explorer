using System;
using System.Runtime.InteropServices;

namespace SYC.PopUpControls.Tools;

internal class Interop
{
	internal delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

	internal struct POINT(int x, int y)
	{
		public int X = x;

		public int Y = y;
	}

	internal enum HookType
	{
		WH_KEYBOARD_LL = 13,
		WH_MOUSE_LL
	}

	internal struct MOUSEHOOKSTRUCT
	{
		public POINT pt;

		public IntPtr hwnd;

		public uint wHitTestCode;

		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct ExternDll
	{
		public const string User32 = "user32.dll";

		public const string Gdi32 = "gdi32.dll";

		public const string Kernel32 = "kernel32.dll";
	}

	[DllImport("user32.dll")]
	internal static extern IntPtr GetDesktopWindow();

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern IntPtr GetWindowDC(IntPtr window);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	internal static extern bool GetCursorPos(out POINT pt);

	[DllImport("gdi32.dll", SetLastError = true)]
	internal static extern uint GetPixel(IntPtr dc, int x, int y);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern int ReleaseDC(IntPtr window, IntPtr dc);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool UnhookWindowsHookEx(IntPtr hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
}
