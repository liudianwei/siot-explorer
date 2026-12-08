using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shell;

namespace SYCCustomControl;

public class BaseWindow : Window
{
	public static readonly DependencyProperty IsDragMoveEnabledProperty = DependencyProperty.Register("IsDragMoveEnabled", typeof(bool), typeof(BaseWindow), new PropertyMetadata(false, OnIsDragMoveEnabledChanged));

	private static readonly DependencyPropertyKey IsNonClientActivePropertyKey = DependencyProperty.RegisterReadOnly("IsNonClientActive", typeof(bool), typeof(BaseWindow), new FrameworkPropertyMetadata(false));

	public static readonly DependencyProperty IsNonClientActiveProperty = IsNonClientActivePropertyKey.DependencyProperty;

	public bool IsDragMoveEnabled
	{
		get
		{
			return (bool)GetValue(IsDragMoveEnabledProperty);
		}
		set
		{
			SetValue(IsDragMoveEnabledProperty, value);
		}
	}

	public bool IsNonClientActive => (bool)GetValue(IsNonClientActiveProperty);

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		if (SizeToContent == SizeToContent.WidthAndHeight && WindowChrome.GetWindowChrome(this) != null)
		{
			InvalidateMeasure();
		}
		HwndSource.FromHwnd(new WindowInteropHelper(this).Handle).AddHook(WndProc);
		ActiveCommands();
	}

	protected override void OnActivated(EventArgs e)
	{
		base.OnActivated(e);
		SetValue(IsNonClientActivePropertyKey, true);
	}

	protected override void OnDeactivated(EventArgs e)
	{
		base.OnDeactivated(e);
		SetValue(IsNonClientActivePropertyKey, false);
	}

	private static void OnIsDragMoveEnabledChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		bool flag = (bool)args.OldValue;
		bool newValue = (bool)args.NewValue;
		if (flag != newValue)
		{
			Window target = obj as Window;
			if (newValue)
			{
				target.MouseLeftButtonDown += OnWindowMouseLeftButtonDown;
			}
			else
			{
				target.MouseLeftButtonDown -= OnWindowMouseLeftButtonDown;
			}
		}
	}

	private static void OnWindowMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			(sender as Window).DragMove();
		}
	}

	private void ActiveCommands()
	{
		CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, CloseWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, MaximizeWindow, CanResizeWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, MinimizeWindow, CanMinimizeWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, RestoreWindow, CanResizeWindow));
		CommandBindings.Add(new CommandBinding(SystemCommands.ShowSystemMenuCommand, ShowSystemMenu));
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (msg == 134)
		{
			SetValue(value: wParam == new IntPtr(1), key: IsNonClientActivePropertyKey);
		}
		return IntPtr.Zero;
	}

	private void CloseWindow(object sender, ExecutedRoutedEventArgs e)
	{
		SystemCommands.CloseWindow(this);
	}

	private void MaximizeWindow(object sender, ExecutedRoutedEventArgs e)
	{
		WindowStyle = WindowStyle.None;
		SystemCommands.MaximizeWindow(this);
		e.Handled = true;
	}

	private void MinimizeWindow(object sender, ExecutedRoutedEventArgs e)
	{
		SystemCommands.MinimizeWindow(this);
		e.Handled = true;
	}

	private void RestoreWindow(object sender, ExecutedRoutedEventArgs e)
	{
		WindowStyle = WindowStyle.SingleBorderWindow;
		SystemCommands.RestoreWindow(this);
		e.Handled = true;
	}

	private void ShowSystemMenu(object sender, ExecutedRoutedEventArgs e)
	{
		SystemCommands.ShowSystemMenu(this, new Point(0.0, 0.0));
		e.Handled = true;
	}

	private void CanResizeWindow(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanResizeWithGrip;
	}

	private void CanMinimizeWindow(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ResizeMode != ResizeMode.NoResize;
	}
}
