using System;
using System.ComponentModel;

namespace DataService;

public class AlarmItem : IComparable<AlarmItem>, INotifyPropertyChanged
{
	private int _condiId;

	private Severity _severity;

	private SubAlarmType _alarmType;

	private DateTime _startTime;

	private TimeSpan _duration;

	private object _alarmValue;

	private string _alarmText;

	private string _source;

	public SubAlarmType SubAlarmType
	{
		get
		{
			return _alarmType;
		}
		set
		{
			_alarmType = value;
		}
	}

	public Severity Severity
	{
		get
		{
			return _severity;
		}
		set
		{
			_severity = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return _startTime;
		}
		set
		{
			_startTime = value;
		}
	}

	public int ConditionId
	{
		get
		{
			return _condiId;
		}
		set
		{
			_condiId = value;
		}
	}

	public TimeSpan Duration
	{
		get
		{
			return _duration;
		}
		set
		{
			_duration = value;
			OnPropertyChanged("Duration");
		}
	}

	public object AlarmValue
	{
		get
		{
			return _alarmValue;
		}
		set
		{
			_alarmValue = value;
		}
	}

	public string AlarmText
	{
		get
		{
			return _alarmText;
		}
		set
		{
			_alarmText = value;
		}
	}

	public string Source
	{
		get
		{
			return _source;
		}
		set
		{
			_source = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AlarmItem(DateTime time, string alarmText, object alarmValue, SubAlarmType type, Severity severity, int condId, string source)
	{
		_startTime = time;
		_alarmType = type;
		_alarmText = alarmText;
		_alarmValue = alarmValue;
		_severity = severity;
		_condiId = condId;
		_source = source;
	}

	public AlarmItem()
	{
		_startTime = DateTime.Now;
		_alarmType = SubAlarmType.None;
		_alarmText = string.Empty;
		_severity = Severity.Normal;
		_condiId = -1;
		_source = string.Empty;
	}

	public int CompareTo(AlarmItem other)
	{
		return _startTime.CompareTo(other._startTime);
	}

	private void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
