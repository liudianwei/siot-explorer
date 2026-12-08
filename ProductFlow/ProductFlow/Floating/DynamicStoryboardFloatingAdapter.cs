using System;

namespace ProductFlow.Floating;

public class DynamicStoryboardFloatingAdapter : StoryboardDirectionFloatingAdapter
{
	public DynamicStoryboardFloatingAdapter(ProductFlowDirections direction)
		: base(direction)
	{
	}

	protected override double GetTranslation(IFloatingMoveContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return context.GetValueAs<double>(context.FloatingControl.Element.SpeedVariable);
	}
}
