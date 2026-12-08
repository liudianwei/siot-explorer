using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using SYC.LogToFile;

namespace SYC.ProgressBar;

public partial class SYCProgressBarWindow : Window, IComponentConnector
{
	private Func<bool> doAction;

	public static readonly DependencyProperty TipTextProperty = DependencyProperty.Register("TipText", typeof(string), typeof(SYCProgressBarWindow), new PropertyMetadata("操作进行中..."));

	public static readonly DependencyProperty WindowWidthProperty = DependencyProperty.Register("WindowWidth", typeof(double), typeof(SYCProgressBarWindow), new PropertyMetadata(418.0));

	public static readonly DependencyProperty WindowHeightProperty = DependencyProperty.Register("WindowHeight", typeof(double), typeof(SYCProgressBarWindow), new PropertyMetadata(191.0));

	public string TipText
	{
		get
		{
			return (string)GetValue(TipTextProperty);
		}
		set
		{
			SetValue(TipTextProperty, value);
		}
	}

	public double WindowWidth
	{
		get
		{
			return (double)GetValue(WindowWidthProperty);
		}
		set
		{
			SetValue(WindowWidthProperty, value);
		}
	}

	public double WindowHeight
	{
		get
		{
			return (double)GetValue(WindowHeightProperty);
		}
		set
		{
			SetValue(WindowHeightProperty, value);
		}
	}

	public SYCProgressBarWindow()
	{
		InitializeComponent();
		DataContext = this;
	}

	public SYCProgressBarWindow(Func<bool> argAction)
	{
		InitializeComponent();
		DataContext = this;
		doAction = argAction;
	}

	public SYCProgressBarWindow(Func<bool> argAction, string argTipText)
	{
		InitializeComponent();
		DataContext = this;
		TipText = argTipText;
		doAction = argAction;
	}

	public SYCProgressBarWindow(Func<bool> argAction, double argWindowWidth, double argWindowHeight)
	{
		InitializeComponent();
		DataContext = this;
		WindowHeight = argWindowHeight;
		WindowWidth = argWindowWidth;
		doAction = argAction;
	}

	public SYCProgressBarWindow(Func<bool> argAction, double argWindowWidth, double argWindowHeight, string argTipText)
	{
		InitializeComponent();
		DataContext = this;
		WindowHeight = argWindowHeight;
		WindowWidth = argWindowWidth;
		TipText = argTipText;
		doAction = argAction;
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
				catch (Exception message)
				{
					SYCLog.Error(message);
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
}
