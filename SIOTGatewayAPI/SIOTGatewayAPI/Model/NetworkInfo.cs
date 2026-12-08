using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class NetworkInfo
{
	public string adapterDescription { get; set; }

	public string adapterName { get; set; }

	public string entries { get; set; }

	public string ifType { get; set; }

	public List<string> ip { get; set; }

	public string mac { get; set; }

	public string operStatus { get; set; }
}
