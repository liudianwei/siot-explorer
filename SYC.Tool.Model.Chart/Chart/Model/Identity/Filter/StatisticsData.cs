using System;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class StatisticsData : NotifyableObject
{
	private XAxisSettings xAxisSetting;

	private TimeSettings timeSetting;

	private ShiftsTypes shiftsType;

	private ValueMethods valueMethod;

	private string shiftName;

	public string ShiftName
	{
		get
		{
			return shiftName;
		}
		set
		{
			RaisePropertyChanged(ref shiftName, value, "ShiftName");
		}
	}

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

	public ShiftsTypes ShiftsType
	{
		get
		{
			return shiftsType;
		}
		set
		{
			RaisePropertyChanged(ref shiftsType, value, "ShiftsType");
		}
	}

	public StatisticsData()
	{
		XAxisSetting = XAxisSettings.Time;
		TimeSetting = TimeSettings.Day;
		ShiftsType = ShiftsTypes.All;
		ValueMethod = ValueMethods.Sum;
	}
}
