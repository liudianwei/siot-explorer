using System;
using System.Collections.Generic;

namespace DataService;

public interface IAlarmServer : IDisposable
{
	IEnumerable<AlarmItem> AlarmList { get; }

	IList<ICondition> ConditionList { get; }

	IList<ICondition> ActivedConditionList { get; }

	int DisableCondition(string sourceName, AlarmType type);

	int EnableCondition(string sourceName, AlarmType type);

	int RemoveConditon(string sourceName, AlarmType type);

	int RemoveConditons(string sourceName);

	int AckConditions(params ICondition[] conditions);

	IList<ICondition> QueryConditions(string sourceName);
}
