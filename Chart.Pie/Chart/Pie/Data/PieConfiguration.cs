using System;
using Chart.Model;

namespace Chart.Pie.Data;

[Serializable]
public class PieConfiguration : NotifyableObject
{
	private string inRadius;

	private string outRadius;

	private string unit;

	public string InRadius
	{
		get
		{
			return inRadius;
		}
		set
		{
			RaisePropertyChanged(ref inRadius, value, "InRadius");
		}
	}

	public string OutRadius
	{
		get
		{
			return outRadius;
		}
		set
		{
			RaisePropertyChanged(ref outRadius, value, "OutRadius");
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

	public PieConfiguration()
	{
		InRadius = "30%";
		OutRadius = "55%";
	}
}
