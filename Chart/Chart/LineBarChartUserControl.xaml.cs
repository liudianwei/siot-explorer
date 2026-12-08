using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CefSharp;
using CefSharp.Wpf;
using SYC.LogToFile;

namespace Chart;

public partial class LineBarChartUserControl : UserControl, IDisposable, IJsInvokable, IComponentConnector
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

	public LineBarChartUserControl()
		: this(ChartDefaultConstants.LineBarChartPath)
	{
	}

	public LineBarChartUserControl(string targetPath)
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
			}
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
		finally
		{
			ChromBrowser.Address = targetPath;
		}
		Unloaded += LineBarChartUserControl_Unloaded;
	}

	public void LineBarChartUserControl_Unloaded(object sender, RoutedEventArgs e)
	{
		Dispose();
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
