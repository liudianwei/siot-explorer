using System.ComponentModel;
using SYC.Common;

namespace SIOTGatewayAPI;

public class LogModel
{
	public int level { get; set; }

	[Description("类别")]
	public string levelStr => level switch
	{
		1 => "致命(FATAL)", 
		2 => "错误(ERROR)", 
		3 => "警告(WARN)", 
		4 => "信息(INFO)", 
		5 => "调试(DEBUG)", 
		6 => "跟踪(TRACE)", 
		_ => "", 
	};

	public long timestamp { get; set; }

	[Description("时间")]
	public string timestampStr => TimeStampHelper.TimeStampToDateTime(timestamp).ToString("yyyy/MM/dd HH:mm:ss.fff");

	[Description("模块")]
	public string module { get; set; }

	[Description("子模块")]
	public string subModule { get; set; }

	[Description("内容")]
	public string msg { get; set; }
}
