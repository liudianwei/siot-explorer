using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class GatewayAlarmLockStopCondition
{
	[JsonProperty("triggerType")]
	public int TriggerType { get; set; }

	[JsonProperty("triggerValue")]
	public int TriggerValue { get; set; }

	[JsonProperty("triggerUnit")]
	public string TriggerUnit { get; set; }

	[JsonProperty("rangeValue")]
	public int? RangeValue { get; set; }

	[JsonProperty("rangeUnit")]
	public string RangeUnit { get; set; }

	[JsonProperty("groupRelation")]
	public int GroupRelation { get; set; }

	[JsonProperty("group")]
	public GatewayAlarmLockStopConditionItem[] Group { get; set; }

	[JsonProperty("isChange")]
	public bool IsChange { get; set; }
}
