using System;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class AxisChartYAxisCollection : SortMonitorCollection<AxisChartYAxis, int>
{
	public AxisChartYAxisCollection()
	{
	}

	protected AxisChartYAxisCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
