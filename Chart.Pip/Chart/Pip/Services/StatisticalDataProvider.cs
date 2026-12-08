using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using BaseDataBase;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;
using SYC.MYSQl;

namespace Chart.Pip.Services;

public class StatisticalDataProvider : IDataProvider
{
	public static readonly string AllTag1 = "全部";

	public static readonly string AllTag2 = "不限";

	public static readonly string DateTimeFormatter = "yyyy-MM-dd HH:mm:ss";

	public static readonly string MinuteDateTimeFormatter = "yyyy-MM-dd HH:mm";

	public static readonly string HourDateTimeFormatter = "yyyy-MM-dd HH时";

	public static readonly string DayDateTimeFormatter = "yyyy-MM-dd";

	public static readonly string MonthDateTimeFormatter = "yyyy年MM月";

	public static readonly string YearDateTimeFormatter = "yyyy年";

	public static readonly string WeekFormatter = "{0}年{1}周";

	public static readonly string QuarterFormatter = "{0}年{1}季度";

	public MySqlHelper MySqlHelper { get; set; }

	public string[] Variables { get; set; }

	public string DatabaseString { get; set; }

	public StatisticsData StatisticsData { get; set; }

	public DateTime BeginTime { get; set; }

	public DateTime EndTime { get; set; }

	public string ShiftValue { get; set; }

	public bool AllShifts { get; set; }

	public string TimeUnitValue { get; set; }

	public bool SkipFormatterTime { get; set; }

