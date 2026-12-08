using Chart.Model;

namespace Chart.Pip;

public class DataOptions : IDataOptions
{
	public string StatisticsDbName { get; set; }

	public string InfluxDbName { get; set; }

	public string ProjectPath { get; set; }
}
