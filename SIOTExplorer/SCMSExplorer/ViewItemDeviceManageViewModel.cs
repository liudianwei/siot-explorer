using System;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;
using Stylet;

namespace SCMSExplorer;

public class ViewItemDeviceManageViewModel : Screen
{
	public ImageSource ProjectImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ProjectImage");
			}
		}
	}

	public string ViewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ViewName");
			}
		}
	}

	public string NowTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NowTime");
			}
		}
	}

	public Canvas Canvas
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Canvas");
			}
		}
	}

	public ViewItemDeviceManageViewModel(View argView)
	{
		ViewName = argView.Name;
		Canvas = argView.Canvas;
		NowTime = DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss");
	}
}
