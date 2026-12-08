using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace SYC.CustomMessageBox;

public partial class SYCMessageBoxWindow : Window, IComponentConnector
{
	public string MessageBoxTitle { get; set; }

	public string MessageBoxText { get; set; }

	public Visibility OkButtonVisibility { get; set; }

	public Visibility CancelButtonVisibility { get; set; }

	public Visibility YesButtonVisibility { get; set; }

	public Visibility NoButtonVisibility { get; set; }

	public MessageBoxResult Result { get; set; }

	public SYCMessageBoxWindow()
	{
		InitializeComponent();
		double workWidth = SystemParameters.WorkArea.Width;
		double workHeight = SystemParameters.WorkArea.Height;
		Top = (workHeight - Height) / 2.0;
		Left = (workWidth - Width) / 2.0;
		DataContext = this;
		OkButtonVisibility = Visibility.Collapsed;
		CancelButtonVisibility = Visibility.Collapsed;
		YesButtonVisibility = Visibility.Collapsed;
		NoButtonVisibility = Visibility.Collapsed;
		iconbutton.Visibility = Visibility.Collapsed;
		Result = MessageBoxResult.None;
	}

	private void OkButton_Click(object sender, RoutedEventArgs e)
	{
		Result = MessageBoxResult.OK;
		Close();
	}

	private void YesButton_Click(object sender, RoutedEventArgs e)
	{
		Result = MessageBoxResult.Yes;
		Close();
	}

	private void NoButton_Click(object sender, RoutedEventArgs e)
	{
		Result = MessageBoxResult.No;
		Close();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		Result = MessageBoxResult.Cancel;
		Close();
	}

	public MessageBoxResult Show(string messageBoxText)
	{
		Topmost = true;
		MessageBoxTitle = "提示";
		MessageBoxText = messageBoxText;
		OkButton.Width = 312.0;
		OkButtonVisibility = Visibility.Visible;
		iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
		iconbutton.Visibility = Visibility.Visible;
		ShowDialog();
		return Result;
	}

	public MessageBoxResult Show(string messageBoxText, string caption)
	{
		Topmost = true;
		MessageBoxTitle = caption;
		MessageBoxText = messageBoxText;
		OkButton.Width = 312.0;
		OkButtonVisibility = Visibility.Visible;
		iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
		iconbutton.Visibility = Visibility.Visible;
		ShowDialog();
		return Result;
	}

	public MessageBoxResult Show(string messageBoxText, MessageBoxButton button)
	{
		Topmost = true;
		MessageBoxTitle = "提示";
		MessageBoxText = messageBoxText;
		JudgeButtonVisible(button);
		iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
		iconbutton.Visibility = Visibility.Visible;
		ShowDialog();
		return Result;
	}

	public MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button)
	{
		Topmost = true;
		MessageBoxTitle = caption;
		MessageBoxText = messageBoxText;
		JudgeButtonVisible(button);
		iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
		iconbutton.Visibility = Visibility.Visible;
		ShowDialog();
		return Result;
	}

	public MessageBoxResult Show(string messageBoxText, string messageBoxTitle, MessageBoxTextIcon messageBoxTextIcon)
	{
		Topmost = true;
		MessageBoxTitle = messageBoxTitle;
		MessageBoxText = messageBoxText;
		JudgeButtonVisible(MessageBoxButton.OK);
		switch (messageBoxTextIcon)
		{
		case MessageBoxTextIcon.Success:
			iconText.Source = new BitmapImage(new Uri("pack://application:,,,/SYC.CustomMessageBox;component/Image/Success.png"));
			iconText.Visibility = Visibility.Visible;
			break;
		case MessageBoxTextIcon.Fail:
			iconText.Source = new BitmapImage(new Uri("pack://application:,,,/SYC.CustomMessageBox;component/Image/Fail.png"));
			iconText.Visibility = Visibility.Visible;
			break;
		}
		ShowDialog();
		return Result;
	}

	public MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, MessageBoxImage iocn)
	{
		Topmost = true;
		MessageBoxTitle = caption;
		MessageBoxText = messageBoxText;
		JudgeButtonVisible(button);
		switch (iocn)
		{
		case MessageBoxImage.Question:
			iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Question.png"));
			iconbutton.Visibility = Visibility.Visible;
			break;
		case MessageBoxImage.Hand:
			iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Error.png"));
			iconbutton.Visibility = Visibility.Visible;
			break;
		case MessageBoxImage.Exclamation:
			iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
			iconbutton.Visibility = Visibility.Visible;
			break;
		case MessageBoxImage.None:
			iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
			iconbutton.Visibility = Visibility.Collapsed;
			break;
		default:
			iconbutton.Source = new BitmapImage(new Uri("pack://application:,,,/Image/Warning.png"));
			iconbutton.Visibility = Visibility.Visible;
			break;
		}
		ShowDialog();
		return Result;
	}

	public void JudgeButtonVisible(MessageBoxButton button)
	{
		switch (button)
		{
		case MessageBoxButton.OK:
			OkButton.Width = 312.0;
			OkButtonVisibility = Visibility.Visible;
			break;
		case MessageBoxButton.OKCancel:
			OkButton.Width = 158.0;
			CancelButton.Width = 158.0;
			OkButtonVisibility = Visibility.Visible;
			CancelButtonVisibility = Visibility.Visible;
			break;
		case MessageBoxButton.YesNo:
			YesButton.Width = 158.0;
			NoButton.Width = 158.0;
			YesButtonVisibility = Visibility.Visible;
			NoButtonVisibility = Visibility.Visible;
			break;
		case MessageBoxButton.YesNoCancel:
			YesButton.Width = 102.0;
			NoButton.Width = 102.0;
			CancelButton.Width = 102.0;
			YesButtonVisibility = Visibility.Visible;
			NoButtonVisibility = Visibility.Visible;
			CancelButtonVisibility = Visibility.Visible;
			break;
		default:
			OkButton.Width = 312.0;
			OkButtonVisibility = Visibility.Visible;
			break;
		}
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}
}
