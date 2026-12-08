using System;
using Chart.Model.Attributes;
using Chart.Model.Identity.Filter;

namespace Chart.Model.Identity;

[Serializable]
public class MultipleDataStatusChart<TVariable, TId> : ChartElement<TVariable, TId>, IMultipleDataStatus, IMultipleDataElement where TVariable : VariableInfoBase<TId>
{
	[NotDeep]
	[NotMonitor]
	public ExternalData ExternalData { get; }

	[NotDeep]
	[NotMonitor]
	public RealtimeData RealtimeData { get; }

	[NotDeep]
	[NotMonitor]
	public HistoryData HistoryData { get; }

	[NotDeep]
	[NotMonitor]
	public StatisticsData StatisticsData { get; }

	public MultipleDataStatusChart()
	{
		ExternalData = new ExternalData();
		RealtimeData = new RealtimeData();
		HistoryData = new HistoryData();
		StatisticsData = new StatisticsData();
	}

	public override void Subject()
	{
		base.Subject();
		ExternalData.FilterSettingItems.Subject();
	}

	public override void Close()
	{
		base.Close();
		ExternalData.FilterSettingItems.Dispose();
	}
}
