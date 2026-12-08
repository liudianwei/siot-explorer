using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SIOTGatewayAPI.Model;

namespace SIOTGatewayAPI;

public class PluginParamRoot : CodeResultBase
{
	public string pluginName { get; set; }

	public string pluginType { get; set; }

	public string version { get; set; }

	public string description { get; set; }

	public string protocalDeviceType { get; set; }

	public List<PluginParam> param { get; set; }

	[JsonIgnore]
	public string filePath { get; set; }

	[JsonIgnore]
	public Guid siotId { get; set; }

	[JsonIgnore]
	public SIOTGatewayAPI api { get; set; }
}
