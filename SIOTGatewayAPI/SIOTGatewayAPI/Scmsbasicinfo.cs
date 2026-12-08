using System;
using System.Collections.Generic;

namespace SIOTGatewayAPI;

public class Scmsbasicinfo
{
	public Guid pId { get; set; }

	public string ModuleName { get; set; }

	public Dictionary<string, string> configs { get; set; }
}
