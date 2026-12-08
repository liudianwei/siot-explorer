using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayIntefaceConfig
{
	public string cmd { get; set; }

	public List<ApiRuleChainItem> apiRuleChain { get; set; }
}
