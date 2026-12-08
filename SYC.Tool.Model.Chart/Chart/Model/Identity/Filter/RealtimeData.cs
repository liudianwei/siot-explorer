using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class RealtimeData : NotifyableObject
{
	private uint recent;

	private XAxisSettings xAxisSetting;

	private TimeTypes timeType;

	private TimeSettings timeSetting;

	private ValueMethods valueMethod;

	[NotMonitor]
	public XAxisSettings XAxisSetting
	{
		get
		{
			return xAxisSetting;
		}
		set
		{
			RaisePropertyChanged(ref xAxisSetting, value, "XAxisSetting");
		}
	}

	[NotMonitor]
	public uint Recent
	{
		get
		{
			return recent;
		}
		set
		{
			RaisePropertyChanged(ref recent, value, "Recent");
		}
	}

	[NotMonitor]
	public TimeTypes TimeType
	{
		get
		{
			return timeType;
		}
		set
		{
			RaisePropertyChanged(ref timeType, value, "TimeType");
		}
	}

	[NotMonitor]
	public ValueMethods ValueMethod
	{
		get
		{
			return valueMethod;
		}
		set
		{
			RaisePropertyChanged(ref valueMethod, value, "ValueMethod");
		}
	}

	[NotMonitor]
	public TimeSettings TimeSetting
	{
		get
		{
			return timeSetting;
		}
		set
		{
			RaisePropertyChanged(ref timeSetting, value, "TimeSetting");
		}
	}

	public RealtimeData()
	{
		Recent = 10u;
		XAxisSetting = XAxisSettings.Time;
		TimeType = TimeTypes.Now;
		ValueMethod = ValueMethods.Sum;
	}
}
