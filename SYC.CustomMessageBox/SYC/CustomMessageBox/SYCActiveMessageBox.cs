using System.Windows;

namespace SYC.CustomMessageBox;

public class SYCActiveMessageBox
{
	public static ActiveMessageBoxResult Show()
	{
		ActiveMessageBoxResult results = ActiveMessageBoxResult.ToTrial;
		Application.Current.Dispatcher.Invoke(() =>
		{
			SYCActiveMessageBoxWindow sYCActiveMessageBoxWindow = new SYCActiveMessageBoxWindow();
			results = sYCActiveMessageBoxWindow.ShowTopmost();
		});
		return results;
	}
}
