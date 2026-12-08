using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class GatewayInfoResult : CmdResultBase
{
	[JsonProperty("gateway-sn")]
	public string gateway_sn { get; set; }

	[JsonProperty("gateway-ip")]
	public string gateway_ip { get; set; }

	[JsonProperty("software-ver")]
	public string software_ver { get; set; }

	[JsonProperty("auth-permanent")]
	public int AuthPermanent { get; set; }

	[JsonProperty("auth-time")]
	public string AuthTime { get; set; }

	[JsonProperty("auth-value")]
	public ulong AuthValue { get; set; }

	[JsonProperty("auth-point")]
	public string AuthPoint { get; set; }

	[JsonProperty("auth-device")]
	public string AuthDevice { get; set; }

	[JsonProperty("auth-probation")]
	public int AuthProbation { get; set; }
}
