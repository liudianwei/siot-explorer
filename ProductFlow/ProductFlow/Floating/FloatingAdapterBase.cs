using System;
using System.Windows;
using System.Windows.Controls;

namespace ProductFlow.Floating;

public abstract class FloatingAdapterBase : IFloatingAdapter
{
	protected DependencyProperty controlProperty;

	public ProductFlowDirections Direction { get; }

	public bool DirectionFlag
	{
		get
		{
			if (Direction != ProductFlowDirections.Right)
			{
				return Direction == ProductFlowDirections.Bottom;
			}
			return true;
		}
	}

	public abstract double TargetValue { get; }

	public bool FullOut { get; set; }

	public DependencyProperty ControlProperty
	{
		get
		{
			if (controlProperty == null)
			{
				controlProperty = GetControlProperty();
			}
			return controlProperty;
		}
	}

	public virtual event TargetOutOfContainerHandler TargetOutOfContainer;

	public FloatingAdapterBase(ProductFlowDirections direction)
	{
		Direction = direction;
	}

	protected void RaiseTargetOutOfContainer(OutOfContainerContext context)
	{
		TargetOutOfContainer?.Invoke(context);
	}

	public abstract void Move(IFloatingMoveContext control);

	public abstract void Ready(IFloatingControl control);

	public abstract void Reset(IFloatingControl control);

	public virtual void Strip(IFloatingControl control)
	{
		if (!control.Container.Children.Contains(control.Target))
		{
			throw new InvalidOperationException("当前容器不含义目标元素，无法剥离");
		}
		control.Container.Children.Remove(control.Target);
	}

	protected abstract double GetTranslation(IFloatingMoveContext context);

	protected virtual bool IsTargetOutOfContainer(IFloatingMoveContext context)
	{
		return context.IsOutOfContainer(TargetValue, FullOut);
	}

	protected virtual DependencyProperty GetControlProperty()
	{
		return Direction switch
		{
			ProductFlowDirections.Left => Canvas.LeftProperty, 
			ProductFlowDirections.Top => Canvas.TopProperty, 
			ProductFlowDirections.Right => Canvas.RightProperty, 
			ProductFlowDirections.Bottom => Canvas.BottomProperty, 
			_ => throw new NotSupportedException(Direction.ToString()), 
		};
	}
}