	public async Task<IDataView> GetAsync()
	{
		Chart.Model.Datas.DataView ret = new Chart.Model.Datas.DataView();
		string selectValue = "Value";
		scmsShifts shift = null;
		long factoryBegin = 0L;
		long factoryEnd = 0L;
		bool isQurtyShift = false;
		int shiftCount = 0;
		scmsShifts[] shifts = null;
		if (StatisticsData.ShiftsType != ShiftsTypes.All && StatisticsData.TimeSetting != TimeSettings.Hour)
		{
			if ((StatisticsData.ShiftsType == ShiftsTypes.WithControl && ShiftValue != AllTag1 && ShiftValue != AllTag2) || (StatisticsData.ShiftsType != ShiftsTypes.All && StatisticsData.ShiftsType != ShiftsTypes.New && StatisticsData.ShiftsType != ShiftsTypes.WithControl))
			{
				isQurtyShift = true;
				bool skipShift = false;
				string name = ShiftValue;
				if (StatisticsData.ShiftsType == ShiftsTypes.WithControl)
				{
					name = ShiftValue;
					if (name == AllTag1)
					{
						skipShift = true;
					}
				}
				if (StatisticsData.TimeSetting == TimeSettings.WithControl && TimeUnitValue == "小时")
				{
					skipShift = true;
				}
				if (!skipShift)
				{
					int index = 0;
					using (BaseDbContext db = new BaseDbContext())
					{
						shifts = db.scmsShifts.AsNoTracking().ToArray();
						shift = shifts.FirstOrDefault((scmsShifts s) => s.sName == name);
						index = Array.IndexOf(shifts, shift) + 1;
					}
					if (index == 0)
					{
						return new Chart.Model.Datas.DataView();
					}
					shiftCount = shifts.Length;
					int? shiftIndex = index;
					if (shift != null)
					{
						_ = factoryBegin + (shift.sStartHour / 24 * 100 + shift.sStartHour % 23);
						_ = factoryEnd + (shift.sEndHour / 24 * 100 + shift.sEndHour % 23);
					}
					if (shiftIndex.HasValue)
					{
						selectValue = $"Shift{shiftIndex}";
					}
				}
			}
		}
		else if (AllShifts && StatisticsData.TimeSetting != TimeSettings.Hour)
		{
			using BaseDbContext db2 = new BaseDbContext();
			shifts = db2.scmsShifts.AsNoTracking().ToArray();
			shiftCount = shifts.Length;
			if (shiftCount != 0)
			{
				selectValue = string.Join(",", (from x in Enumerable.Range(0, shiftCount)
					select $"Shift{x + 1}").Concat(new string[1] { "Value" }));
			}
		}
		string tagList = string.Join(",", Variables.Select((string text) => "'" + text + "'"));
		string sql = string.Empty;
		TimeSettings timeType = StatisticsData.TimeSetting;
		if (StatisticsData.TimeSetting == TimeSettings.WithControl && !KnowFilterSettings.KnowStringToTimeSettings.TryGetValue(TimeUnitValue, out timeType))
		{
			return Chart.Model.Datas.DataView.Empty;
		}
		switch (timeType)
		{
		case TimeSettings.Hour:
			BeginTime = new DateTime(BeginTime.Year, BeginTime.Month, BeginTime.Day, (!isQurtyShift) ? BeginTime.Hour : 0, 0, 0);
			EndTime = new DateTime(EndTime.Year, EndTime.Month, EndTime.Day, EndTime.Hour, 0, 0);
			factoryBegin = TimeHelper.GetTimeFactor(BeginTime);
			factoryEnd = TimeHelper.GetTimeFactor(EndTime);
			sql = "SELECT TagName,DATE_ADD(`hd`.RecordDate,INTERVAL `Hour` Hour) as RecordTime," + selectValue + " FROM `" + DatabaseString + "`.`statisticshourdata` as hd where " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 + `Hour` >= {factoryBegin} AND " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 + `Hour` <= {factoryEnd} " + " AND TagName IN (" + tagList + ") order by `hd`.RecordDate ";
			break;
		case TimeSettings.Day:
			BeginTime = new DateTime(BeginTime.Year, BeginTime.Month, BeginTime.Day);
			EndTime = new DateTime(EndTime.Year, EndTime.Month, EndTime.Day);
			factoryBegin = TimeHelper.GetTimeFactor(BeginTime);
			factoryEnd = TimeHelper.GetTimeFactor(EndTime);
			sql = "SELECT RecordDate as RecordTime,TagName," + selectValue + " FROM `" + DatabaseString + "`.`statisticsdaydata` as hd where " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 >= {factoryBegin} AND " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 <={factoryEnd} " + " AND TagName IN (" + tagList + ") order by RecordDate ";
			break;
		case TimeSettings.Week:
		{
			DateTime beginSunday = TimeHelper.GetMondayDate(BeginTime);
			BeginTime = new DateTime(beginSunday.Year, beginSunday.Month, beginSunday.Day);
			DateTime endSunday = TimeHelper.GetSundayDate(EndTime);
			EndTime = new DateTime(endSunday.Year, endSunday.Month, endSunday.Day);
			if (BeginTime == EndTime)
			{
				EndTime = BeginTime.AddDays(7.0);
			}
			factoryBegin = TimeHelper.GetTimeFactor(BeginTime);
			factoryEnd = TimeHelper.GetTimeFactor(EndTime) + 1;
			sql = "SELECT RecordDate as RecordTime,TagName," + selectValue + "  FROM `" + DatabaseString + "`.`statisticsweekdata` as hd where " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 >= {factoryBegin} AND " + $"YEAR(RecordDate)*1000000 + MONTH(RecordDate)*10000 + DAY(RecordDate)*100 <= {factoryEnd} " + " AND TagName IN (" + tagList + ") order by RecordDate ";
			break;
		}
		case TimeSettings.Month:
			factoryBegin = BeginTime.Year * 1000000 + BeginTime.Month * 10000;
			factoryEnd = EndTime.Year * 1000000 + EndTime.Month * 10000;
			sql = "SELECT STR_TO_DATE(CONCAT(`Year`,'-',`Month`,'-1'),'%Y-%m-%d') as RecordTime,TagName, " + selectValue + " FROM `" + DatabaseString + "`.`statisticsmonthdata` as hd where " + $"`Year`*1000000+`Month`*10000 >= {factoryBegin} AND  " + $"`Year`*1000000+`Month`*10000 <= {factoryEnd} " + " order by `Year`,`Month`";
			break;
		case TimeSettings.Quarter:
		{
			int beginYear = BeginTime.Year;
			int beginQuarter = TimeHelper.GetQuarter(BeginTime.Month);
			int endYear = EndTime.Year;
			int endQuarter = TimeHelper.GetQuarter(EndTime.Month);
			sql = "SELECT STR_TO_DATE(CONCAT(`Year`,'-',`Quarter`*3,'-1'),'%Y-%m-%d') as RecordTime,TagName," + selectValue + " FROM `" + DatabaseString + "`.`statisticsquarterdata` " + $" WHERE `Year`*10+`Quarter` >= {beginYear * 10 + beginQuarter} AND " + $" `Year`*10+`Quarter` <= {endYear * 10 + endQuarter}" + " AND TagName IN (" + tagList + ")  order by `Year`,`Quarter`";
			break;
		}
		case TimeSettings.Year:
			_ = BeginTime.Year * 1000000;
			_ = EndTime.Year * 1000000;
			sql = "SELECT STR_TO_DATE(CONCAT(`Year`,'-01-01'),'%Y-%m-%d') as RecordTime,TagName," + selectValue + " FROM `" + DatabaseString + "`.`statisticsyeardata` as hd where " + $"`Year` >= {BeginTime.Year} AND `Year` <= {EndTime.Year}  " + " AND TagName IN (" + tagList + ") order by `Year` ";
			break;
		default:
			return Chart.Model.Datas.DataView.Empty;
		}
		MySqlHelper hp = MySqlHelper ?? new MySqlHelper(DatabaseString);
		DataTable dt = await Task.Factory.StartNew(() => hp.ExecuteDataTable(sql));
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			System.Data.DataRow dtRow = dt.Rows[i];
			DateTime time = (DateTime)dtRow["RecordTime"];
			StringValue timeValue = StringValue.Empty;
			switch (timeType)
			{
			case TimeSettings.Second:
				timeValue = new StringValue(time, DateTimeFormatter);
				break;
			case TimeSettings.Minute:
				timeValue = new StringValue(time, MinuteDateTimeFormatter);
				break;
			case TimeSettings.Hour:
				timeValue = new StringValue(time, HourDateTimeFormatter);
				break;
			case TimeSettings.Day:
				timeValue = new StringValue(time, DayDateTimeFormatter);
				break;
			case TimeSettings.Month:
				timeValue = new StringValue(time, MonthDateTimeFormatter);
				break;
			case TimeSettings.Year:
				timeValue = new StringValue(time, YearDateTimeFormatter);
				break;
			}
			if (timeType == TimeSettings.Week)
			{
				int week = TimeHelper.GetWeekInYear(time);
				if (SkipFormatterTime)
				{
					timeValue = new StringValue(time);
				}
				else
				{
					string val = string.Format(WeekFormatter, time.Year, week);
					timeValue = new StringValue(val);
				}
			}
			if (timeType == TimeSettings.Quarter)
			{
				int quarter = TimeHelper.GetQuarter(time.Month);
				if (SkipFormatterTime)
				{
					DateTime t = new DateTime(time.Year, (quarter - 1) * 4, 1);
					timeValue = new StringValue(t);
				}
				else
				{
					string val2 = string.Format(QuarterFormatter, time.Year, quarter);
					timeValue = new StringValue(val2);
				}
			}
			Chart.Model.Datas.DataRow dvRow = (Chart.Model.Datas.DataRow)ret.FirstOrDefault((KeyValuePair<StringValue, IDataRow> f) => f.Key.Origin == timeValue.Origin).Value;
			TimeHelper.GetTimeFactor(time);
			if (dvRow == null)
			{
				dvRow = new Chart.Model.Datas.DataRow();
				ret.Add(timeValue, dvRow);
			}
			string tagName = dtRow["TagName"]?.ToString();
			if (AllShifts)
			{
				string value = dtRow["Value"]?.ToString();
				dvRow.Add(tagName, value);
				for (int j = 0; j < shiftCount; j++)
				{
					string key = $"Shift{j + 1}";
					string v = dtRow[key]?.ToString();
					dvRow.Add("$" + tagName + "@" + shifts[j].sName, v);
				}
			}
			else
			{
				string value2 = dtRow[selectValue]?.ToString();
				dvRow.Add(tagName, value2);
			}
		}
		return ret;
	}
}
