using System.Windows;

namespace SYC.CustomMessageBox;

public class SYCExpiredMessageBox
{
	public static MessageBoxResult Show(string messageBoxTitle, string messageBoxStartText, string messageBoxMiddleText, string messageBoxEndText)
	{
		MessageBoxResult results = MessageBoxResult.None;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCExpiredMessageBoxWindow sYCExpiredMessageBoxWindow = new SYCExpiredMessageBoxWindow();
			results = sYCExpiredMessageBoxWindow.Show(messageBoxTitle, messageBoxStartText, messageBoxMiddleText, messageBoxEndText);
		});
		return results;
	}
}
