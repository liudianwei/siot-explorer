using System;
using Chart.Model.Attributes;
using Chart.Model.Identity;

namespace Chart.Line.Data;

[Serializable]
public class LineVariable : VariableInfoBase<Guid>, IAxisRefable
{
	private bool smooth;

	private ContrastAxis currentAxis;

	[ThrowupInnerChanged]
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
	public DataTypes DataType { get; }

	public LineVariable()
	{
		DataType = DataTypes.Line;
		VariableName = "配置变量";
		CurrentAxis = new ContrastAxis(1, AxisTypes.Y);
	}
}
