using System;
using Chart.Dashboard.Data;
using Chart.Model.Datas;

namespace Chart.Dashboard;

[Serializable]
public class DashboardProcessingContext : ProcessingContext
{
	public DashboardChartElement ChartElement { get; }

	public DashboardProcessingContext(DashboardChartElement element)
	{
		ChartElement = element;
	}
}
