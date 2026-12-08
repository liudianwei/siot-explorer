using System.Collections;
using System.Collections.Generic;
using System.Windows.Controls;

namespace ProductFlow.Floating;

public interface IProductFlowController : IReadOnlyDictionary<string, IFloatingControl>, IReadOnlyCollection<KeyValuePair<string, IFloatingControl>>, IEnumerable<KeyValuePair<string, IFloatingControl>>, IEnumerable
{
	Canvas Container { get; }

	bool Add(IFloatingControl control);

	bool Remove(string controlName);

	void Clear();
}
