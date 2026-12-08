using System;

namespace DataService;

[Flags]
public enum ConditionState : byte
{
	Acked = 4,
	Actived = 2,
	Enabled = 1
}
