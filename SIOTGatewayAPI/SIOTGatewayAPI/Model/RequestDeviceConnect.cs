using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class RequestDeviceConnect : CmdResultBase
{
	public Dictionary<string, int> devices { get; set; }
}
