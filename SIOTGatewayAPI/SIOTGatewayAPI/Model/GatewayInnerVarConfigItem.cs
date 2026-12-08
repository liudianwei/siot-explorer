using System;

namespace SIOTGatewayAPI.Model;

public class GatewayInnerVarConfigItem
{
	public Guid vId { get; set; }

	public string vName { get; set; }

	public string vDesc { get; set; }

	public string vDataType { get; set; }

	public string vMax { get; set; }

	public string vMin { get; set; }

	public string vInitType { get; set; }

	public Guid vArrayId { get; set; }

	public string vArrayName { get; set; }

	public string vSettingValue { get; set; }

	public long vAddTime { get; set; }
}
