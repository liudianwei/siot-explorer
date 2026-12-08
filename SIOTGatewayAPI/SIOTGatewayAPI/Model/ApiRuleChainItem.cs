using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class ApiRuleChainItem
{
	public ApiAttribute apiAttribute { get; set; }

	public List<ApiNodeConfigItem> apiNodeConfig { get; set; }

	public List<ApiTagsItem> apiTags { get; set; }
}
