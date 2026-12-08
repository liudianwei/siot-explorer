using System;

namespace ProductFlow.Flushing.Condition;

[Flags]
public enum TimeTypes
{
	Unknow = 0,
	Date = 1,
	Time = 2,
	DateTime = Date | Time
}
