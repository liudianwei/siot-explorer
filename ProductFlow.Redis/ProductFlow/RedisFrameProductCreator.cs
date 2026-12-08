using System.Linq;
using ProductFlow.Floating;
using ProductFlow.Settings;

namespace ProductFlow;

public class RedisFrameProductCreator : RedisAutoProductCreator
{
	public override IFloatingControl[] MakeControls(IProductFlowController controller, MovableProductFlowElement[] element)
	{
		return element.Select((MovableProductFlowElement x) => controller.AddProductRedisMoveControl(x)).ToArray();
	}
}
