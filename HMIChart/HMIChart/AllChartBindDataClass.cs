using System.Collections.Generic;
using Chart.Dashboard.Data;

namespace HMIChart;

public class AllChartBindDataClass
{
	public List<DashboardChartElement> m_dashBoardChartBindData = new List<DashboardChartElement>();

	public List<BindPieData> m_pieChartBindData = new List<BindPieData>();

	public List<BindLineData> m_lineChartBindData = new List<BindLineData>();

	public List<BindColumnData> m_columnChartBindData = new List<BindColumnData>();

	public List<BindPolylineColumnData> m_polylinecolumnChartBindData = new List<BindPolylineColumnData>();

	public double ViewHeight { get; set; } = 952.0;

	public double ViewWidth { get; set; } = 1920.0;
}
