using System;
using System.Windows;
using Chart.Model;

namespace ProductFlow.Settings;

[Serializable]
public class ProductInterval : NotifyableObject
{
	public RangeValue<int> RowInterval { get; }

	public RangeValue<int> ColumnInterval { get; }

	[field: NonSerialized]
	public event Action<ProductInterval> ValueChanged;

	public ProductInterval()
	{
		RowInterval = new RangeValue<int>();
		ColumnInterval = new RangeValue<int>();
		RowInterval.Maximum = int.MaxValue;
		ColumnInterval.Maximum = int.MaxValue;
		ColumnInterval.Minimum = 0;
		RowInterval.Minimum = 0;
		RowInterval.ValueChanged += RowInterval_ValueChanged;
		ColumnInterval.ValueChanged += ColumnInterval_ValueChanged;
	}

	private void ColumnInterval_ValueChanged(RangeValue<int> source, int oldValue, int newValue)
	{
		ValueChanged?.Invoke(this);
	}

	private void RowInterval_ValueChanged(RangeValue<int> source, int oldValue, int newValue)
	{
		ValueChanged?.Invoke(this);
	}

	public Thickness AsThickness()
	{
		return new Thickness(ColumnInterval.Value, RowInterval.Value, ColumnInterval.Value, RowInterval.Value);
	}
}
