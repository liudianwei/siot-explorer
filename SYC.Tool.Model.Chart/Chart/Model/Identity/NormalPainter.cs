using System;
using System.Windows.Media;
using Chart.Model.Attributes;

namespace Chart.Model.Identity;

[Serializable]
public class NormalPainter : NotifyableObject
{
	private ColorEntity color;

	private int fontSize;

	[Redirect(new string[] { "axisLabel", "fontSize" })]
	public virtual int FontSize
	{
		get
		{
			return fontSize;
		}
		set
		{
			RaisePropertyChanged(ref fontSize, value, "FontSize");
		}
	}

	[NotDeep]
	[Redirect(new string[] { "axisLabel", "color" })]
	[ColorDecorator]
	public virtual ColorEntity Color
	{
		get
		{
			return color;
		}
		set
		{
			RaisePropertyChanged(ref color, value, "Color");
		}
	}

	public NormalPainter()
	{
		Color = Colors.Black;
		FontSize = KnowConstCollections.TitleFontSizes[0];
	}
}
