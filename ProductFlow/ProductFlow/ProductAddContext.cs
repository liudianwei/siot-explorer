using System.Collections.Generic;
using ProductFlow.Settings;

namespace ProductFlow;

public struct ProductAddContext
{
	private readonly HashSet<MovableProductFlowElement> triggerElements;

	public string[] TriggerVariables;

	public IEnumerable<MovableProductFlowElement> TriggerElements => triggerElements;

	public ProductAddContext(HashSet<MovableProductFlowElement> triggerElements, string[] triggerVariables)
	{
		this.triggerElements = triggerElements;
		TriggerVariables = triggerVariables;
	}

	public bool ContainsElement(MovableProductFlowElement element)
	{
		if (element == null)
		{
			return false;
		}
		return triggerElements.Contains(element);
	}
}
