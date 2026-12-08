using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Chart.Model.Helpers;

public static class TimeHelper
{
	private static readonly GregorianCalendar gc = new GregorianCalendar();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static long GetTimeFactor(DateTime dt)
	{
		return (long)dt.Year * 1000000L + dt.Month * 10000 + dt.Day * 100 + dt.Hour;
	}

	public static int GetWeekInYear(DateTime dayTime, CalendarWeekRule rule = CalendarWeekRule.FirstDay, DayOfWeek? firstDayToWeek = null)
	{
		return gc.GetWeekOfYear(dayTime, rule, firstDayToWeek ?? DayOfWeek.Monday);
	}

	public static int GetWeekInMonth(DateTime daytime)
	{
		int dayInMonth = daytime.Day;
		DateTime firstDay = daytime.AddDays(1 - daytime.Day);
		int weekday = (int)((firstDay.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : firstDay.DayOfWeek);
		int firstWeekEndDay = 7 - (weekday - 1);
		int diffday = dayInMonth - firstWeekEndDay;
		diffday = ((diffday <= 0) ? 1 : diffday);
		return ((diffday % 7 == 0) ? (diffday / 7 - 1) : (diffday / 7)) + 1 + ((dayInMonth > firstWeekEndDay) ? 1 : 0);
	}

	public static int GetQuarter(int mouth)
	{
		if (mouth < 1 || mouth > 12)
		{
			return -1;
		}
		return (int)Math.Ceiling((double)mouth / 3.0);
	}

	public static DateTime GetSunday(DateTime time)
	{
		return time.AddDays(0 - time.DayOfWeek);
	}

	public static DateTime GetMondayDate(DateTime someDate)
	{
		int i = (int)(someDate.DayOfWeek - 1);
		if (i == -1)
		{
			i = 6;
		}
		TimeSpan ts = new TimeSpan(i, 0, 0, 0);
		return someDate.Subtract(ts);
	}

	public static DateTime GetNextSunday(DateTime time)
	{
		return time.AddDays((double)time.DayOfWeek);
	}

	public static DateTime GetSundayDate(DateTime someDate)
	{
		int i = (int)(someDate.DayOfWeek - 0);
		if (i != 0)
		{
			i = 7 - i;
		}
		TimeSpan ts = new TimeSpan(i, 0, 0, 0);
		return someDate.Add(ts);
	}
}
