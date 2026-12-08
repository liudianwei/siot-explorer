using System;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace SCMSExplorer.Pages.Puppages.Inteface;

public partial class PopupWindow : Window, IComponentConnector
{
	private Timer timer = new Timer(2500.0);

	private static PopupWindow PopupWindowObj;

	private PopupWindow()
	{
		InitializeComponent();
		timer.Elapsed += timer_Elapsed;
		timer.Start();
	}

	private void timer_Elapsed(object sender, ElapsedEventArgs e)
	{
		timer.Stop();
		Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(() =>
		{
			Tag = true;
			Close();
		}));
	}

	private void ShowMessageInternal(string message, bool success)
	{
		timer.Stop();
		timer.Start();
		tb.Text = message;
		if (success)
		{
			tbIcon.Text = "✔";
			TextBlock textBlock = tb;
			Brush foreground = (tbIcon.Foreground = Brushes.Green);
			textBlock.Foreground = foreground;
		}
		else
		{
			tbIcon.Text = "✖";
			TextBlock textBlock2 = tb;
			Brush foreground = (tbIcon.Foreground = Brushes.Red);
			textBlock2.Foreground = foreground;
		}
	}

	public static void ShowMessage(Window owner, string message, bool success = false)
	{
		Application.Current.Dispatcher.BeginInvoke((Action)(() =>
		{
			if (PopupWindowObj == null || PopupWindowObj.Tag?.ToString() == true.ToString())
			{
				PopupWindowObj = new PopupWindow
				{
					Owner = owner
				};
				PopupWindowObj.ShowMessageInternal(message, success);
				PopupWindowObj.Show();
			}
			else
			{
				PopupWindowObj.ShowMessageInternal(message, success);
			}
		}), DispatcherPriority.Background);
	}
}
