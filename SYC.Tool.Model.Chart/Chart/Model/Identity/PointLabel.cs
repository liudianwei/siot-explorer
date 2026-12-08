using System;
using System.Drawing;
using Chart.Model.Attributes;

namespace Chart.Model.Identity;

[Serializable]
public class PointLabel : NotifyableObject
{
	private bool show;

	private int fontSize;

	private ColorEntity color = System.Drawing.Color.Black;

	[Redirect(new string[] { "color" })]
	[ColorDecorator]
	[ThrowupInnerChanged]
	public ColorEntity Color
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

	[Redirect(new string[] { "fontSize" })]
	public int FontSize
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

	[Redirect(new string[] { "show" })]
	public bool Show
	{
		get
		{
			return show;
		}
		set
		{
			RaisePropertyChanged(ref show, value, "Show");
		}
	}

	public PointLabel()
	{
		Show = true;
		FontSize = 12;
	}
}
