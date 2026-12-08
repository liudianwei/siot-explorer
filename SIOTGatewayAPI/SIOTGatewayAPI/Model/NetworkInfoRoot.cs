using System.Collections.Generic;
using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class NetworkInfoRoot
{
	[JsonProperty("adapter-info")]
	public List<NetworkInfo> adapter_info { get; set; }
}
