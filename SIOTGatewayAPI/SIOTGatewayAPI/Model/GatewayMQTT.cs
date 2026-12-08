using System;

namespace SIOTGatewayAPI.Model;

public class GatewayMQTT
{
	public Guid sId { get; set; }

	public string Name { get; set; }

	public string ServerName { get; set; }

	public int Port { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public string ClientId { get; set; }

	public int Qos { get; set; }

	public int PushType { get; set; }

	public int TimingPeriod { get; set; }

	public int ChangingPeriod { get; set; }

	public string AddTime { get; set; }
}
