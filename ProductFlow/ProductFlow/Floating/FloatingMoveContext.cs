using System.Collections.Generic;

namespace ProductFlow.Floating;

public class FloatingMoveContext : IFloatingMoveContext
{
	public IFloatingControl FloatingControl { get; set; }

	public IReadOnlyDictionary<string, string> Datas { get; set; }
}
