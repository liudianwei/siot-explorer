using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Stylet;

namespace SCMSExplorer;

public class AutoUCScreen : Screen
{
	private bool _isFirstLoaded;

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

	protected override void OnInitialActivate()
	{
		base.OnInitialActivate();
	}

	protected override void OnViewLoaded()
	{
		base.OnViewLoaded();
		double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
		double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
		if (View is UserControl && View is UserControl userControl)
		{
			object obj = userControl.FindName("ContentScrollViewer");
			if (obj != null && obj is ScrollViewer scrollViewer)
			{
				FrameworkElement frameworkElement = scrollViewer.Content as FrameworkElement;
				if (primaryScreenWidth < 1920.0)
				{
					scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
				}
				else if (frameworkElement != null)
				{
					frameworkElement.Width = double.NaN;
				}
				if (frameworkElement != null)
				{
					frameworkElement.Height = primaryScreenHeight - 160.0;
				}
			}
		}
		if (!_isFirstLoaded)
		{
			_isFirstLoaded = true;
			OnInitialViewLoaded();
		}
	}

	protected virtual void OnInitialViewLoaded()
	{
	}

	public virtual void Close()
	{
		base.OnClose();
	}
}
