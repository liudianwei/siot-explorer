using System;

namespace DataService;

public sealed class WordDigitAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.WordDsc;

	public WordDigitAlarm(int id, string source = null, string comment = null, int delay = 0)
		: base(id, ConditionType.Absolute, source, comment, 0f, 0f, delay)
	{
		_subConditions = new SubCondition[16];
		for (int i = 0; i < 16; i++)
		{
			_subConditions[i].SubAlarmType = SubAlarmType.Dsc;
			_subConditions[i].Threshold = i;
		}
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (!_enable)
		{
			return;
		}
		short newvalue = e.NewValue.Int16;
		short oldvlaue = e.OldValue.Int16;
		if (newvalue == 0 && oldvlaue != 0)
		{
			OnInActive(e.NewValue);
			return;
		}
		for (short i = 0; i < _subConditions.Length; i++)
		{
			SubCondition condition = _subConditions[i];
			if (condition.IsEnabled)
			{
				int num = 1 << (int)i;
				int newval = num & newvalue;
				int oldval = num & oldvlaue;
				if (newval != 0 && oldval == 0)
				{
					OnActive(condition, new Storage
					{
						Int16 = i
					}, e.NewTimeStamp);
				}
			}
		}
	}

	public override bool AddSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.Dsc)
		{
			int index = (int)condition.Threshold;
			if (index >= 0 && index < 16)
			{
				_subConditions[index] = condition;
			}
			return true;
		}
		return false;
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.Dsc)
		{
			int index = (int)condition.Threshold;
			if (index >= 0 && index < 16)
			{
				_subConditions[index] = SubCondition.Empty;
			}
			return true;
		}
		return false;
	}

	protected override void OnActive(SubCondition condition, Storage value, DateTime timeStamp)
	{
		if (ActiveSubCondition == SubAlarmType.None)
		{
			_active = true;
			_condLastActive = timeStamp;
		}
		_ack = false;
		ActiveSubCondition = condition.SubAlarmType;
		_current = new AlarmItem(timeStamp, condition.Message, value.Int16, ActiveSubCondition, condition.Severity, _id, _source);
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

	protected override void OnInActive(Storage value)
	{
		if (ActiveSubCondition == SubAlarmType.None)
		{
			return;
		}
		_active = false;
		ActiveSubCondition = SubAlarmType.None;
		_current.Duration = DateTime.Now - LastActive;
		_current = new AlarmItem(DateTime.Now, "【" + Comment + "】" + "Alarm Clear", 0, SubAlarmType.None, Severity.Normal, _id, _source);
		if (AlarmActive != null)
		{
			Delegate[] invocationList = AlarmActive.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				((AlarmEventHandler)invocationList[i]).BeginInvoke(this, _current, null, null);
			}
		}
	}
}
