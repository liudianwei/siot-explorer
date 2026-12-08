using System;
using System.Security;
using System.Windows;

namespace SYC.ProgressBar;

public static class SYCProgressBar
{
	private static SYCProgressBarWindow pbw;

	private static object obj = new object();

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction)
	{
		bool? results = null;
		Application.Current.Dispatcher.Invoke(() =>
		{
			pbw = new SYCProgressBarWindow(argAction);
			results = pbw.ShowDialog();
		});
		return results;
	}

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction, string argTipText)
	{
		lock (obj)
		{
			bool? results = null;
			Application.Current.Dispatcher.Invoke(() =>
			{
				pbw = new SYCProgressBarWindow(argAction, argTipText);
				results = pbw.ShowDialog();
			});
			return results;
		}
	}

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction, double argWindowWidth, double argWindowHeight)
	{
		bool? results = null;
		Application.Current.Dispatcher.Invoke(() =>
		{
			pbw = new SYCProgressBarWindow(argAction, argWindowWidth, argWindowHeight);
			results = pbw.ShowDialog();
		});
		return results;
	}

	[SecurityCritical]
	public static bool? Show(Func<bool> argAction, double argWindowWidth, double argWindowHeight, string argTipText)
	{
		bool? results = null;
		Application.Current.Dispatcher.Invoke(() =>
		{
			pbw = new SYCProgressBarWindow(argAction, argWindowWidth, argWindowHeight, argTipText);
			results = pbw.ShowDialog();
		});
		return results;
	}
}
