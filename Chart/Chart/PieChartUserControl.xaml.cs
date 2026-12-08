using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CefSharp;
using CefSharp.Wpf;

namespace Chart;

public partial class PieChartUserControl : UserControl, IDisposable, IJsInvokable, IComponentConnector
{
	public class CallbackObjectForJs
	{
		public Action action;

		public CallbackObjectForJs(Action argAction)
		{
			action = argAction;
		}

		public void getChartData(IJavascriptCallback success)
		{
			action?.Invoke();
		}
	}

	private JsInvoker jsInvoker;

	public JsInvoker JsInvoker
	{
		get
		{
			return jsInvoker;
		}
		set
		{
			if (jsInvoker != null)
			{
				jsInvoker.Received -= JsInvoker_Received;
			}
			jsInvoker = value;
			if (value != null)
			{
				jsInvoker.Received += JsInvoker_Received;
			}
		}
	}

	private void JsInvoker_Received(JsInvokePackage obj)
	{
		if (obj != null)
		{
			ChromiumWebBrowser chromBrowser = ChromBrowser;
			if (chromBrowser != null)
			{
				WebBrowserExtensions.ExecuteScriptAsync((IWebBrowser)(object)chromBrowser, obj.Method, obj.Args);
			}
		}
	}

	public PieChartUserControl()
		: this(ChartDefaultConstants.PieChartPath)
	{
	}

	public PieChartUserControl(string targetPath)
	{
		InitializeComponent();
		try
		{
			if (!ChromBrowser.IsBrowserInitialized)
			{
				Action action = () =>
				{
					SetChartInitialized();
				};
				CefSharpSettings.LegacyJavascriptBindingEnabled = true;
				ChromBrowser.JavascriptObjectRepository.Register("jsObj", (object)new CallbackObjectForJs(action), true, (BindingOptions)null);
				ChromBrowser.Address = targetPath;
			}
		}
		catch (Exception)
		{
			_ = AppDomain.CurrentDomain.BaseDirectory;
			ChromBrowser.Address = targetPath;
		}
		Unloaded += (object o1, RoutedEventArgs e1) =>
		{
			Dispose();
		};
	}

	public void Dispose()
	{
		if (ChromBrowser != null)
		{
			ChromBrowser.Dispose();
			ChromBrowser = null;
		}
	}

	public void SetChartInitialized()
	{
		KeyDown += BarChartUserControl_KeyDown;
		JsInvoker?.LoadedAction?.Invoke();
	}

	private void BarChartUserControl_KeyDown(object sender, KeyEventArgs e)
	{
		if ((Keyboard.Modifiers & ModifierKeys.Control) != 0 && e.Key == Key.F12)
		{
			WebBrowserExtensions.ShowDevTools((IWebBrowser)(object)ChromBrowser, (IWindowInfo)null, 0, 0);
		}
	}
}
