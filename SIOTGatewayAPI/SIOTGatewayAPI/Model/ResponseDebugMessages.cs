using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class ResponseDebugMessages : CmdResultBase
{
	public int code { get; set; }

	public Dictionary<string, List<DebugMessage>> devices { get; set; }
}
