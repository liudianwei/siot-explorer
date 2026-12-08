using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity;

[Serializable]
public class DrawContent : NotifyableObject
{
	private float? topMargin;

	private float? bottomMargin;

	private float? rightMargin;

	private float? leftMargin;

	[Redirect(new string[] { "left" })]
	public float? LeftMargin
	{
		get
		{
			return leftMargin;
		}
		set
		{
			RaisePropertyChanged(ref leftMargin, value, "LeftMargin");
		}
	}

	[Redirect(new string[] { "right" })]
	public float? RightMargin
	{
		get
		{
			return rightMargin;
		}
		set
		{
			RaisePropertyChanged(ref rightMargin, value, "RightMargin");
		}
	}

	[Redirect(new string[] { "bottom" })]
	public float? BottomMargin
	{
		get
		{
			return bottomMargin;
		}
		set
		{
			RaisePropertyChanged(ref bottomMargin, value, "BottomMargin");
		}
	}

	[Redirect(new string[] { "top" })]
	public float? TopMargin
	{
		get
		{
			return topMargin;
		}
		set
		{
			RaisePropertyChanged(ref topMargin, value, "TopMargin");
		}
	}

	public DrawContent()
	{
		TopMargin = 60f;
		BottomMargin = 55f;
		LeftMargin = 55f;
		RightMargin = 100f;
	}
}
