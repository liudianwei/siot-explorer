using System.Windows;

namespace SYC.PopUpControls.Tools;

public class AttachProperty
{
	public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(AttachProperty), new PropertyMetadata(false));

	public static void SetIsSelected(DependencyObject element, bool value)
	{
		element.SetValue(IsSelectedProperty, value);
	}

	public static bool GetIsSelected(DependencyObject element)
	{
		return (bool)element.GetValue(IsSelectedProperty);
	}
}
