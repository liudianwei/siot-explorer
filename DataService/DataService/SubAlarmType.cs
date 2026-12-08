using System;

namespace DataService;

[Flags]
public enum SubAlarmType
{
	None = 0,
	LoLo = 1,
	Low = 2,
	High = 4,
	HiHi = 8,
	MajDev = 0x10,
	MinDev = 0x20,
	Dsc = 0x40,
	BadPV = 0x80,
	MajROC = 0x100,
	MinROC = 0x200
}
