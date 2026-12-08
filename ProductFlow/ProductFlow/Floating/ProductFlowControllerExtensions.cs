using System;
using ProductFlow.Settings;

namespace ProductFlow.Floating;

public static class ProductFlowControllerExtensions
{
	public static IFloatingControl AddProductFloatingControl(this IProductFlowController controller, MovableProductFlowElement element, IFloatingAdapter adapter)
	{
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (adapter == null)
		{
			throw new ArgumentNullException("adapter");
		}
		ProductFlowView view = new ProductFlowView();
		FloatingControl control = new FloatingControl(controller.Container, view, element, element.Direction)
		{
			FloatingAdapter = adapter
		};
		controller.Add(control);
		return control;
	}

	public static IFloatingControl AddProductRedisMoveControl(this IProductFlowController controller, MovableProductFlowElement element)
	{
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		DynamicStoryboardFloatingAdapter adapter = new DynamicStoryboardFloatingAdapter(element.Direction);
		return controller.AddProductFloatingControl(element, adapter);
	}

	public static IFloatingControl AddProductCanvasMoveControl(this IProductFlowController controller, MovableProductFlowElement element)
	{
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		DynamicCanvasMoveFloatingAdapter adapter = new DynamicCanvasMoveFloatingAdapter(element.Direction);
		return controller.AddProductFloatingControl(element, adapter);
	}

	public static IFloatingControl AddProductConstMoveControl(this IProductFlowController controller, MovableProductFlowElement element, double moveSpeed)
	{
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		ConstStoryboardFloatingAdapter adapter = new ConstStoryboardFloatingAdapter(element.Direction)
		{
			MoveSpeed = moveSpeed
		};
		return controller.AddProductFloatingControl(element, adapter);
	}
}
