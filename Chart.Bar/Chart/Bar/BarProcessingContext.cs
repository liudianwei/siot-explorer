using System;
using Chart.Bar.Data;
using Chart.Model.Datas;

namespace Chart.Bar;

[Serializable]
public class BarProcessingContext : ProcessingContext
{
	public BarChartElement Data { get; }

	public BarProcessingContext(BarChartElement data)
	{
		Data = data;
	}
}
