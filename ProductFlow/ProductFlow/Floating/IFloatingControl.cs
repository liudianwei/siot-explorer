using System.Windows;
using System.Windows.Controls;
using ProductFlow.Settings;

namespace ProductFlow.Floating;

public interface IFloatingControl : IFloatingAdapter
{
	Canvas Container { get; }

	ProductFlowDirections Direction { get; }

	IFloatingAdapter FloatingAdapter { get; set; }

	FrameworkElement Target { get; }

	MovableProductFlowElement Element { get; }
}
