using System;
using System.Collections.Generic;
using System.Linq;
using ProductFlow.Floating;
using ProductFlow.Settings;

namespace ProductFlow;

public static class RelayAutoProductCreatorExtensions
{
	public static IFloatingControl MakeControl(this RelayAutoProductCreator creator, IProductFlowController controller, MovableProductFlowElement element)
	{
		if (creator == null)
		{
			throw new ArgumentNullException("creator");
		}
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return creator.MakeControls(controller, new MovableProductFlowElement[1] { element }).FirstOrDefault();
	}

	public static double? GetSpeed(this RelayAutoProductCreator creator, string variable)
	{
		if (creator == null)
		{
			throw new ArgumentNullException("creator");
		}
		if (string.IsNullOrWhiteSpace(variable))
		{
			throw new ArgumentException("message", "variable");
		}
		IReadOnlyDictionary<string, double> val = creator.GetSpeeds(variable);
		if (val != null && val.ContainsKey(variable))
		{
			return val[variable];
		}
		return null;
	}
}
