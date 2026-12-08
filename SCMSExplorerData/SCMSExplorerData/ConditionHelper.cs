using System.Collections.Generic;

namespace SCMSExplorerData;

public static class ConditionHelper
{
	public static Dictionary<string, string> Conditions = new Dictionary<string, string>
	{
		{ "等于", "==" },
		{ "不等于", "!=" },
		{ "大于", ">" },
		{ "小于", "<" },
		{ "大于等于", ">=" },
		{ "小于等于", "<=" }
	};

	public static List<string> GetConditionList(string argDataType = null)
	{
		List<string> list = new List<string>();
		list.Add("==");
		if (!string.IsNullOrEmpty(argDataType))
		{
			if (ProtocolDataType.IsNmericalDataType(argDataType))
			{
				list.Add("!=");
				list.Add(">");
				list.Add("<");
				list.Add(">=");
				list.Add("<=");
			}
			else
			{
				list.Add("!=");
			}
		}
		return list;
	}

	public static List<string> GetAllConditionList()
	{
		return new List<string> { "==", "!=", ">", "<", ">=", "<=" };
	}

	public static bool ConvertCondition(ref string argCondition)
	{
		if (string.IsNullOrEmpty(argCondition))
		{
			return false;
		}
		if (Conditions.ContainsValue(argCondition))
		{
			return true;
		}
		if (Conditions.ContainsKey(argCondition))
		{
			argCondition = Conditions[argCondition];
			return true;
		}
		return false;
	}
}
