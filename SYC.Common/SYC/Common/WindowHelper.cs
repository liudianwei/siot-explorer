using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace SYC.Common;

public static class WindowHelper
{
	[DllImport("User32.dll")]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	public static IntPtr GetWindowHandle(Window w)
	{
		if (w == null)
		{
			return (IntPtr)0;
		}
		return new WindowInteropHelper(w).Handle;
	}
}
