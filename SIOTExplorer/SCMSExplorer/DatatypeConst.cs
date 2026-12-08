using System.Collections.Generic;

namespace SCMSExplorer;

public class DatatypeConst
{
	public const string BOOL = "二进制变量";

	public const string BIT = "二进制变量";

	public const string SINT = "有符号8位整型";

	public const string USINT = "无符号8位整型";

	public const string BYTE = "无符号8位整型";

	public const string INT = "有符号16位整型";

	public const string SHORT = "有符号16位整型";

	public const string UINT = "无符号16位整型";

	public const string WORD = "无符号16位整型";

	public const string DINT = "有符号32位整型";

	public const string UDINT = "无符号32位整型";

	public const string OTCID = "无符号32位整型";

	public const string DWORD = "无符号32位整型";

	public const string LINT = "有符号64位整型";

	public const string LWORD = "无符号64位整型";

	public const string ULINT = "无符号64位整型";

	public const string REAL = "F32位浮点数IEEE754";

	public const string FLOAT = "F32位浮点数IEEE754";

	public const string LREAL = "F64位浮点数IEEE754";

	public const string STRING = "字符串";

	public const string WSTRING = "宽字符串";

	public const string DATE = "日期";

	public const string TIME = "时间";

	public const string LTIME = "时间";

	public const string DATE_AND_TIME = "日期时间";

	public const string DT = "日期时间";

	public static Dictionary<string, string> DicDatatypes = new Dictionary<string, string>
	{
		{ "BOOL", "二进制变量" },
		{ "BIT", "二进制变量" },
		{ "SINT", "有符号8位整型" },
		{ "USINT", "无符号8位整型" },
		{ "BYTE", "无符号8位整型" },
		{ "INT", "有符号16位整型" },
		{ "SHORT", "有符号16位整型" },
		{ "UINT", "无符号16位整型" },
		{ "WORD", "无符号16位整型" },
		{ "DINT", "有符号32位整型" },
		{ "UDINT", "无符号32位整型" },
		{ "OTCID", "无符号32位整型" },
		{ "DWORD", "无符号32位整型" },
		{ "LINT", "有符号64位整型" },
		{ "LWORD", "无符号64位整型" },
		{ "ULINT", "无符号64位整型" },
		{ "REAL", "F32位浮点数IEEE754" },
		{ "FLOAT", "F32位浮点数IEEE754" },
		{ "LREAL", "F64位浮点数IEEE754" },
		{ "STRING", "字符串" },
		{ "WSTRING", "宽字符串" },
		{ "DATE", "日期" },
		{ "TIME", "时间" },
		{ "LTIME", "时间" },
		{ "DATE_AND_TIME", "日期时间" },
		{ "DT", "日期时间" }
	};
}
