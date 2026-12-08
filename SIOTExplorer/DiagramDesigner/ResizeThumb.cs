using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using SCMSExplorer;
using SCMSExplorer.Development;
using SYCCustomControl;

namespace DiagramDesigner;

public class ResizeThumb : Thumb
{
	private RotateTransform rotateTransform;

	private double angle;

	private Adorner adorner;

	private Point transformOrigin;

	private ContentControl designerItem;

	private Canvas canvas;

	public ResizeThumb()
	{
		DragStarted += ResizeThumb_DragStarted;
		DragDelta += ResizeThumb_DragDelta;
		DragCompleted += ResizeThumb_DragCompleted;
	}

	private void ResizeThumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle)
		{
			return;
		}
		designerItem = DataContext as ContentControl;
		if (designerItem == null)
		{
			return;
		}
		if (DevelopmentViewModel.CurrentDesignerViewModel != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[5]
			{
				Canvas.LeftProperty,
				Canvas.TopProperty,
				FrameworkElement.HeightProperty,
				FrameworkElement.WidthProperty,
				ContentControl.ContentProperty
			};
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(designerItem, argDependencyProperty));
		}
		if (designerItem != null)
		{
			_ = designerItem.Content;
		}
		canvas = VisualTreeHelper.GetParent(designerItem) as Canvas;
		if (canvas != null)
		{
			transformOrigin = designerItem.RenderTransformOrigin;
			rotateTransform = designerItem.RenderTransform as RotateTransform;
			if (rotateTransform != null)
			{
				angle = rotateTransform.Angle * Math.PI / 180.0;
			}
			else
			{
				angle = 0.0;
			}
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(canvas);
			if (adornerLayer != null)
			{
				adorner = new SizeAdorner(designerItem);
				adornerLayer.Add(adorner);
			}
		}
	}

	private void ResizeThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle)
		{
			return;
		}
		if (designerItem != null)
		{
			switch (VerticalAlignment)
			{
			case VerticalAlignment.Bottom:
			{
				double num = Math.Min(0.0 - e.VerticalChange, designerItem.ActualHeight - designerItem.MinHeight);
				Canvas.SetTop(designerItem, Canvas.GetTop(designerItem) + transformOrigin.Y * num * (1.0 - Math.Cos(0.0 - angle)));
				Canvas.SetLeft(designerItem, Canvas.GetLeft(designerItem) - num * transformOrigin.Y * Math.Sin(0.0 - angle));
				designerItem.Height -= num;
				break;
			}
			case VerticalAlignment.Top:
			{
				double num = Math.Min(e.VerticalChange, designerItem.ActualHeight - designerItem.MinHeight);
				Canvas.SetTop(designerItem, Canvas.GetTop(designerItem) + num * Math.Cos(0.0 - angle) + transformOrigin.Y * num * (1.0 - Math.Cos(0.0 - angle)));
				Canvas.SetLeft(designerItem, Canvas.GetLeft(designerItem) + num * Math.Sin(0.0 - angle) - transformOrigin.Y * num * Math.Sin(0.0 - angle));
				designerItem.Height -= num;
				break;
			}
			}
			switch (HorizontalAlignment)
			{
			case HorizontalAlignment.Left:
			{
				double num2 = Math.Min(e.HorizontalChange, designerItem.ActualWidth - designerItem.MinWidth);
				Canvas.SetTop(designerItem, Canvas.GetTop(designerItem) + num2 * Math.Sin(angle) - transformOrigin.X * num2 * Math.Sin(angle));
				Canvas.SetLeft(designerItem, Canvas.GetLeft(designerItem) + num2 * Math.Cos(angle) + transformOrigin.X * num2 * (1.0 - Math.Cos(angle)));
				designerItem.Width -= num2;
				break;
			}
			case HorizontalAlignment.Right:
			{
				double num2 = Math.Min(0.0 - e.HorizontalChange, designerItem.ActualWidth - designerItem.MinWidth);
				Canvas.SetTop(designerItem, Canvas.GetTop(designerItem) - transformOrigin.X * num2 * Math.Sin(angle));
				Canvas.SetLeft(designerItem, Canvas.GetLeft(designerItem) + num2 * transformOrigin.X * (1.0 - Math.Cos(angle)));
				designerItem.Width -= num2;
				break;
			}
			}
			if (designerItem.Content is Grid)
			{
				UIElement uIElement = (designerItem.Content as Grid).Children[0];
				if (uIElement is Line)
				{
					Line obj = uIElement as Line;
					obj.X2 = designerItem.Width;
					double y = (obj.Y2 = designerItem.Height / 2.0);
					obj.Y1 = y;
				}
				else if (uIElement is FlowPipe)
				{
					(uIElement as FlowPipe).LineLength = designerItem.Width;
				}
			}
		}
		e.Handled = true;
	}

	private void ResizeThumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		if ((DevelopmentViewModel.CurrentDesignerViewModel == null || !DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle) && adorner != null)
		{
			AdornerLayer.GetAdornerLayer(canvas)?.Remove(adorner);
			adorner = null;
		}
	}
}
