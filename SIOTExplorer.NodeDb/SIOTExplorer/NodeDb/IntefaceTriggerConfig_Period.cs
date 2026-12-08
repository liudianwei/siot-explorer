using System;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class IntefaceTriggerConfig_Period : NotifyPropertyChangedBase
{
	private string _startTime;

	private int _interval;

	private string _intervalStr;

	private string _unit;

	public string StartTime
	{
		get
		{
			return _startTime;
		}
		set
		{
			_startTime = value;
			OnPropertyChanged("StartTime");
		}
	}

	public int Interval
	{
		get
		{
			return _interval;
		}
		set
		{
			_interval = value;
			_intervalStr = _interval.ToString();
			OnPropertyChanged("Interval");
		}
	}

	[JsonIgnore]
	public string IntervalStr
	{
		get
		{
			return _intervalStr;
		}
		set
		{
			_intervalStr = value;
			OnPropertyChanged("IntervalStr");
		}
	}

	public string Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			_unit = value;
			OnPropertyChanged("Unit");
		}
	}

	public bool Validate(out string error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(StartTime))
		{
			error = "请输入起始时间";
			return false;
		}
		if (!DateTime.TryParse(StartTime, out var _))
		{
			error = "请输入正确的起始时间";
			return false;
		}
		if (!int.TryParse(IntervalStr, out _interval) || _interval <= 0)
		{
			error = "请输入间隔时间，且数值大于0";
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return $"{StartTime},{Interval}{Unit}";
	}
}
