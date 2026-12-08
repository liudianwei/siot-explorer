using System.Collections.Generic;

namespace SIOTGatewayAPI;

public class PeriodGroup : IListVariable
{
	public int index { get; set; }

	public int period { get; set; }

	public int? minCollectPeriod { get; set; }

	public int maxCollectPeriod { get; set; }

	public int avgCollectPeriod { get; set; }

	public List<variable> variableList { get; set; }
}
