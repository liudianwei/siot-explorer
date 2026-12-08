using System;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using ProtocalManagement;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer;

public partial class App : Application
{
	public bool IsGetUacFailed;

	public const string AppMutextName = "59FAA4A4CF2FB10E2AADBFC17996E2E6";

	private Mutex _singleMutex;

	protected override void OnStartup(StartupEventArgs e)
	{
		_singleMutex = new Mutex(initiallyOwned: true, "SIOTExplorer_59FAA4A4CF2FB10E2AADBFC17996E2E6", out var createdNew);
		if (!createdNew)
		{
			IPCChannel.Instance.SendMessage("ActiveMainWindow_59FAA4A4CF2FB10E2AADBFC17996E2E6");
			Environment.Exit(0);
			return;
		}
		ThreadPool.SetMinThreads(200, 200);
		FrameworkCompatibilityPreferences.KeepTextBoxDisplaySynchronizedWithTextProperty = false;
		Application.Current.DispatcherUnhandledException += App_OnDispatcherUnhandledException;
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		base.OnStartup(e);
		_ = ProtocalManagementHelper.Instance;
		if (IsGetUacFailed)
		{
			SYCMessageBox.Show("获取管理员权限失败，当前目录下需要提升权限确保程序正常运行！");
		}
	}

	private void App_OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		try
		{
			if (e == null || !(e.Exception is XamlParseException))
			{
				SYCLog.Error("UI线程全局异常", e.Exception);
				e.Handled = true;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("应用程序发生不可恢复的异常，将要退出", exception);
			SYCMessageBox.Show("应用程序发生不可恢复的异常，将要退出！", "错误", MessageBoxButton.OK, MessageBoxImage.Hand);
			Application.Current.Shutdown();
		}
	}

	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		try
		{
			if (e.ExceptionObject is Exception exception)
			{
				SYCLog.Error("非UI线程全局异常", exception);
			}
		}
		catch (Exception exception2)
		{
			SYCLog.Error("应用程序发生不可恢复的异常，将要退出", exception2);
			SYCMessageBox.Show("应用程序发生不可恢复的异常，将要退出！", "错误", MessageBoxButton.OK, MessageBoxImage.Hand);
			Application.Current.Shutdown();
		}
	}
}
