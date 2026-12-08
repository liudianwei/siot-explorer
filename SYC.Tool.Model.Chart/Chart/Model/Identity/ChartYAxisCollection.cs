using System;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class ChartYAxisCollection : SortMonitorCollection<ChartYAxis, int>
{
	public ChartYAxisCollection()
	{
	}

	protected ChartYAxisCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
