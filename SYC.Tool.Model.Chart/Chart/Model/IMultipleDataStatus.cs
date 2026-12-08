using Chart.Model.Identity.Filter;

namespace Chart.Model;

public interface IMultipleDataStatus : IMultipleDataElement
{
	ExternalData ExternalData { get; }

	RealtimeData RealtimeData { get; }

	HistoryData HistoryData { get; }

	StatisticsData StatisticsData { get; }
}
