using System;
using Chart.Model.Attributes;
using Chart.Model.Identity;

namespace Chart.Bar.Data;

[Serializable]
public class BarVariable : VariableInfoBase<Guid>
{
	private float? barMaxWidth;

	private float? barWidth;

	public float? BarWidth
	{
		get
		{
			return barWidth;
		}
		set
		{
			RaisePropertyChanged(ref barWidth, value, "BarWidth");
		}
	}

	public float? BarMaxWidth
	{
		get
		{
			return barMaxWidth;
		}
		set
		{
			RaisePropertyChanged(ref barMaxWidth, value, "BarMaxWidth");
		}
	}

	[NotMonitor]
	public DataTypes DataType { get; }

	public BarVariable()
	{
		Id = Guid.NewGuid();
		DataType = DataTypes.Bar;
		BarMaxWidth = 25f;
		Unit = "%";
	}
}
