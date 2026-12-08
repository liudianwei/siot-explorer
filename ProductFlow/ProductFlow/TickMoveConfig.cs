using ProductFlow.Floating;
using ProductFlow.Settings;

namespace ProductFlow;

public class TickMoveConfig
{
	public MovableProductFlowElement Element { get; set; }

	public IFloatingControl FloatingControl { get; set; }

	public double Coeff { get; set; }
}
