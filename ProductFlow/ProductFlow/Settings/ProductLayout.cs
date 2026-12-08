using System;
using Chart.Model;

namespace ProductFlow.Settings;

[Serializable]
public class ProductLayout : NotifyableObject
{
	public static readonly int MinRow = 1;

	public static readonly int MaxRow = int.MaxValue;

	public static readonly int MinColumn = 1;

	public static readonly int MaxColumn = int.MaxValue;

	public RangeValue<int> Row { get; }

	public RangeValue<int> Column { get; }

	public ProductLayout()
	{
		Row = new RangeValue<int>
		{
			Minimum = MinRow,
			Maximum = MaxRow
		};
		Column = new RangeValue<int>
		{
			Minimum = MinColumn,
			Maximum = MaxColumn
		};
	}
}
