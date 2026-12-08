namespace DataService;

public sealed class ROCAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.ROC;

	public ROCAlarm(int id, string souce, string comment, float deadBand = 0f, int delay = 0)
		: base(id, ConditionType.Percent, souce, comment, 0f, deadBand, delay)
	{
		_subConditions = new SubCondition[2]
		{
			new SubCondition(SubAlarmType.MajROC),
			new SubCondition(SubAlarmType.MinROC)
		};
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (!_enable)
		{
			return;
		}
		float value = (float)((double)(_tag.ScaleToValue(e.NewValue) - e.OldValue.Float) / (e.NewTimeStamp - e.OldTimeStamp).TotalMilliseconds);
		for (int i = 0; i < _subConditions.Length; i++)
		{
			if (_subConditions[i].IsEnabled)
			{
				SubCondition condition = _subConditions[i];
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
		}
		OnInActive(e.NewValue);
	}

	public override bool AddSubCondition(SubCondition condition)
	{
		switch (condition.SubAlarmType)
		{
		case SubAlarmType.MajROC:
			_subConditions[0] = condition;
			return true;
		case SubAlarmType.MinROC:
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
		case SubAlarmType.MajROC:
			_subConditions[0] = SubCondition.Empty;
			return true;
		case SubAlarmType.MinROC:
			_subConditions[1] = SubCondition.Empty;
			return true;
		default:
			return false;
		}
	}
}
