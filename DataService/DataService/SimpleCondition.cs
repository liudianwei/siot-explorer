using System;
using System.ComponentModel;

namespace DataService;

public abstract class SimpleCondition : ICondition, INotifyPropertyChanged
{
	protected ITag _tag;

	public override string Value
	{
		get
		{
			if (_tag != null)
			{
				return _tag.ToString();
			}
			return null;
		}
	}

	public ITag Tag
	{
		get
		{
			return _tag;
		}
		set
		{
			if (_tag != null)
			{
				ITag tag = _tag;
				tag.ValueChanging = (ValueChangingEventHandler<Storage>)Delegate.Remove(tag.ValueChanging, new ValueChangingEventHandler<Storage>(CheckAlarm));
			}
			_tag = value;
			if (_tag != null)
			{
				ITag tag2 = _tag;
				tag2.ValueChanging = (ValueChangingEventHandler<Storage>)Delegate.Combine(tag2.ValueChanging, new ValueChangingEventHandler<Storage>(CheckAlarm));
			}
		}
	}

	public override AlarmType AlarmType => AlarmType.None;

	public event PropertyChangedEventHandler PropertyChanged;

	protected SimpleCondition(int id, ConditionType conditionType, string source, string comment, float para, float deadBand, int delay)
		: base(id, conditionType, source, comment, para, deadBand, delay)
	{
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
			_current = new AlarmItem(timeStamp, condition.Message, _tag.GetValue(value), ActiveSubCondition, condition.Severity, _id, _source);
			if (AlarmActive != null)
			{
				Delegate[] invocationList = AlarmActive.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					((AlarmEventHandler)invocationList[i]).BeginInvoke(this, _current, null, null);
				}
			}
			RaiseChanged("Value");
		}
		else
		{
			RaiseChanged("Value");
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
		_current = new AlarmItem(DateTime.Now, "【" + _current.AlarmText + "】" + "Alarm Clear", _tag.GetValue(value), SubAlarmType.None, Severity.Normal, _id, _source);
		if (AlarmActive != null)
		{
			Delegate[] invocationList = AlarmActive.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				((AlarmEventHandler)invocationList[i]).BeginInvoke(this, _current, null, null);
			}
		}
	}

	protected void RaiseChanged(string property)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		PropertyChanged = null;
		if (_tag != null)
		{
			ITag tag = _tag;
			tag.ValueChanging = (ValueChangingEventHandler<Storage>)Delegate.Remove(tag.ValueChanging, new ValueChangingEventHandler<Storage>(CheckAlarm));
		}
	}

	protected abstract void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e);

	public override bool AddSubCondition(SubCondition condition)
	{
		return true;
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		return true;
	}
}
