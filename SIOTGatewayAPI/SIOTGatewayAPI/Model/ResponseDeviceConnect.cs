using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class ResponseDeviceConnect : CmdResultBase
{
	public Dictionary<string, int> results { get; set; }
}
