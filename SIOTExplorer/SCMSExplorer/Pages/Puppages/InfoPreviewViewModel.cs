using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class InfoPreviewViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public string InfoText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("InfoText");
			}
		}
	}

	public BitmapImage ImageSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ImageSource");
			}
		}
	}

	public string PicPath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("PicPath");
			}
		}
	}

	public InfoPreviewViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string picPath, string infoText)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		PicPath = picPath;
		InfoText = infoText;
		ImageSource = new BitmapImage(new Uri(picPath));
	}

	public void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		MainWindow.Close();
	}
}
