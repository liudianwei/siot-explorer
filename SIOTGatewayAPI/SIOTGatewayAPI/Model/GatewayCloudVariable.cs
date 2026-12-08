using System;

namespace SIOTGatewayAPI.Model;

public class GatewayCloudVariable
{
	public Guid vId { get; set; }

	public Guid dId { get; set; }

	public string VariableName { get; set; }

	public string CloudVariableName { get; set; }

	public long AddTime { get; set; }
}
