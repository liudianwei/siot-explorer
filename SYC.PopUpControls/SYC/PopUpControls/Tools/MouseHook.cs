using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SYC.PopUpControls.Tools;

internal class MouseHook
{
	private static IntPtr HookId = IntPtr.Zero;

	private static readonly Interop.HookProc Proc = HookCallback;

	private static int Count;

	public static event EventHandler<MouseHookEventArgs> StatusChanged;

	public static void Start()
	{
		if (HookId == IntPtr.Zero)
		{
			HookId = SetHook(Proc);
		}
		if (HookId != IntPtr.Zero)
		{
			Count++;
		}
	}

	public static void Stop()
	{
		Count--;
		if (Count < 1)
		{
			Interop.UnhookWindowsHookEx(HookId);
			HookId = IntPtr.Zero;
		}
	}

	private static IntPtr SetHook(Interop.HookProc proc)
	{
		ProcessModule curModule = Process.GetCurrentProcess().MainModule;
		if (curModule != null)
		{
			return Interop.SetWindowsHookEx(14, proc, Interop.GetModuleHandle(curModule.ModuleName), 0u);
		}
		return IntPtr.Zero;
	}

	private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
	{
		if (nCode < 0)
		{
			return Interop.CallNextHookEx(HookId, nCode, wParam, lParam);
		}
		Interop.MOUSEHOOKSTRUCT hookStruct = (Interop.MOUSEHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Interop.MOUSEHOOKSTRUCT));
		StatusChanged?.Invoke(null, new MouseHookEventArgs
		{
			MessageType = (MouseHookMessageType)(int)wParam,
			Point = new Interop.POINT(hookStruct.pt.X, hookStruct.pt.Y)
		});
		return Interop.CallNextHookEx(HookId, nCode, wParam, lParam);
	}
}
