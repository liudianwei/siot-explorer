using System;
using Chart.Model;

namespace ProductFlow.Settings;

[Serializable]
public class LayoutStartPoint : NotifyableObject
{
	public RangeValue<int> X { get; }

	public RangeValue<int> Y { get; }

	public LayoutStartPoint()
	{
		X = new RangeValue<int>();
		Y = new RangeValue<int>();
		X.Minimum = 0;
		X.Maximum = int.MaxValue;
		Y.Minimum = 0;
		Y.Maximum = int.MaxValue;
	}
}
