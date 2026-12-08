using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip.Services;

namespace Chart.Pip;

public static class AnalogDataHelper
{
	public static IDataView GenData<TChart, TVariable, TId>(TChart chart) where TChart : ChartElement<TVariable, TId>, IMultipleDataStatus where TVariable : VariableInfoBase<TId>
	{
		Task<IDataView> tsk = GenDataAsync<TChart, TVariable, TId>(chart);
		Task.WaitAll(tsk);
		return tsk.Result;
	}

	public static Task<IDataView> GenDataAsync<TChart, TVariable, TId>(TChart chart, int? copy = null, int? max = null) where TChart : ChartElement<TVariable, TId>, IMultipleDataStatus where TVariable : VariableInfoBase<TId>
	{
		bool isTime = IsTime(chart);
		_ = chart.ExternalData.ExternalXAxisSettings.FirstOrDefault()?.Field;
		return GenData(chart.Variables, isTime ? XAxisSettings.Time : XAxisSettings.Variable, copy, max);
	}

	public static bool IsOrigin(IMultipleDataStatus ele)
	{
		if (ele.DataSource == DataSourceTypes.Statistic && ele.StatisticsData.XAxisSetting == XAxisSettings.Variable)
		{
			return ele.StatisticsData.ValueMethod == ValueMethods.Origin;
		}
		return false;
	}

	public static bool IsStatisticVariableOrigin(IMultipleDataStatus status)
	{
		if (status.DataSource == DataSourceTypes.Statistic && status.StatisticsData.XAxisSetting == XAxisSettings.Variable)
		{
			return status.StatisticsData.ValueMethod == ValueMethods.Origin;
		}
		return false;
	}

	public static bool IsTime(IMultipleDataStatus status)
	{
		bool isTime = true;
		switch (status.DataSource)
		{
		case DataSourceTypes.Realy:
			isTime = status.RealtimeData.XAxisSetting == XAxisSettings.Time;
			break;
		case DataSourceTypes.History:
			isTime = status.HistoryData.XAxisSetting == XAxisSettings.Time;
			break;
		case DataSourceTypes.Statistic:
			isTime = status.StatisticsData.XAxisSetting == XAxisSettings.Time;
			break;
		case DataSourceTypes.External:
			isTime = true;
			break;
		}
		return isTime;
	}

	public static async Task<IDataView> GenData(IEnumerable<VariableInfoBase> variables, XAxisSettings xaxSetting, int? copy = null, int? max = null)
	{
		int varCount = variables.Count();
		if (copy.HasValue)
		{
			varCount *= copy.Value;
			if (max.HasValue)
			{
				varCount = Math.Min(max.Value, varCount);
			}
		}
		AnalogDataProvider provider = new AnalogDataProvider
		{
			Max = 500.0,
			Min = 100.0,
			MaxRow = varCount,
			MinRow = varCount,
			YAxisSettings = variables.Select((VariableInfoBase v) => new AnalogYAxisSetting
			{
				DecimalDigit = v.ValueDigit,
				Name = v.VariableName
			}).ToArray(),
			AxisSetting = xaxSetting
		};
		List<string> xAxsis = variables.Select((VariableInfoBase x) => x.DimensionName).ToList();
		int idx = 0;
		while (xAxsis.Count <= varCount)
		{
			xAxsis.Add(xAxsis[idx % xAxsis.Count]);
		}
		provider.XAxisSettings = xAxsis.ToArray();
		return await provider.GetAsync();
	}

	public static IDataView GenView(float[,] datas)
	{
		DataView dv = new DataView();
		int rowCount = datas.GetLength(0);
		for (int i = 0; i < rowCount; i++)
		{
			DataRow row = new DataRow();
			int columCount = datas.GetLength(1);
			for (int j = 0; j < columCount; j++)
			{
				float data = datas[i, j];
				row.Add(StringValue.Empty, new StringValue((decimal)data));
			}
			dv.Add("文本" + (i + 1), row);
		}
		return dv;
	}
}
