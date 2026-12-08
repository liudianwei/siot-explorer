using System;

namespace SYC.IOService.Utils;

public static class ObjectExtensions
{
	public static string ToTagValue(this object value)
	{
		if (value != null)
		{
			DateTime? dateTime = value as DateTime?;
			if (dateTime.HasValue)
			{
				DateTime dt = dateTime.Value;
				if (dt.Kind == DateTimeKind.Utc)
				{
					return dt.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss");
				}
				return dt.ToString("yyyy-MM-dd HH:mm:ss");
			}
			return value.ToString();
		}
		return null;
	}
}
