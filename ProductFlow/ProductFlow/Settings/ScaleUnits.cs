using System;

namespace ProductFlow.Settings;

[Flags]
public enum ScaleUnits
{
	Px = 0,
	Mm = 1,
	Cm = 2,
	M = Mm | Cm
}
