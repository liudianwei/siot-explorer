using System;
using System.Windows.Media;
using Chart.Model.Attributes;
using Chart.Model.Identity;
using Newtonsoft.Json;

namespace Chart.LineBar.Data;

[Serializable]
public class LineBarVariable : VariableInfoBase<Guid>, IAxisRefable
{
	private DataTypes dataType;

	private bool smooth;

	private ContrastAxis currentAxis;

	private float barWidth;

	[JsonIgnore]
	public float BarWidth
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

	[NotDeep]
	public ContrastAxis CurrentAxis
	{
		get
		{
			return currentAxis;
		}
		set
		{
			RaisePropertyChanged(ref currentAxis, value, "CurrentAxis");
		}
	}

	[JsonIgnore]
	public bool Smooth
	{
		get
		{
			return smooth;
		}
		set
		{
			RaisePropertyChanged(ref smooth, value, "Smooth");
		}
	}

	[NotMonitor]
	public DataTypes DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			if (value == DataTypes.Line)
			{
				CurrentAxis = new ContrastAxis(2, AxisTypes.Y);
			}
			else
			{
				CurrentAxis = new ContrastAxis(1, AxisTypes.Y);
			}
			RaisePropertyChanged(ref dataType, value, "DataType");
			if (value == DataTypes.Line && BrushTypes != BrushTypes.Solid)
			{
				SetFromBrush(Brushes.Black);
			}
		}
	}

	public LineBarVariable()
	{
		DataType = DataTypes.Line;
		VariableName = "配置变量";
		BarWidth = 25f;
	}
}
