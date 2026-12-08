using System;
using System.IO;

namespace Chart;

public static class ChartDefaultConstants
{
	public static string ChartFolder = "chart";

	public static string BarChartName = "BarChart.html";

	public static string DashBoardChartName = "DashBoardChart.html";

	public static string LineBarChartName = "LineBarChart.html";

	public static string LineChartName = "LineChart.html";

	public static string PieChartName = "PieChart.html";

	public static string BarChartPath => GetChartFilePath(BarChartName);

	public static string LineChartPath => GetChartFilePath(LineChartName);

	public static string LineBarChartPath => GetChartFilePath(LineBarChartName);

	public static string PieChartPath => GetChartFilePath(PieChartName);

	public static string DashboardChartPath => GetChartFilePath(DashBoardChartName);

	public static string GetChartFilePath(string name)
	{
		return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ChartFolder, name);
	}

	public static string EnsureGetChartFilePath(string name)
	{
		string path = GetChartFilePath(name);
		if (!File.Exists(path))
		{
			throw new FileNotFoundException(path);
		}
		return path;
	}
}
