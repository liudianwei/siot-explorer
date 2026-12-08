using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class RequestDebugDatas : CmdResultBase
{
	public List<string> devices { get; set; }
}
