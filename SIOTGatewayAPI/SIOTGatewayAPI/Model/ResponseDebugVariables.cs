using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class ResponseDebugVariables : CmdResultBase
{
	public int code { get; set; }

	public Dictionary<string, List<DebugVariables>> variables { get; set; }
}
