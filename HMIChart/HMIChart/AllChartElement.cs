using System.Collections.Generic;
using Chart.Bar.Data;
using Chart.Dashboard.Data;
using Chart.Line.Data;
using Chart.LineBar.Data;
using Chart.Pie.Data;

namespace HMIChart;

public class AllChartElement
{
	public double ViewHeight { get; set; } = 952.0;

	public double ViewWidth { get; set; } = 1920.0;

	public List<DashboardChartElement> Dashboards { get; set; }

	public List<LineChartElement> Lines { get; set; }

	public List<BarChartElement> Bars { get; set; }

	public List<LineBarChartElement> LineBars { get; set; }

	public List<PieChartElement> Pies { get; set; }

	public Dictionary<string, int> ZIndexs { get; set; }
}
