using System;
using System.Linq;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Model.Identity;

public static class ChartWithMultipleSourcesExtensions
{
	public const string influxTimeFormatter = "yyyy-MM-dd HH:mm:ss";

	public static DataStructTypes GetDataStructType(this IMultipleDataStatus obj)
	{
		switch (obj.DataSource)
		{
		case DataSourceTypes.Realy:
			if (obj.RealtimeData.XAxisSetting != XAxisSettings.Time)
			{
				return DataStructTypes.VariableToValue;
			}
			return DataStructTypes.TimeToValue;
		case DataSourceTypes.History:
			if (obj.HistoryData.XAxisSetting != XAxisSettings.Time)
			{
				return DataStructTypes.VariableToValue;
			}
			return DataStructTypes.TimeToValue;
		case DataSourceTypes.Statistic:
			if (obj.StatisticsData.XAxisSetting == XAxisSettings.Variable && obj.StatisticsData.ValueMethod == ValueMethods.Origin)
			{
				return DataStructTypes.TimeToValue;
			}
			if (obj.StatisticsData.XAxisSetting != XAxisSettings.Time)
			{
				return DataStructTypes.VariableToValue;
			}
			return DataStructTypes.TimeToValue;
		case DataSourceTypes.External:
			return DataStructTypes.TimeToValue;
		default:
			throw new NotSupportedException(obj.DataSource.ToString());
		}
	}

	public static string GetQLString(this IChartWithMultipleSources chart, IServiceProvider provider)
	{
		IDataOptions dataOptions = provider.GetService<IDataOptions>();
		if (dataOptions == null)
		{
			ThrowHelper.ThrowSerivceNotFound<IDataOptions>();
		}
		_ = string.Empty;
		string where = string.Empty;
		if (chart.DataSource == DataSourceTypes.Realy)
		{
			if (!KnowFilterSettings.TimeSettingToUnits.ContainsKey(chart.RealtimeData.TimeSetting))
			{
				throw new NotSupportedException(chart.RealtimeData.TimeSetting.ToString());
			}
			TimeSpan subTime = KnowFilterSettings.GetTimeSpan(chart.RealtimeData.Recent, chart.RealtimeData.TimeSetting);
			DateTime now = DateTime.Now.ToUniversalTime();
			DateTime beginTime = now - subTime;
			where = "time>='" + beginTime.ToString("yyyy-MM-dd HH:mm:ss") + "' and time<'" + now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
		}
		else
		{
			if (chart.DataSource != DataSourceTypes.History)
			{
				throw new NotSupportedException(chart.DataSource.ToString());
			}
			IControlPropertyNameProvider controlPropertyNameProvider = provider.GetService<IControlPropertyNameProvider>();
			if (controlPropertyNameProvider == null)
			{
				ThrowHelper.ThrowSerivceNotFound<IControlPropertyNameProvider>();
			}
			IControlProvider controlProvider = provider.GetService<IControlProvider>();
			if (controlProvider == null)
			{
				ThrowHelper.ThrowSerivceNotFound<IControlProvider>();
			}
			Func<FilterControlPickerTypes, string, StringValue> func = (FilterControlPickerTypes type, string propertyName) =>
			{
				FilterControlPicker filterControlPicker = chart.ControlPickers.FirstOrDefault((FilterControlPicker c) => c.PickerType == type);
				if (filterControlPicker == null || filterControlPicker.FilterControl == null)
				{
					return StringValue.Empty;
				}
				if (!controlProvider.ContainsKey(filterControlPicker.FilterControl.ElementName))
				{
					return StringValue.Empty;
				}
				IPropertyProvider propertyProvider = controlProvider[filterControlPicker.FilterControl.ElementName];
				return (propertyProvider == null) ? StringValue.Empty : propertyProvider[propertyName];
			};
			StringValue beginValue = func(FilterControlPickerTypes.BeginTime, controlPropertyNameProvider.TimePropertyName);
			StringValue endValue = func(FilterControlPickerTypes.EndTime, controlPropertyNameProvider.TimePropertyName);
			if (!beginValue.DateTimeValue.HasValue || !endValue.DateTimeValue.HasValue)
			{
				return null;
			}
			DateTime beginTime2 = beginValue.DateTimeValue ?? DateTime.MinValue;
			DateTime endTime = endValue.DateTimeValue ?? DateTime.MaxValue;
			beginTime2 = beginTime2.ToUniversalTime();
			endTime = endTime.ToUniversalTime();
			string beginTimeStr = beginTime2.ToString("yyyy-MM-dd HH:mm:ss");
			string endTimeStr = endTime.ToString("yyyy-MM-dd HH:mm:ss");
			where = "time >='" + beginTimeStr + "' and time <='" + endTimeStr + "'";
		}
		string vars = string.Join(",", (from v in chart.GetVariables()
			select "\"" + v + "\"").ToArray());
		return "select " + vars + " from " + dataOptions.InfluxDbName + "  where " + where + " order by time";
	}
}
