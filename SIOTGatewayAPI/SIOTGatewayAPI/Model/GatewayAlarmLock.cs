using System;

namespace SIOTGatewayAPI.Model;

public class GatewayAlarmLock
{
	public int Number { get; set; }

	public Guid Id { get; set; }

	public string HeartEvent { get; set; }

	public int IsEnable { get; set; }

	public string HeartBeatVar { get; set; }

	public int WriteType { get; set; }

	public string WriteValue { get; set; }

	public int HeartPeriod { get; set; }

	public string StopCondition { get; set; }

	public ulong AddTime { get; set; }
}
