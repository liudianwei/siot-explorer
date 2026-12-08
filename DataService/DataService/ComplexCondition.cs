using System;
using System.ComponentModel;

namespace DataService;

public sealed class ComplexCondition : ICondition, INotifyPropertyChanged
{
	public override string Value => Convert.ToString(_current.AlarmValue);

	public override AlarmType AlarmType => AlarmType.Complex;

	public event PropertyChangedEventHandler PropertyChanged;

	public ComplexCondition(int id, string source, string comment, float deadBand, int delay)
		: base(id, ConditionType.Absolute, source, comment, 0f, deadBand, delay)
	{
		_subConditions = new SubCondition[1]
		{
			new SubCondition(SubAlarmType.Dsc)
		};
	}

	protected override void OnActive(SubCondition condition, Storage value, DateTime timeStamp)
	{
		if (condition.SubAlarmType != ActiveSubCondition)
		{
			if (condition.SubAlarmType != _tempType)
			{
				_timeStamp = timeStamp;
				_tempType = condition.SubAlarmType;
			}
			if (_delay != 0 && !((timeStamp - _timeStamp).TotalMilliseconds > (double)_delay))
			{
				return;
			}
			if (ActiveSubCondition == SubAlarmType.None)
			{
				_active = true;
				_condLastActive = timeStamp;
			}
			_ack = false;
			ActiveSubCondition = condition.SubAlarmType;
			_current.Duration = timeStamp - SubCondLastActive;
			_current = new AlarmItem(timeStamp, condition.Message, true, ActiveSubCondition, condition.Severity, _id, _source);
			if (AlarmActive != null)
			{
				Delegate[] invocationList = AlarmActive.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					((AlarmEventHandler)invocationList[i]).BeginInvoke(this, _current, null, null);
				}
			}
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Value"));
			}
		}
		else if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs("Value"));
		}
	}

	protected override void OnInActive(Storage value)
	{
		if (ActiveSubCondition == SubAlarmType.None)
		{
			return;
		}
		_active = false;
		ActiveSubCondition = SubAlarmType.None;
		_current.Duration = DateTime.Now - SubCondLastActive;
		_current = new AlarmItem(DateTime.Now, "【" + _current.AlarmText + "】" + "Alarm Clear", false, SubAlarmType.None, Severity.Normal, _id, _source);
		if (AlarmActive != null)
		{
			Delegate[] invocationList = AlarmActive.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				((AlarmEventHandler)invocationList[i]).BeginInvoke(this, _current, null, null);
			}
		}
	}

	public Action SetFunction(Delegate tagChanged)
	{
		Func<bool> _func = tagChanged as Func<bool>;
		if (_func != null)
		{
			return () =>
			{
				if (_enable)
				{
					SubCondition condition = _subConditions[0];
					if (condition.IsEnabled && _func())
					{
						OnActive(condition, Storage.Empty, DateTime.Now);
					}
					else
					{
						OnInActive(Storage.Empty);
					}
				}
			};
		}
		return null;
	}

	public override void Dispose()
	{
		base.Dispose();
		PropertyChanged = null;
	}

	public override bool AddSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.Dsc)
		{
			_subConditions[0] = condition;
			return true;
		}
		return false;
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.Dsc)
		{
			_subConditions[0] = SubCondition.Empty;
			return true;
		}
		return false;
	}
}
