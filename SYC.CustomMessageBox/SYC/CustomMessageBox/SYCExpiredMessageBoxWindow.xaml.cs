using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SYC.CustomMessageBox;

public partial class SYCExpiredMessageBoxWindow : Window, IComponentConnector
{
	public string MessageBoxTitle { get; set; }

	public string MessageBoxStartText { get; set; }

	public string MessageBoxMiddleText { get; set; }

	public string MessageBoxEndText { get; set; }

	public MessageBoxResult Result { get; set; }

	public SYCExpiredMessageBoxWindow()
	{
		InitializeComponent();
		double workWidth = SystemParameters.WorkArea.Width;
		double workHeight = SystemParameters.WorkArea.Height;
		Top = (workHeight - Height) / 2.0;
		Left = (workWidth - Width) / 2.0;
		DataContext = this;
		Result = MessageBoxResult.None;
	}

	private void OKButton_Click(object sender, RoutedEventArgs e)
	{
		Result = MessageBoxResult.OK;
		Close();
	}

	public MessageBoxResult Show(string messageBoxTitle, string messageBoxStartText, string messageBoxMiddleText, string messageBoxEndText)
	{
		Topmost = true;
		MessageBoxTitle = messageBoxTitle;
		MessageBoxStartText = messageBoxStartText;
		MessageBoxMiddleText = messageBoxMiddleText;
		MessageBoxEndText = messageBoxEndText;
		ShowDialog();
		return Result;
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}
}
