using System;

namespace Chart.Model.Identity;

[Serializable]
public class AxisChartYAxis : ChartYAxis
{
	private bool showSeparator;

	public bool ShowSeparator
	{
		get
		{
			return showSeparator;
		}
		set
		{
			RaisePropertyChanged(ref showSeparator, value, "ShowSeparator");
		}
	}

	public AxisChartYAxis()
	{
		ShowSeparator = true;
	}
}
