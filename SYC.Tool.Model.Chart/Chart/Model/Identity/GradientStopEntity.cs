using System;
using System.Drawing;

namespace Chart.Model.Identity;

[Serializable]
public class GradientStopEntity
{
	public ColorEntity Color { get; }

	public double Offset { get; }

	public GradientStopEntity(Color color, double offset)
		: this(new ColorEntity(color.R, color.G, color.B, color.A), offset)
	{
	}

	public GradientStopEntity(ColorEntity color, double offset)
	{
		Color = color;
		Offset = offset;
	}
}
