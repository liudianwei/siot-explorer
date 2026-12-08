using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayInnerVarConfig : CodeResultBase
{
	public List<GatewayInnerVarConfigItem> innerVariables { get; set; }
}
