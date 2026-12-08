using System.Collections.Generic;

namespace ProductFlow.Floating;

public interface IFloatingMoveContext
{
	IReadOnlyDictionary<string, string> Datas { get; }

	IFloatingControl FloatingControl { get; }
}
