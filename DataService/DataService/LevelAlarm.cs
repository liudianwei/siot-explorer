namespace DataService;

public sealed class LevelAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.Level;

	public LevelAlarm(int id, string source, string comment, float deadBand = 0f, int delay = 0)
		: base(id, ConditionType.Absolute, source, comment, 0f, deadBand, delay)
	{
		_subConditions = new SubCondition[4]
		{
			new SubCondition(SubAlarmType.HiHi),
			new SubCondition(SubAlarmType.High),
			new SubCondition(SubAlarmType.LoLo),
			new SubCondition(SubAlarmType.Low)
		};
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (!_enable)
		{
			return;
		}
		float value = _tag.ScaleToValue(e.NewValue);
		for (int i = 0; i < _subConditions.Length; i++)
		{
			if (!_subConditions[i].IsEnabled)
			{
				continue;
			}
			SubCondition condition = _subConditions[i];
			if (i < 2)
			{
				if (value > condition.Threshold)
				{
					OnActive(condition, e.NewValue, e.NewTimeStamp);
					return;
				}
				if (_deadBand > 0f && ActiveSubCondition == condition.SubAlarmType && value > condition.Threshold - _deadBand)
				{
					return;
				}
			}
			else
			{
				if (value < condition.Threshold)
				{
					OnActive(condition, e.NewValue, e.NewTimeStamp);
					return;
				}
				if (_deadBand > 0f && ActiveSubCondition == condition.SubAlarmType && value > condition.Threshold + _deadBand)
				{
					return;
				}
			}
		}
		OnInActive(e.NewValue);
	}

	public override bool AddSubCondition(SubCondition condition)
	{
		switch (condition.SubAlarmType)
		{
		case SubAlarmType.HiHi:
			_subConditions[0] = condition;
			return true;
		case SubAlarmType.High:
			_subConditions[1] = condition;
			return true;
		case SubAlarmType.LoLo:
			_subConditions[2] = condition;
			return true;
		case SubAlarmType.Low:
			_subConditions[3] = condition;
			return true;
		default:
			return false;
		}
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		switch (condition.SubAlarmType)
		{
		case SubAlarmType.HiHi:
			_subConditions[0] = SubCondition.Empty;
			return true;
		case SubAlarmType.High:
			_subConditions[1] = SubCondition.Empty;
			return true;
		case SubAlarmType.LoLo:
			_subConditions[2] = SubCondition.Empty;
			return true;
		case SubAlarmType.Low:
			_subConditions[3] = SubCondition.Empty;
			return true;
		default:
			return false;
		}
	}
}
