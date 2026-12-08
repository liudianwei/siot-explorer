using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class GatewayAlarmLockStopConditionItem
{
	[JsonProperty("relation")]
	public int Relation { get; set; }

	[JsonProperty("item")]
	public GatewayAlarmLockStopConditionGroupItem[] Item { get; set; }
}
