using System;

namespace SIOTGatewayAPI.Model;

public class GatewayDeviceVariable
{
	public Guid vId { get; set; }

	public string vName { get; set; }

	public string vDesc { get; set; }

	public string vDataType { get; set; }

	public string vAddress { get; set; }

	public string vStringLength { get; set; }

	public string vZoom { get; set; }

	public string vDigit { get; set; }

	public int vRule { get; set; }

	public Guid vArrayId { get; set; }

	public string vArrayName { get; set; }

	public string pSite { get; set; }

	public Guid pId { get; set; }

	public long vAddTime { get; set; }

	public bool isUseRoundInterval { get; set; }

	public int vInterval { get; set; }

	public int vMode { get; set; }
}
