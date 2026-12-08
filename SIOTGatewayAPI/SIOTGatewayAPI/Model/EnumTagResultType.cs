using System.ComponentModel;

namespace SIOTGatewayAPI.Model;

public enum EnumTagResultType
{
	Successed,
	[Description("变量名不存在")]
	NotExist,
	[Description("数据类型不匹配")]
	TypeError,
	[Description("变量对应的设备断开")]
	NotConnected,
	[Description("其他异常")]
	Other
}
