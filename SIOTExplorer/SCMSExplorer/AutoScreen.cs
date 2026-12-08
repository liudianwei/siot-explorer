using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Stylet;

namespace SCMSExplorer;

public class AutoScreen : Screen
{
	protected Window MainWindow;

	public bool IsBusy
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsBusy");
			}
		}
	}

	public string BusyText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("BusyText");
			}
		}
	}

	public double WindowTop
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("WindowTop");
			}
		}
	}

	public double WindowLeft
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("WindowLeft");
			}
		}
	}

	public double WindowWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("WindowWidth");
			}
		}
	}

	public double WindowHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("WindowHeight");
			}
		}
	}

	public double TitleHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("TitleHeight");
			}
		}
	}

	public double ContentWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ContentWidth");
			}
		}
	}

	public double ContentHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ContentHeight");
			}
		}
	}

	public bool IsHiddenCloseButton
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsHiddenCloseButton");
			}
		}
	}

	protected override void OnViewLoaded()
	{
		base.OnViewLoaded();
		MainWindow = View as Window;
		if (!(View is Window) || !(View is Window window))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		double width = window.Width;
		double height = window.Height;
		double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
		double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
		if (width > primaryScreenWidth)
		{
			flag2 = true;
			WindowLeft = 0.0;
			WindowWidth = primaryScreenWidth;
			ContentWidth = primaryScreenWidth;
		}
		else
		{
			WindowLeft = (primaryScreenWidth - width) / 2.0;
			WindowWidth = width;
			ContentWidth = width;
		}
		if (height > primaryScreenHeight)
		{
			flag = true;
			WindowTop = 0.0;
			WindowHeight = primaryScreenHeight;
			ContentHeight = primaryScreenHeight - TitleHeight;
		}
		else
		{
			WindowTop = (primaryScreenHeight - height) / 2.0;
			WindowHeight = height;
			ContentHeight = height - TitleHeight;
		}
		window.Width = WindowWidth;
		window.Height = WindowHeight;
		window.Top = WindowTop;
		window.Left = WindowLeft;
		object obj = window.FindName("ContentScrollViewer");
		if (obj == null || !(obj is ScrollViewer scrollViewer))
		{
			return;
		}
		if (flag2 | flag)
		{
			if (flag2)
			{
				scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
			}
			if (flag)
			{
				scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
			}
		}
		else if (scrollViewer.Content is FrameworkElement frameworkElement)
		{
			scrollViewer.Height = frameworkElement.ActualHeight;
		}
	}

	public void Window_Loaded(object sender, RoutedEventArgs e)
	{
		MainWindow = sender as Window;
	}

	public void TextBox_Loaded(object sender, RoutedEventArgs e)
	{
		new TextBox();
		TextBox obj = sender as TextBox;
		obj.Focus();
		obj.SelectionStart = obj.Text.Length;
	}

	public void Window_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed && MainWindow != null)
		{
			MainWindow.DragMove();
		}
	}

	public virtual void MinWindow()
	{
		if (MainWindow != null)
		{
			MainWindow.WindowState = WindowState.Minimized;
		}
	}

	public virtual void MaxWindow()
	{
		if (MainWindow != null)
		{
			if (MainWindow.WindowState == WindowState.Maximized)
			{
				MainWindow.WindowState = WindowState.Normal;
			}
			else
			{
				MainWindow.WindowState = WindowState.Maximized;
			}
		}
	}

	public virtual void CloseWindow()
	{
		Close();
	}

	public virtual void Close()
	{
		RequestClose();
	}

	public override void RequestClose(bool? dialogResult = null)
	{
		Execute.OnUIThread(() =>
		{
			base.RequestClose(dialogResult);
		});
	}

	public bool? ShowDialog()
	{
		return StyletEnv.Instance.WindowManager.ShowDialog(this);
	}

	public void ShowWindow()
	{
		StyletEnv.Instance.WindowManager.ShowWindow(this);
	}

	public AutoScreen()
	{
		WindowWidth = 1920.0;
		WindowHeight = 1080.0;
		TitleHeight = 40.0;
	}
}
