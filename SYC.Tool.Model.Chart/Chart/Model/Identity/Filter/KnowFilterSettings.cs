using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model.Datas.Filters;

namespace Chart.Model.Identity.Filter;

public static class KnowFilterSettings
{
	public static readonly string WithControlTag = "跟随控件";

	public static IReadOnlyDictionary<TimeSettings, string> TimeSettingToUnits { get; } = new Dictionary<TimeSettings, string>
	{
		[TimeSettings.Second] = "s",
		[TimeSettings.Minute] = "m",
		[TimeSettings.Hour] = "h",
		[TimeSettings.Day] = "d"
	};

	public static DescribableValue<ShiftsTypes>[] KnowShiftsTypes { get; } = new DescribableValue<ShiftsTypes>[2]
	{
		new DescribableValue<ShiftsTypes>("所有", ShiftsTypes.All),
		new DescribableValue<ShiftsTypes>(WithControlTag, ShiftsTypes.WithControl)
	};

	public static DescribableValue<ShiftsTypes>[] TruckShiftsTypes { get; } = KnowShiftsTypes.Concat(new DescribableValue<ShiftsTypes>[1]
	{
		new DescribableValue<ShiftsTypes>("+设置班次", ShiftsTypes.New)
	}).ToArray();

	public static DescribableValue<XAxisSettings>[] KnowXAxisSettings { get; } = new DescribableValue<XAxisSettings>[2]
	{
		new DescribableValue<XAxisSettings>("时间", XAxisSettings.Time),
		new DescribableValue<XAxisSettings>("变量", XAxisSettings.Variable)
	};

	public static DescribableValue<TimeTypes>[] KnowTimeTypes { get; } = new DescribableValue<TimeTypes>[2]
	{
		new DescribableValue<TimeTypes>("当前时间", TimeTypes.Now),
		new DescribableValue<TimeTypes>("最近", TimeTypes.Recent)
	};

	public static DescribableValue<ValueMethods>[] KnowValueMethods { get; } = new DescribableValue<ValueMethods>[4]
	{
		new DescribableValue<ValueMethods>("合计值", ValueMethods.Sum),
		new DescribableValue<ValueMethods>("平均值", ValueMethods.Avg),
		new DescribableValue<ValueMethods>("最大值", ValueMethods.Max),
		new DescribableValue<ValueMethods>("最小值", ValueMethods.Min)
	};

	public static DescribableValue<ValueMethods>[] KnowStatisticValueMethods { get; } = KnowValueMethods.Concat(new DescribableValue<ValueMethods>[1]
	{
		new DescribableValue<ValueMethods>("原始值", ValueMethods.Origin)
	}).ToArray();

	public static DescribableValue<ValueMethods>[] AuxiliaryValueMethod { get; } = GetValueMethods(ValueMethods.Avg, ValueMethods.Max, ValueMethods.Min);

	public static DescribableValue<TimeSettings>[] KnowTimeSettings { get; } = new DescribableValue<TimeSettings>[10]
	{
		new DescribableValue<TimeSettings>("无", TimeSettings.None),
		new DescribableValue<TimeSettings>("秒", TimeSettings.Second),
		new DescribableValue<TimeSettings>("小时", TimeSettings.Hour),
		new DescribableValue<TimeSettings>("分钟", TimeSettings.Minute),
		new DescribableValue<TimeSettings>("天", TimeSettings.Day),
		new DescribableValue<TimeSettings>("周", TimeSettings.Week),
		new DescribableValue<TimeSettings>("月", TimeSettings.Month),
		new DescribableValue<TimeSettings>("季", TimeSettings.Quarter),
		new DescribableValue<TimeSettings>("年", TimeSettings.Year),
		new DescribableValue<TimeSettings>(WithControlTag, TimeSettings.WithControl)
	};

	public static DescribableValue<NumericalComparerTypes>[] KnowNumericalComparerTypes { get; } = new DescribableValue<NumericalComparerTypes>[9]
	{
		new DescribableValue<NumericalComparerTypes>("为空", NumericalComparerTypes.Empty),
		new DescribableValue<NumericalComparerTypes>("==", NumericalComparerTypes.Equal),
		new DescribableValue<NumericalComparerTypes>("不为空", NumericalComparerTypes.NotEmpty),
		new DescribableValue<NumericalComparerTypes>("!=", NumericalComparerTypes.NotEqual),
		new DescribableValue<NumericalComparerTypes>(">", NumericalComparerTypes.MoreThen),
		new DescribableValue<NumericalComparerTypes>(">=", NumericalComparerTypes.MoreOrEqualThen),
		new DescribableValue<NumericalComparerTypes>("<", NumericalComparerTypes.LessThen),
		new DescribableValue<NumericalComparerTypes>("<=", NumericalComparerTypes.LessOrEqualThen),
		new DescribableValue<NumericalComparerTypes>("区间", NumericalComparerTypes.Section)
	};

