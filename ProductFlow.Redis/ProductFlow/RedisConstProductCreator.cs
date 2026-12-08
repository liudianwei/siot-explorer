using System.Collections.Generic;
using System.Linq;
using ProductFlow.Floating;
using ProductFlow.Settings;

namespace ProductFlow;

public class RedisConstProductCreator : RedisAutoProductCreator
{
	public override IFloatingControl[] MakeControls(IProductFlowController controller, MovableProductFlowElement[] element)
	{
		string[] speedVariable = element.Select((MovableProductFlowElement x) => x.SpeedVariable).Distinct().ToArray();
		IReadOnlyDictionary<string, double> speeds = GetSpeeds(speedVariable);
		IFloatingControl[] controls = new IFloatingControl[element.Length];
		for (int i = 0; i < element.Length; i++)
		{
			MovableProductFlowElement ele = element[i];
			double val = 0.0;
			if (speeds.TryGetValue(ele.SpeedVariable, out val))
			{
				controls[i] = controller.AddProductConstMoveControl(ele, val);
			}
		}
		return controls;
	}
}
