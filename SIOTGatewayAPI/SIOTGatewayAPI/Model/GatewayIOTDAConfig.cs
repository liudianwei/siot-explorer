using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayIOTDAConfig : CodeResultBase
{
	public List<GatewayCloudDevice> scmsclouddevice { get; set; }
}
