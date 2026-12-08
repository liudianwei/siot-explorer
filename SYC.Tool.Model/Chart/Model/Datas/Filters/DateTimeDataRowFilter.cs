using System;

namespace Chart.Model.Datas.Filters;

public class DateTimeDataRowFilter : DataRowFilterBase
{
	public string StartTimeControlName { get; }

	public string EndTimeControlName { get; }

	public DateTimeDataRowFilter(string startTimeControlName, string endTimeControlName)
	{
		if (string.IsNullOrEmpty(startTimeControlName))
		{
			throw new ArgumentNullException("startTimeControlName");
		}
		if (string.IsNullOrEmpty(endTimeControlName))
		{
			throw new ArgumentNullException("endTimeControlName");
		}
		StartTimeControlName = startTimeControlName;
		EndTimeControlName = endTimeControlName;
	}

	protected override bool IndexDataIsWant(IDataRowFilterContext ctx, int index)
	{
		StringValue startTime = ctx.GetDateTimeControlValue(StartTimeControlName);
		StringValue endTime = ctx.GetDateTimeControlValue(EndTimeControlName);
		if (startTime == null || endTime == null)
		{
			return false;
		}
		DateTime? value = ctx.Row[index].Value.DateTimeValue;
		if (!value.HasValue)
		{
			return true;
		}
		if (value >= startTime.DateTimeValue)
		{
			return value <= endTime.DateTimeValue;
		}
		return false;
	}
}
