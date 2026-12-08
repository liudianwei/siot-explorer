namespace DataService;

public sealed class DevAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.Dev;

	public DevAlarm(int id, ConditionType conditionType, string source, string comment, float para, float deadBand = 0f, int delay = 0)
		: base(id, conditionType, source, comment, para, deadBand, delay)
	{
		_subConditions = new SubCondition[2]
		{
			new SubCondition(SubAlarmType.MajDev),
			new SubCondition(SubAlarmType.MinDev)
		};
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (!_enable)
		{
			return;
		}
		float value = _tag.ScaleToValue(e.NewValue) - _para;
		for (int i = 0; i < _subConditions.Length; i++)
		{
			if (_subConditions[i].IsEnabled)
			{
				SubCondition condition = _subConditions[i];
				if (value > ((_conditionType == ConditionType.Absolute) ? condition.Threshold : (_para * condition.Threshold)))
				{
					OnActive(condition, e.NewValue, e.NewTimeStamp);
					return;
				}
				if (_deadBand > 0f && ActiveSubCondition == condition.SubAlarmType && ((_conditionType == ConditionType.Absolute && value > condition.Threshold - _deadBand) || (_conditionType == ConditionType.Percent && value > _para * (condition.Threshold - _deadBand))))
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
		case SubAlarmType.MajDev:
			_subConditions[0] = condition;
			return true;
		case SubAlarmType.MinDev:
			_subConditions[1] = condition;
			return true;
		default:
			return false;
		}
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		switch (condition.SubAlarmType)
		{
		case SubAlarmType.MajDev:
			_subConditions[0] = SubCondition.Empty;
			return true;
		case SubAlarmType.MinDev:
			_subConditions[1] = SubCondition.Empty;
			return true;
		default:
			return false;
		}
	}
}
