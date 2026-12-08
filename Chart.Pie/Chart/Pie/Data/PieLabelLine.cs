using System;
using Chart.Model;

namespace Chart.Pie.Data;

[Serializable]
public class PieLabelLine : NotifyableObject
{
	private float length;

	private float length2;

	private bool show;

	public float Length
	{
		get
		{
			return length;
		}
		set
		{
			RaisePropertyChanged(ref length, value, "Length");
		}
	}

	public float Length2
	{
		get
		{
			return length2;
		}
		set
		{
			RaisePropertyChanged(ref length2, value, "Length2");
		}
	}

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

	public PieLabelLine()
	{
		Length = 10f;
		Length2 = 20f;
		Show = true;
	}
}
