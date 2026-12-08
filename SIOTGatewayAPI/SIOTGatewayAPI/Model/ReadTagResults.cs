using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class ReadTagResults
{
	public EnumCodeType code { get; set; }

	public Dictionary<string, TagDetail> tagDatas { get; set; }
}
