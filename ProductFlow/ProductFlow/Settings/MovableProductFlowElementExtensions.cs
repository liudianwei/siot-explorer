using System;

namespace ProductFlow.Settings;

public static class MovableProductFlowElementExtensions
{
	public static bool CanTriggerAndMove(this MovableProductFlowElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (!string.IsNullOrWhiteSpace(element.EntryVariable))
		{
			return !string.IsNullOrWhiteSpace(element.SpeedVariable);
		}
		return false;
	}
}
