using System.Collections.Generic;
using SIOTGatewayAPI.Model;

namespace SIOTGatewayAPI;

public class ResponseLog : CodeResultBase
{
	public string cmd { get; set; }

	public List<LogModel> logs { get; set; }

	public string msg { get; set; }
}
