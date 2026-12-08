using System;
using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class GatewayCloudDevice
{
	public string ServerName { get; set; }

	public int Port { get; set; }

	public string Name { get; set; }

	public Guid dId { get; set; }

	public Guid sId { get; set; }

	public string CloudDeviceId { get; set; }

	public string OriginalSecret { get; set; }

	public int PushType { get; set; }

	public int TimingPeriod { get; set; }

	public int ChangingPeriod { get; set; }

	public List<GatewayCloudVariable> scmscloudvariables { get; set; }
}
