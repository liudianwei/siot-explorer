namespace DataService;

public sealed class QualitiesAlarm : SimpleCondition
{
	public override AlarmType AlarmType => AlarmType.Quality;

	public QualitiesAlarm(int id, string source, string comment, int delay = 0)
		: base(id, ConditionType.Absolute, source, comment, 0f, 0f, delay)
	{
		_subConditions = new SubCondition[1]
		{
			new SubCondition(SubAlarmType.BadPV)
		};
	}

	protected override void CheckAlarm(object sender, ValueChangingEventArgs<Storage> e)
	{
		if (!_enable)
		{
			return;
		}
		SubCondition condition = _subConditions[0];
		if (condition.IsEnabled)
		{
			if (e.Quality != QUALITIES.QUALITY_GOOD)
			{
				OnActive(condition, e.NewValue, e.NewTimeStamp);
			}
		}
		else
		{
			OnInActive(e.NewValue);
		}
	}

	public override bool AddSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.BadPV)
		{
			_subConditions[0] = condition;
			return true;
		}
		return false;
	}

	public override bool RemoveSubCondition(SubCondition condition)
	{
		if (condition.SubAlarmType == SubAlarmType.BadPV)
		{
			_subConditions[0] = SubCondition.Empty;
			return true;
		}
		return false;
	}
}
