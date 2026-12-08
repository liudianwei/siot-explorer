using System;

namespace ProductFlow;

[Flags]
public enum ProductFlowDirections
{
	Left = 0,
	Top = 1,
	Right = 2,
	Bottom = Top | Right
}
