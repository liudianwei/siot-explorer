using System;
using System.Drawing;
using System.Windows.Media;
using Chart.Model.Attributes;
using Newtonsoft.Json;

namespace Chart.Model.Identity;

[Serializable]
public class ChartYAxis : NormalAxis, ICountable<int>
{
	public static readonly ColorEntity DefaultColor = System.Drawing.Color.FromArgb(255, 51, 51, 51);

	private bool adaptive;

	private float? max;

	private float? min;

	private string unit;

	private string name;

	private int no;

	[JsonIgnore]
	[NotMonitor]
	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			RaisePropertyChanged(ref name, value, "Name");
		}
	}

	public string Unit
	{
		get
		{
			return unit;
		}
		set
		{
			RaisePropertyChanged(ref unit, value, "Unit");
		}
	}

	[SpecificToken("ClearOnDefault")]
	public float? Min
	{
		get
		{
			return min;
		}
		set
		{
			RaisePropertyChanged(ref min, value, "Min");
		}
	}

	[SpecificToken("ClearOnDefault")]
	public float? Max
	{
		get
		{
			return max;
		}
		set
		{
			RaisePropertyChanged(ref max, value, "Max");
		}
	}

	public bool Adaptive
	{
		get
		{
			return adaptive;
		}
		set
		{
			if (adaptive != value)
			{
				RaisePropertyChanged(ref adaptive, value, "Adaptive");
			}
		}
	}

	public ChartYAxis()
	{
		Color = Colors.Black;
		FontSize = 14;
		Adaptive = true;
		Color = DefaultColor;
	}
}
