using System;
using System.Security;
using System.Windows;

namespace SYC.ProgressBar;

public static class SYCProgressMessageBox
{
	private static SYCProgressMessageBoxWindow pbw;

	private static object obj = new object();

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction)
	{
		lock (obj)
		{
			bool? results = null;
			Application.Current.Dispatcher.Invoke(() =>
			{
				pbw = new SYCProgressMessageBoxWindow(argAction);
				results = pbw.ShowDialog();
			});
			return results;
		}
	}

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction, string argMessageBoxTitle)
	{
		lock (obj)
		{
			bool? results = null;
			Application.Current.Dispatcher.Invoke(() =>
			{
				pbw = new SYCProgressMessageBoxWindow(argAction, argMessageBoxTitle);
				results = pbw.ShowDialog();
			});
			return results;
		}
	}

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction, string argMessageBoxTitle, string argMessageBoxText)
	{
		lock (obj)
		{
			bool? results = null;
			Application.Current.Dispatcher.Invoke(() =>
			{
				pbw = new SYCProgressMessageBoxWindow(argAction, argMessageBoxTitle, argMessageBoxText);
				results = pbw.ShowDialog();
			});
			return results;
		}
	}
}
