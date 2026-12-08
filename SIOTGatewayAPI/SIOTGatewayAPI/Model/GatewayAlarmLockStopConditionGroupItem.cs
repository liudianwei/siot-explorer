using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class GatewayAlarmLockStopConditionGroupItem
{
	[JsonProperty("sort")]
	public int Sort { get; set; }

	[JsonProperty("variableName")]
	public string VariableName { get; set; }

	[JsonProperty("condition")]
	public string Condition { get; set; }

	[JsonProperty("value")]
	public string Value { get; set; }
}
