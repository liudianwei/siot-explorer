using System;
using Chart.Model;

namespace ProductFlow.Settings;

[Serializable]
public class ConversionScale : NotifyableObject
{
	public ScaleValue Source { get; }

	public ScaleValue Target { get; }

	public double? Coefficient
	{
		get
		{
			if (Source.Value.Value != 0)
			{
				return (double)Target.Value.Value / (double)Source.Value.Value;
			}
			return null;
		}
	}

	public ConversionScale()
	{
		Source = new ScaleValue
		{
			Unit = ScaleUnits.Mm
		};
		Source.Value.Minimum = 1;
		Source.Value.Maximum = int.MaxValue;
		Source.Value.Value = 10;
		Target = new ScaleValue();
		Target.Value.Minimum = 1;
		Target.Value.Maximum = int.MaxValue;
		Target.Value.Value = 10;
	}
}
