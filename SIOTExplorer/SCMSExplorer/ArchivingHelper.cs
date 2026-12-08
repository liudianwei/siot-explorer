using System.Text;

namespace SCMSExplorer;

public class ArchivingHelper
{
	public static string StatisticsTypeChangeToStr(int value)
	{
		return value switch
		{
			1 => "瞬时值", 
			2 => "累计值", 
			_ => "", 
		};
	}

	public static string SpreadTypeChangeToStr(int value)
	{
		return value switch
		{
			1 => "平均", 
			2 => "合计", 
			3 => "最大", 
			4 => "最小", 
			_ => "", 
		};
	}

	public static string DimensionChangeToStr(bool hour, bool day, bool week, bool month, bool quarter, bool year)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		if (hour)
		{
			stringBuilder.Append(text + "小时");
			text = "|";
		}
		if (day)
		{
			stringBuilder.Append(text + "日");
			text = "|";
		}
		if (week)
		{
			stringBuilder.Append(text + "周");
			text = "|";
		}
		if (month)
		{
			stringBuilder.Append(text + "月");
			text = "|";
		}
		if (quarter)
		{
			stringBuilder.Append(text + "季");
			text = "|";
		}
		if (year)
		{
			stringBuilder.Append(text + "年");
			text = "|";
		}
		return stringBuilder.ToString();
	}
}
