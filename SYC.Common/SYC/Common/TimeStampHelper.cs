using System;

namespace SYC.Common;

public class TimeStampHelper
{
	public static DateTime LocalTime { get; } = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));

	public static long DateTimeToTimeStamp(DateTime dateTime)
	{
		return (long)(dateTime - LocalTime).TotalMilliseconds;
	}

	public static uint DateTimeToTimeStamp2(DateTime dateTime)
	{
		return (uint)(dateTime - LocalTime).TotalSeconds;
	}

	public static DateTime TimeStampToDateTime(long timeStamp)
	{
		return LocalTime.AddMilliseconds(timeStamp);
	}

	public static DateTime TimeStampToDateTime(uint timeStamp)
	{
		return LocalTime.AddSeconds(timeStamp);
	}
}
