using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity;

[Serializable]
public class AxisPointer : NotifyableObject
{
	public static readonly ColorEntity DefaultColor = new ColorEntity(153, 153, 153, byte.MaxValue);

	private ColorEntity color;

	private string type = "line";

	private string trigger;

	[Redirect(true, new string[] { "tooltip", "trigger" })]
	public string Trigger
	{
		get
		{
			return trigger;
		}
		set
		{
			RaisePropertyChanged(ref trigger, value, "Trigger");
		}
	}

	[Redirect(true, new string[] { "tooltip", "axisPointer", "type" })]
	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			RaisePropertyChanged(ref type, value, "Type");
		}
	}

	[Redirect(true, new string[] { "tooltip", "axisPointer", "crossStyle", "color" })]
	[ColorDecorator]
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

	public AxisPointer()
	{
		Color = DefaultColor;
		Trigger = "axis";
	}
}
