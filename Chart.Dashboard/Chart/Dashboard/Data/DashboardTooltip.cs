using System;
using Chart.Model;
using Chart.Model.Attributes;

namespace Chart.Dashboard.Data;

[Serializable]
public class DashboardTooltip : NotifyableObject
{
	private bool axisLabelShow;

	private bool seriesDetailShow;

	private int axisLabelFontSize;

	private int seriesDetailFontSize;

	[Redirect(true, new string[] { "title", "textStyle", "fontSize" })]
	public int SeriesDetailFontSize
	{
		get
		{
			return seriesDetailFontSize;
		}
		set
		{
			RaisePropertyChanged(ref seriesDetailFontSize, value, "SeriesDetailFontSize");
		}
	}

	[Redirect(true, new string[] { "textStyle", "fontSize" })]
	public int AxisLabelFontSize
	{
		get
		{
			return axisLabelFontSize;
		}
		set
		{
			RaisePropertyChanged(ref axisLabelFontSize, value, "AxisLabelFontSize");
		}
	}

	public bool SeriesDetailShow
	{
		get
		{
			return seriesDetailShow;
		}
		set
		{
			RaisePropertyChanged(ref seriesDetailShow, value, "SeriesDetailShow");
		}
	}

	public bool AxisLabelShow
	{
		get
		{
			return axisLabelShow;
		}
		set
		{
			RaisePropertyChanged(ref axisLabelShow, value, "AxisLabelShow");
		}
	}
}
