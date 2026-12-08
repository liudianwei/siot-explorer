using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using SYCCustomControl;

namespace DiagramDesigner;

public class DesignerItemDecorator : Control
{
	private Adorner adorner;

	public static readonly DependencyProperty ShowDecoratorProperty = DependencyProperty.Register("ShowDecorator", typeof(bool), typeof(DesignerItemDecorator), new FrameworkPropertyMetadata(false, ShowDecoratorProperty_Changed));

	public bool ShowDecorator
	{
		get
		{
			return (bool)GetValue(ShowDecoratorProperty);
		}
		set
		{
			SetValue(ShowDecoratorProperty, value);
		}
	}

	public DesignerItemDecorator()
	{
		Unloaded += DesignerItemDecorator_Unloaded;
	}

	private void HideAdorner()
	{
		if (adorner != null)
		{
			adorner.Visibility = Visibility.Hidden;
		}
	}

	private void ShowAdorner()
	{
		if (adorner == null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(this);
			if (adornerLayer != null && DataContext is ContentControl contentControl)
			{
				VisualTreeHelper.GetParent(contentControl);
				if ((contentControl.Content as Grid).Children[0] is Line)
				{
					adorner = new ResizeRotateLineAdorner(contentControl);
				}
				else
				{
					adorner = new ResizeRotateAdorner(contentControl);
				}
				adornerLayer.Add(adorner);
				if (ShowDecorator)
				{
					adorner.Visibility = Visibility.Visible;
				}
				else
				{
					adorner.Visibility = Visibility.Hidden;
				}
			}
		}
		else
		{
			adorner.Visibility = Visibility.Visible;
		}
	}

	private void DesignerItemDecorator_Unloaded(object sender, RoutedEventArgs e)
	{
		if (adorner != null)
		{
			AdornerLayer.GetAdornerLayer(this)?.Remove(adorner);
			adorner = null;
		}
	}

	private static void ShowDecoratorProperty_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DesignerItemDecorator designerItemDecorator = (DesignerItemDecorator)d;
		if ((bool)e.NewValue)
		{
			designerItemDecorator.ShowAdorner();
			if (!(designerItemDecorator.Parent is Grid { Children: var children }) || children.Count <= 0)
			{
				return;
			}
			{
				foreach (UIElement item in children)
				{
					if (item is MoveThumb)
					{
						item.IsHitTestVisible = true;
					}
				}
				return;
			}
		}
		designerItemDecorator.HideAdorner();
		if (designerItemDecorator.Parent is Grid { TemplatedParent: ContentControl { Content: Grid content } })
		{
			FrameworkElement frameworkElement = (FrameworkElement)content.Children[0];
			if (frameworkElement != null && frameworkElement is StaticText)
			{
				StaticText obj = frameworkElement as StaticText;
				obj.Cursor = Cursors.Arrow;
				obj.IsReadOnly = true;
			}
		}
	}
}
