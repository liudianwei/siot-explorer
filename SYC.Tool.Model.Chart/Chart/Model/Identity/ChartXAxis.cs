using System;

namespace Chart.Model.Identity;

[Serializable]
public class ChartXAxis : NormalAxis
{
	public ChartXAxis()
	{
		Rotate = 325f;
		Offset = 5f;
		FontWeight = "400";
		SplitLine = false;
	}
}
