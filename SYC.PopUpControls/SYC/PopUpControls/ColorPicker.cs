using System;
using System.Windows;
using System.Windows.Media;
using SYC.PopUpControls.View;

namespace SYC.PopUpControls;

public class ColorPicker
{
	private ColorPickerWindow _view;

	public Brush SelectedBrush => _view.SelectedBrush;

	public event BrushChangedEventHandler BrushChanged;

	public event EventHandler Closed;

	public ColorPicker(Window parent = null)
	{
		_view = new ColorPickerWindow();
		_view.SelectedBrushChanged += OnBrushChanged;
		_view.Closed += OnClosed;
		if (parent != null)
		{
			_view.Owner = parent;
		}
	}

	public ColorPicker(bool initOnlySoildBrush, Window parent = null)
	{
		_view = new ColorPickerWindow(initOnlySoildBrush);
		_view.SelectedBrushChanged += OnBrushChanged;
		_view.Closed += OnClosed;
		if (parent != null)
		{
			_view.Owner = parent;
		}
	}

	public ColorPicker(Brush initBrush, Window parent = null)
	{
		_view = new ColorPickerWindow();
		_view.SelectedBrushChanged += OnBrushChanged;
		_view.Closed += OnClosed;
		if (parent != null)
		{
			_view.Owner = parent;
		}
		if (initBrush != null)
		{
			if (initBrush is SolidColorBrush)
			{
				_view.SetSolidColor((SolidColorBrush)initBrush);
			}
			else if (initBrush is LinearGradientBrush)
			{
				_view.SetLinerGradient((LinearGradientBrush)initBrush);
			}
		}
	}

	public ColorPicker(SolidColorBrush initColor, Window parent = null)
	{
		_view = new ColorPickerWindow(isOnlySolidColor: true);
		_view.SelectedBrushChanged += OnBrushChanged;
		_view.Closed += OnClosed;
		if (parent != null)
		{
			_view.Owner = parent;
		}
		if (initColor != null)
		{
			_view.SetSolidColor(initColor);
		}
	}

	~ColorPicker()
	{
		_view.Dispose();
	}

	public void Show()
	{
		_view.Show();
	}

	public bool? ShowDialog()
	{
		return _view.ShowDialog();
	}

	public static string GetSolidColorString()
	{
		ColorPickerWindow colorPicker = new ColorPickerWindow(isOnlySolidColor: true);
		colorPicker.ShowDialog();
		if (colorPicker.HasSelectedBrush)
		{
			return colorPicker.SelectedSolidColor.ToString();
		}
		return null;
	}

	public static void GetSolidColorString(string initColor, Action<string> UpdateColorMethod)
	{
		ColorPickerWindow colorPicker = new ColorPickerWindow(isOnlySolidColor: true);
		if (initColor != null)
		{
			colorPicker.SetSolidColor(new SolidColorBrush((Color)ColorConverter.ConvertFromString(initColor)));
		}
		colorPicker.SelectedBrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			UpdateColorMethod(e.Brush.ToString());
		};
		colorPicker.Show();
	}

	public static SolidColorBrush GetSolidColorBrush()
	{
		ColorPickerWindow colorPicker = new ColorPickerWindow(isOnlySolidColor: true);
		colorPicker.ShowDialog();
		if (colorPicker.HasSelectedBrush)
		{
			return colorPicker.SelectedSolidColor;
		}
		return null;
	}

	public static void GetBrush(Brush initColor, Action<Brush> updateColor)
	{
		ColorPickerWindow colorPicker = new ColorPickerWindow();
		if (initColor is SolidColorBrush)
		{
			colorPicker.SetSolidColor((SolidColorBrush)initColor);
		}
		else if (initColor is LinearGradientBrush)
		{
			colorPicker.SetLinerGradient((LinearGradientBrush)initColor);
		}
		colorPicker.SelectedBrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			updateColor(e.Brush);
		};
		colorPicker.Show();
	}

	public static void GetSolidColorBrush(Brush initColor, Action<SolidColorBrush> UpdateColorMethod)
	{
		ColorPickerWindow colorPicker = new ColorPickerWindow(isOnlySolidColor: true);
		if (initColor != null && initColor is SolidColorBrush)
		{
			colorPicker.SetSolidColor(initColor as SolidColorBrush);
		}
		colorPicker.SelectedBrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			UpdateColorMethod(e.Brush as SolidColorBrush);
		};
		colorPicker.Show();
	}

	private void OnBrushChanged(object sender, BrushChangedEventArgs e)
	{
		BrushChanged?.Invoke(this, e);
	}

	private void OnClosed(object sender, EventArgs e)
	{
		Closed?.Invoke(this, e);
	}
}
