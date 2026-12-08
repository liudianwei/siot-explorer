using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class WriteTagResults
{
	public EnumCodeType code { get; set; }

	public Dictionary<string, EnumTagResultType> tagResults { get; set; }
}
