using System.Text.RegularExpressions;

namespace SYC.Common;

public static class StringCheckHelper
{
	public static bool ChineseNoStartWithNumbersOrPoints(string value)
	{
		if (Regex.IsMatch(value, "^(?!\\.)(?!0)(?!1)(?!2)(?!3)(?!4)(?!5)(?!6)(?!7)(?!8)(?!9)[a-zA-Z0-9._\\u4E00-\\u9FFF]{1,20}$"))
		{
			return true;
		}
		return false;
	}

	public static bool ChineseNoLengthSpecialCharacter(string value, out string Info)
	{
		if (!Regex.IsMatch(value, "^[a-zA-Z0-9._&#()\\u4E00-\\u9FFF]*$"))
		{
			Info = "只能输入中文、字母、数字、下划线、点、小括号(英文)、与字符&、井字符#";
			return false;
		}
		Info = "";
		return true;
	}

	public static bool ChineseNoLengthSpecialEmptyCharacter(string value, out string Info)
	{
		if (!Regex.IsMatch(value, "^[a-zA-Z0-9 ._&#()\\u4E00-\\u9FFF]*$"))
		{
			Info = "只能输入中文、字母、数字、下划线、点、小括号(英文)、与字符&、井字符#";
			return false;
		}
		Info = "";
		return true;
	}

	public static bool JudgeUpCloudVariableNameFormat(string value, out string Info)
	{
		if (!Regex.IsMatch(value, "^[a-zA-Z0-9._·&#$()\\u4E00-\\u9FFF]*$"))
		{
			Info = "只能输入中文、字母、数字、小括号(英文)、下划线_、小数点.、点·、与字符&、井字符#、美元符$";
			return false;
		}
		Info = "";
		return true;
	}
}
