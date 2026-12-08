using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace SYC.CustomMessageBox;

public partial class SYCActiveMessageBoxWindow : Window, IComponentConnector
{
	public ActiveMessageBoxResult Result { get; set; }

	public SYCActiveMessageBoxWindow()
	{
		InitializeComponent();
		double workWidth = SystemParameters.WorkArea.Width;
		double workHeight = SystemParameters.WorkArea.Height;
		Top = (workHeight - Height) / 2.0;
		Left = (workWidth - Width) / 2.0;
		DataContext = this;
		Result = ActiveMessageBoxResult.ToTrial;
	}

	private void ToTrialButton_Click(object sender, RoutedEventArgs e)
	{
		Result = ActiveMessageBoxResult.ToTrial;
		Close();
	}

	private void ToActive_Click(object sender, RoutedEventArgs e)
	{
		Result = ActiveMessageBoxResult.ToActive;
		Close();
	}

	public ActiveMessageBoxResult ShowTopmost()
	{
		Topmost = true;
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
