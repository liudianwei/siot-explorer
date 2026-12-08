using System.Collections.Generic;

namespace SIOTGatewayAPI;

public class ResponseCollect
{
	public string cmd { get; set; }

	public Dictionary<string, Pdu> collect { get; set; }
}
