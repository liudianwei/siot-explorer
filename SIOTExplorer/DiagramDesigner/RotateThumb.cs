using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using SCMSExplorer;
using SCMSExplorer.Development;

namespace DiagramDesigner;

public class RotateThumb : Thumb
{
	private double initialAngle;

	private RotateTransform rotateTransform;

	private Vector startVector;

	private Point centerPoint;

	private ContentControl designerItem;

	private Canvas canvas;

	public RotateThumb()
	{
		DragDelta += RotateThumb_DragDelta;
		DragStarted += RotateThumb_DragStarted;
	}

	private void RotateThumb_DragStarted(object sender, DragStartedEventArgs e)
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
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { UIElement.RenderTransformProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(designerItem, argDependencyProperty));
		}
		canvas = VisualTreeHelper.GetParent(designerItem) as Canvas;
		if (canvas != null)
		{
			centerPoint = designerItem.TranslatePoint(new Point(designerItem.Width * designerItem.RenderTransformOrigin.X, designerItem.Height * designerItem.RenderTransformOrigin.Y), canvas);
			Point position = Mouse.GetPosition(canvas);
			startVector = Point.Subtract(position, centerPoint);
			rotateTransform = designerItem.RenderTransform as RotateTransform;
			if (rotateTransform == null)
			{
				designerItem.RenderTransform = new RotateTransform(0.0);
				initialAngle = 0.0;
			}
			else
			{
				initialAngle = rotateTransform.Angle;
			}
		}
	}

	private void RotateThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		if ((DevelopmentViewModel.CurrentDesignerViewModel == null || !DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle) && designerItem != null && canvas != null)
		{
			Vector vector = Point.Subtract(Mouse.GetPosition(canvas), centerPoint);
			double value = Vector.AngleBetween(startVector, vector);
			(designerItem.RenderTransform as RotateTransform).Angle = initialAngle + Math.Round(value, 0);
			designerItem.InvalidateMeasure();
			DevelopmentViewModel.EditorViewModel.Load();
		}
	}
}
