using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SYC.ProgressBar;

public partial class SYCProgressMessageBoxWindow : Window, IComponentConnector
{
	private Func<bool> doAction;

	public string MessageBoxTitle { get; set; }

	public string MessageBoxText { get; set; }

	public MessageBoxResult Result { get; set; }

	public SYCProgressMessageBoxWindow()
	{
		InitializeComponent();
		DataContext = this;
	}

	public SYCProgressMessageBoxWindow(Func<bool> argAction)
	{
		InitializeComponent();
		DataContext = this;
		doAction = argAction;
	}

	public SYCProgressMessageBoxWindow(Func<bool> argAction, string argMessageBoxTitle)
	{
		InitializeComponent();
		DataContext = this;
		MessageBoxTitle = argMessageBoxTitle;
		doAction = argAction;
	}

	public SYCProgressMessageBoxWindow(Func<bool> argAction, string argMessageBoxTitle, string argMessageBoxText)
	{
		InitializeComponent();
		DataContext = this;
		MessageBoxTitle = argMessageBoxTitle;
		MessageBoxText = argMessageBoxText;
		doAction = argAction;
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (doAction != null)
		{
			Task.Factory.StartNew(() =>
			{
				bool results = false;
				try
				{
					results = doAction();
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
				Dispatcher.Invoke(() =>
				{
					DialogResult = results;
				});
			});
		}
		else
		{
			DialogResult = true;
		}
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}
}
