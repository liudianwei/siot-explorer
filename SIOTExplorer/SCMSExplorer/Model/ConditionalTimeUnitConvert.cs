namespace SCMSExplorer.Model;

public class ConditionalTimeUnitConvert
{
	public static string ToString(ConditionalTimeUnit value)
	{
		return value switch
		{
			ConditionalTimeUnit.Second => "sec", 
			ConditionalTimeUnit.Minute => "min", 
			ConditionalTimeUnit.Hour => "hour", 
			ConditionalTimeUnit.Day => "day", 
			_ => null, 
		};
	}

	public static ConditionalTimeUnit ToEnum(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return ConditionalTimeUnit.Hour;
		}
		return value switch
		{
			"sec" => ConditionalTimeUnit.Second, 
			"min" => ConditionalTimeUnit.Minute, 
			"hour" => ConditionalTimeUnit.Hour, 
			"day" => ConditionalTimeUnit.Day, 
			_ => ConditionalTimeUnit.Hour, 
		};
	}
}
