using System;

namespace ProductFlow.Floating;

public class OutOfContainerContext
{
	public IFloatingMoveContext TriggerContext { get; }

	public FloatingAdapterBase Adapter { get; }

	public OutOfContainerContext(IFloatingMoveContext triggerContext, FloatingAdapterBase adapter)
	{
		if (triggerContext == null)
		{
			throw new ArgumentNullException("triggerContext");
		}
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		TriggerContext = triggerContext;
		Adapter = adapter;
	}
}
