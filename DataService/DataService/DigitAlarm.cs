namespace DataService;

public sealed class DigitAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.Dsc;

	public DigitAlarm(int id, string source = null, string comment = null, int delay = 0)
		: base(id, ConditionType.Absolute, source, comment, 0f, 0f, delay)
	{
		_subConditions = new SubCondition[1]
		{
			new SubCondition(SubAlarmType.Dsc)
		};
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (_enable)
		{
			SubCondition condition = _subConditions[0];
			if (condition.IsEnabled && e.NewValue.Boolean == condition.Threshold > 0f)
			{
				OnActive(condition, e.NewValue, e.NewTimeStamp);
			}
			else
			{
				OnInActive(e.NewValue);
			}
		}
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
