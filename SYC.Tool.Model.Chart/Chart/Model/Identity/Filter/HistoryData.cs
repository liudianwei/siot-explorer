using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class HistoryData : NotifyableObject
{
	private XAxisSettings xAxisSetting;

	private ValueMethods valueMethod;

	private float pre;

	public float Pre
	{
		get
		{
			return pre;
		}
		set
		{
			RaisePropertyChanged(ref pre, value, "Pre");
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
}
