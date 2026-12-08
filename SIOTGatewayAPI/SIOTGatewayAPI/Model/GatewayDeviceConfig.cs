using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayDeviceConfig : CodeResultBase
{
	public List<GatewayDeviceConfigItem> device_params { get; set; }
}
