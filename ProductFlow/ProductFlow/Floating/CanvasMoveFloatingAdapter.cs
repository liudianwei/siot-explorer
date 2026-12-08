using System;

namespace ProductFlow.Floating;

public abstract class CanvasMoveFloatingAdapter : FloatingAdapterBase
{
	private double targetValue;

	public override double TargetValue => targetValue;

	public CanvasMoveFloatingAdapter(ProductFlowDirections direction)
		: base(direction)
	{
	}

	public override void Move(IFloatingMoveContext control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.FloatingControl.Target.Dispatcher.Invoke(() =>
		{
			targetValue += GetTranslation(control);
			control.FloatingControl.Target.SetValue(ControlProperty, targetValue);
			if (IsTargetOutOfContainer(control))
			{
				RaiseTargetOutOfContainer(new OutOfContainerContext(control, this));
			}
		});
	}

	public override void Ready(IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Container.Children.Add(control.Target);
	}

	public override void Reset(IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		controlProperty = null;
		control.Target.SetValue(ControlProperty, 0.0);
	}
}
