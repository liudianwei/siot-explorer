using System;
using System.Drawing;
using Chart.Model.Attributes;
using Chart.Model.Identity;

namespace Chart.LineBar.Data;

[Serializable]
public class BarLabel : PointLabel
{
	private ColorEntity color = System.Drawing.Color.Black;

	[Redirect(new string[] { "color" })]
	[ColorDecorator]
	[ThrowupInnerChanged]
	public new ColorEntity Color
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
}
