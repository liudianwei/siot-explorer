using System;
using System.Windows;
using System.Windows.Controls;
using ProductFlow.Settings;

namespace ProductFlow.Floating;

public class FloatingControl : IFloatingControl, IFloatingAdapter
{
	public ProductFlowDirections Direction { get; }

	public Canvas Container { get; }

	public FrameworkElement Target { get; }

	public IFloatingAdapter FloatingAdapter { get; set; }

	public MovableProductFlowElement Element { get; }

	public FloatingControl(Canvas container, FrameworkElement target, MovableProductFlowElement element, ProductFlowDirections direction)
	{
		Direction = direction;
		Container = container;
		Target = target;
		Element = element;
	}

	public void Move(IFloatingMoveContext control)
	{
		ThrowIfFloatingAdapterEmpty();
		FloatingAdapter.Move(control);
	}

	public void Ready(IFloatingControl control)
	{
		ThrowIfFloatingAdapterEmpty();
		FloatingAdapter.Ready(control);
	}

	public void Reset(IFloatingControl control)
	{
		ThrowIfFloatingAdapterEmpty();
		FloatingAdapter.Reset(control);
	}

	public void Strip(IFloatingControl control)
	{
		ThrowIfFloatingAdapterEmpty();
		FloatingAdapter.Strip(control);
	}

	protected void ThrowIfFloatingAdapterEmpty()
	{
		if (FloatingAdapter == null)
		{
			throw new InvalidOperationException("无法在FloatingAdapter为空时调用此操作");
		}
	}
}
