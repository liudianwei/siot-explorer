using System.Security;
using System.Windows;

namespace SYC.CustomMessageBox;

public class SYCMessageBox
{
	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText);
		});
		return results;
	}

	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText, string caption)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText, caption);
		});
		return results;
	}

	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText, MessageBoxButton button)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText, button);
		});
		return results;
	}

	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText, caption, button);
		});
		return results;
	}

	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText, string messageBoxTitle, MessageBoxTextIcon messageBoxTextIcon)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText, messageBoxTitle, messageBoxTextIcon);
		});
		return results;
	}

	[SecurityCritical]
	public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage icon)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCMessageBoxWindow sYCMessageBoxWindow = new SYCMessageBoxWindow();
			results = sYCMessageBoxWindow.Show(messageBoxText, caption, button, icon);
		});
		return results;
	}
}
