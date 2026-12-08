using System.ComponentModel;
using SYC.Common;

namespace SIOTGatewayAPI;

public class ControlModel
{
	[Description("请求ID")]
	public string requestId { get; set; }

	[Description("请求方")]
	public string remoteHost { get; set; }

	[Description("控制设备")]
	public string devices { get; set; }

	public int requestType { get; set; }

	[Description("请求类型")]
	public string requestTypeStr => requestType switch
	{
		1 => "读变量", 
		2 => "写变量", 
		_ => "读设备状态", 
	};

	[Description("变量")]
	public string variables { get; set; }

	public long reqTimestamp { get; set; }

	[Description("接收请求时间")]
	public string reqTimestampStr => TimeStampHelper.TimeStampToDateTime(reqTimestamp).ToString("yyyy/MM/dd HH:mm:ss.fff");

	[Description("请求报文")]
	public string reqMsg { get; set; }

	[Description("解析报文耗时(ms)")]
	public int parseReqMsgTime { get; set; }

	[Description("执行读写耗时(ms)")]
	public int execReqTime { get; set; }

	[Description("组装响应报文耗时(ms)")]
	public int makeResMsgTime { get; set; }

	[Description("响应报文")]
	public string resMsg { get; set; }

	[Description("接口url")]
	public string url { get; set; }

	public long resTimestamp { get; set; }

	[Description("响应完成时间")]
	public string resTimestampStr => TimeStampHelper.TimeStampToDateTime(resTimestamp).ToString("yyyy/MM/dd HH:mm:ss.fff");

	public int result { get; set; }

	[Description("请求执行结果")]
	public string resultStr
	{
		get
		{
			if (result != 0)
			{
				return "失败";
			}
			return "成功";
		}
	}

	public string Foreground
	{
		get
		{
			if (result == 0)
			{
				return "#F5F5F5";
			}
			return "#DE5C5C";
		}
	}

	public string detail
	{
		get
		{
			string enter = "\r\n";
			return "请求信息：" + enter + " POST " + url + " " + enter + "Content-Type: application/json" + enter + reqMsg + enter + enter + "响应信息：" + enter + resMsg;
		}
	}
}
