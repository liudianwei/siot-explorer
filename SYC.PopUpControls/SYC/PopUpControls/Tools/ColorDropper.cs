using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Resources;
using System.Windows.Threading;
using SYC.PopUpControls.View;

namespace SYC.PopUpControls.Tools;

public class ColorDropper
{
	private bool _cursorIsSetted;

	private Cursor _appCursor;

	private Cursor _dropperCursor;

	private Window _captureWindow;

	private readonly ColorPickerWindow _colorPicker;

	public ColorDropper(ColorPickerWindow colorPicker)
	{
		_colorPicker = colorPicker;
		_appCursor = Mouse.OverrideCursor;
	}

	public void Update(bool isShow)
	{
		if (isShow)
		{
			if (_dropperCursor == null)
			{
				StreamResourceInfo info = Application.GetResourceStream(new Uri("pack://application:,,,/SYC.PopUpControls;component/Resources/Images/dropper.cur"));
				if (info != null)
				{
					_dropperCursor = new Cursor(info.Stream);
				}
			}
			if (_dropperCursor != null)
			{
				_captureWindow = new CaptureWindow();
				MouseHook.Start();
				MouseHook.StatusChanged += MouseHook_StatusChanged;
			}
		}
		else
		{
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				_captureWindow?.Close();
				_captureWindow = null;
			}));
			Mouse.OverrideCursor = _appCursor;
			MouseHook.Stop();
			MouseHook.StatusChanged -= MouseHook_StatusChanged;
		}
	}

	private void MouseHook_StatusChanged(object sender, MouseHookEventArgs e)
	{
		if (_captureWindow == null)
		{
			UpdateCursor(isDropper: false);
			return;
		}
		UpdateCursor(isDropper: true);
		if (e.MessageType == MouseHookMessageType.LeftButtonUp)
		{
			UpdateCursor(isDropper: false);
			SolidColorBrush brush = new SolidColorBrush(GetColorAt(e.Point.X, e.Point.Y));
			_colorPicker.SelectedSolidColor = brush;
			_colorPicker.PART_ButtonDropper.IsChecked = false;
			Update(isShow: false);
		}
		else if (e.MessageType == MouseHookMessageType.RightButtonUp)
		{
			UpdateCursor(isDropper: false);
			_colorPicker.PART_ButtonDropper.IsChecked = false;
			Update(isShow: false);
		}
	}

	private void UpdateCursor(bool isDropper)
	{
		if (isDropper)
		{
			Mouse.Captured?.ReleaseMouseCapture();
			if (!_cursorIsSetted)
			{
				Mouse.OverrideCursor = _dropperCursor;
				_captureWindow.Owner = _colorPicker;
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
				{
					_captureWindow.Show();
				}));
				_cursorIsSetted = true;
			}
		}
		else if (_cursorIsSetted)
		{
			Mouse.OverrideCursor = _appCursor;
			_captureWindow.Visibility = Visibility.Hidden;
			_cursorIsSetted = false;
		}
	}

	public static Color GetColorAt(int x, int y)
	{
		IntPtr desktopWindow = Interop.GetDesktopWindow();
		IntPtr dc = Interop.GetWindowDC(desktopWindow);
		int a = (int)Interop.GetPixel(dc, x, y);
		Interop.ReleaseDC(desktopWindow, dc);
		return Color.FromArgb(byte.MaxValue, (byte)(a & 0xFF), (byte)((a >> 8) & 0xFF), (byte)((a >> 16) & 0xFF));
	}

	public static Color GetColorAtCursorPos()
	{
		if (Interop.GetCursorPos(out var cursorPos))
		{
			IntPtr desktopWindow = Interop.GetDesktopWindow();
			IntPtr dc = Interop.GetWindowDC(desktopWindow);
			int a = (int)Interop.GetPixel(dc, cursorPos.X, cursorPos.Y);
			Interop.ReleaseDC(desktopWindow, dc);
			return Color.FromArgb(byte.MaxValue, (byte)(a & 0xFF), (byte)((a >> 8) & 0xFF), (byte)((a >> 16) & 0xFF));
		}
		return default;
	}
}
