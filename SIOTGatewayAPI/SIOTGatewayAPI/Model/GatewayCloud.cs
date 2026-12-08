using System;
using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayCloud
{
	public Guid sId { get; set; }

	public string ServerName { get; set; }

	public int Port { get; set; }

	public List<GatewayCloudDevice> scmsclouddevice { get; set; }
}
