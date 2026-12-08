using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SIOTGatewayAPI.Model;

public class GatewayDeviceConfigItem
{
	public Guid pId { get; set; }

	public string pName { get; set; }

	public string pModel { get; set; }

	public string pSupplier { get; set; }

	public string proName { get; set; }

	public int heartBeatEnable { get; set; }

	public int heartBeatPeriod { get; set; }

	public string heartBeatVariable { get; set; }

	[JsonProperty("params")]
	public JObject pars { get; set; }

	public List<GatewayDeviceVariable> variables { get; set; }
}