	public static DescribableValue<TimeSettings>[] RealtimeTimeSettings { get; } = GetTimeSettings(TimeSettings.Second, TimeSettings.Minute, TimeSettings.Hour, TimeSettings.Day);

	public static DescribableValue<TimeSettings>[] HistoryTimeSettings { get; } = GetTimeSettings(TimeSettings.None, TimeSettings.Hour, TimeSettings.Day, TimeSettings.Week, TimeSettings.Month, TimeSettings.Quarter, TimeSettings.Year);

	public static DescribableValue<TimeSettings>[] StatisticTimeSettings { get; } = GetTimeSettings(TimeSettings.Hour, TimeSettings.Day, TimeSettings.Week, TimeSettings.Month, TimeSettings.Quarter, TimeSettings.Year, TimeSettings.WithControl);

	public static DescribableValue<DataSourceTypes>[] KnowDataSourceTypes { get; } = new DescribableValue<DataSourceTypes>[4]
	{
		new DescribableValue<DataSourceTypes>("实时数据", DataSourceTypes.Realy),
		new DescribableValue<DataSourceTypes>("历史数据", DataSourceTypes.History),
		new DescribableValue<DataSourceTypes>("统计数据", DataSourceTypes.Statistic),
		new DescribableValue<DataSourceTypes>("外部数据", DataSourceTypes.External)
	};

	public static DescribableValue<FilterTypes>[] KnowFilterTypes { get; } = new DescribableValue<FilterTypes>[3]
	{
		new DescribableValue<FilterTypes>("日期", FilterTypes.Date),
		new DescribableValue<FilterTypes>("文本", FilterTypes.Text),
		new DescribableValue<FilterTypes>("数值", FilterTypes.Number)
	};

	public static IReadOnlyDictionary<string, TimeSettings> KnowStringToTimeSettings { get; } = new Dictionary<string, TimeSettings>
	{
		["小时"] = TimeSettings.Hour,
		["天"] = TimeSettings.Day,
		["日"] = TimeSettings.Day,
		["周"] = TimeSettings.Week,
		["月"] = TimeSettings.Month,
		["季"] = TimeSettings.Quarter,
		["年"] = TimeSettings.Year
	};

	public static FilterControlPickerTypes HistoryPickerTypes { get; } = FilterControlPickerTypes.BeginAndEndTimeAndQuery;

	public static FilterControlPickerTypes StatisticPickerTypes { get; } = (FilterControlPickerTypes)47L;

	public static FilterControlPickerTypes StatisticPickerWithoutTimeUnitTypes { get; } = StatisticPickerTypes & (FilterControlPickerTypes)(-5L);

	public static FilterControlPickerTypes StatisticPickerWithoutShiftTypes { get; } = StatisticPickerTypes & (FilterControlPickerTypes)(-9L);

	public static FilterControlPickerTypes StatisticPickerOnlyTrunkTypes { get; } = StatisticPickerWithoutTimeUnitTypes & StatisticPickerWithoutShiftTypes;

	public static FilterControlPickerTypes ExternalPickerTypes { get; } = FilterControlPickerTypes.Query;

	public static TimeSpan GetTimeSpan(double value, TimeSettings timeSetting)
	{
		return timeSetting switch
		{
			TimeSettings.Second => TimeSpan.FromSeconds(value), 
			TimeSettings.Minute => TimeSpan.FromMinutes(value), 
			TimeSettings.Hour => TimeSpan.FromHours(value), 
			TimeSettings.Day => TimeSpan.FromDays(value), 
			TimeSettings.Week => TimeSpan.FromDays(value * 7.0), 
			TimeSettings.Month => TimeSpan.FromDays(value * 30.0), 
			TimeSettings.Quarter => TimeSpan.FromDays(value * 30.0 * 3.0), 
			TimeSettings.Year => TimeSpan.FromDays(value * 365.0), 
			_ => throw new NotSupportedException(timeSetting.ToString()), 
		};
	}

	private static DescribableValue<T>[] GetSettings<T>(DescribableValue<T>[] source, params T[] times)
	{
		DescribableValue<T>[] ts = new DescribableValue<T>[times.Length];
		int i;
		for (i = 0; i < times.Length; i++)
		{
			DescribableValue<T> item = source.First((DescribableValue<T> k) => k.Value.Equals(times[i]));
			ts[i] = item;
		}
		return ts;
	}

	private static DescribableValue<ValueMethods>[] GetValueMethods(params ValueMethods[] times)
	{
		return GetSettings(KnowValueMethods, times);
	}

	private static DescribableValue<TimeSettings>[] GetTimeSettings(params TimeSettings[] times)
	{
		return GetSettings(KnowTimeSettings, times);
	}

	public static FilterControlPickerTypes GetFromDataSource(DataSourceTypes sourceType)
	{
		return sourceType switch
		{
			DataSourceTypes.History => HistoryPickerTypes, 
			DataSourceTypes.Statistic => StatisticPickerTypes, 
			DataSourceTypes.External => ExternalPickerTypes, 
			_ => FilterControlPickerTypes.None, 
		};
	}
}
