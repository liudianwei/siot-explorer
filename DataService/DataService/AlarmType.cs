using System;

namespace DataService;

[Flags]
public enum AlarmType
{
	None = 0,
	Level = 1,
	Dev = 2,
	Dsc = 4,
	ROC = 8,
	Quality = 0x10,
	Complex = 0x20,
	WordDsc = 0x40
}
