using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace SYCCustomControl;

public class ShellWindow : BaseWindow
{
	public static readonly DependencyProperty InfoImageProperty;

	public static readonly DependencyProperty InfoTextProperty;

	public static readonly DependencyProperty FunctionBarProperty;

	private const int GCL_HBRBACKGROUND = -10;

	private const int COLOR_WINDOW = 5;

	public ImageSource InfoImage
	{
		get
		{
			return (ImageSource)GetValue(InfoImageProperty);
		}
		set
		{
			SetValue(InfoImageProperty, value);
		}
	}

	public string InfoText
	{
		get
		{
			return (string)GetValue(InfoTextProperty);
		}
		set
		{
			SetValue(InfoTextProperty, value);
		}
	}

	public WindowTitleBar FunctionBar
	{
		get
		{
			return (WindowTitleBar)GetValue(FunctionBarProperty);
		}
		set
		{
			SetValue(FunctionBarProperty, value);
		}
	}

	static ShellWindow()
	{
		InfoImageProperty = DependencyProperty.Register("InfoImage", typeof(ImageSource), typeof(ShellWindow), new PropertyMetadata((object)null));
		InfoTextProperty = DependencyProperty.Register("InfoText", typeof(string), typeof(ShellWindow), new PropertyMetadata((object)null));
		FunctionBarProperty = DependencyProperty.Register("FunctionBar", typeof(WindowTitleBar), typeof(ShellWindow), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ShellWindow), new FrameworkPropertyMetadata(typeof(ShellWindow)));
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		SetClassLong(new WindowInteropHelper(this).EnsureHandle(), -10, GetSysColorBrush(5));
		base.OnSourceInitialized(e);
	}

	public static IntPtr SetClassLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
	{
		if (IntPtr.Size > 4)
		{
			return SetClassLongPtr64(hWnd, nIndex, dwNewLong);
		}
		return new IntPtr(SetClassLongPtr32(hWnd, nIndex, (uint)dwNewLong.ToInt32()));
	}

	[DllImport("user32.dll", EntryPoint = "SetClassLong")]
	public static extern uint SetClassLongPtr32(IntPtr hWnd, int nIndex, uint dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetClassLongPtr")]
	public static extern IntPtr SetClassLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll")]
	private static extern IntPtr GetSysColorBrush(int nIndex);
}
