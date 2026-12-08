using System.Collections.Generic;

namespace SIOTExplorer.NodeDb;

public class NodePropertys
{
	public const string Default = "default";

	public const string Tag_Name = "tag_name";

	public const string Tag_Desc = "tag_desc";

	public const string Tag_Type = "tag_type";

	public const string Tag_Value = "tag_value";

	public const string Tag_Quality = "tag_quality";

	public const string Tags = "tags";

	public const string Code = "code";

	public const string Time = "time";

	public const string Query_Time = "query_time";

	public static readonly List<string> AllNodeProperties = new List<string> { "default", "tag_name", "tag_value", "tag_quality", "tag_desc", "tag_type", "tags", "code", "time", "query_time" };

	public static bool IsTag(string value)
	{
		switch (value)
		{
		default:
			return value == "tags";
		case "tag_name":
		case "tag_desc":
		case "tag_value":
		case "tag_quality":
		case "tag_type":
			return true;
		}
	}

	public static bool IsStatic(string value)
	{
		if (!(value == "code") && !(value == "time"))
		{
			return value == "query_time";
		}
		return true;
	}
}
