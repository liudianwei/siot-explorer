using System.Collections.Generic;

namespace SIOTGatewayAPI;

public class ResponseControl
{
	public string cmd { get; set; }

	public List<ControlModel> control { get; set; }
}
