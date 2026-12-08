namespace Chart.Model;

public interface IDataOptions
{
	string StatisticsDbName { get; }

	string InfluxDbName { get; }

	string ProjectPath { get; }
}
