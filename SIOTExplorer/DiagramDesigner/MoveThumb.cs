using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using CefSharp.Wpf.Internals;
using SCMSExplorer;
using SCMSExplorer.Development;
using SYCCustomControl;

namespace DiagramDesigner;

public class MoveThumb : Thumb
{
	private RotateTransform rotateTransform;

	private ContentControl designerItem;

	public double actualposx;

	public double actualposy;

	public double deltaposx;

	public double deltaposy;

	public struct POINT
	{
		public int X;
		public int Y;
	}

	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out POINT lpPoint);

	public MoveThumb()
	{
		DragStarted += MoveThumb_DragStarted;
		DragDelta += MoveThumb_DragDelta;
		DragCompleted += MoveThumb_DragCompleted;
		MouseDoubleClick += MoveThumb_MouseDoubleClick;
	}

	private void MoveThumb_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		MoveThumb obj = sender as MoveThumb;
		ContentControl parentObject = GetParentObject<ContentControl>(obj);
		if (parentObject != null && parentObject.Content is Grid grid)
		{
			FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
			if (frameworkElement is StaticText)
			{
				IsHitTestVisible = false;
				StaticText obj2 = frameworkElement as StaticText;
				obj2.Cursor = Cursors.IBeam;
				obj2.IsReadOnly = false;
			}
		}
	}

	private void MoveThumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle)
		{
			return;
		}
		designerItem = DataContext as ContentControl;
		if (designerItem != null)
		{
			if (DevelopmentViewModel.CurrentDesignerViewModel != null)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
				{
					Canvas.LeftProperty,
					Canvas.TopProperty
				};
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(designerItem, argDependencyProperty));
			}
			rotateTransform = designerItem.RenderTransform as RotateTransform;
		}
		POINT lpPoint = default;
		if (GetCursorPos(out lpPoint))
		{
			Console.WriteLine(lpPoint.X + "," + lpPoint.Y);
		}
		actualposx = Canvas.GetLeft(designerItem);
		actualposy = Canvas.GetTop(designerItem);
		deltaposx = actualposx - (double)lpPoint.X;
		deltaposy = actualposy - (double)lpPoint.Y;
	}

	private void MoveThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if ((DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle) || designerItem == null)
		{
			return;
		}
		Console.WriteLine(e.HorizontalChange + "," + e.VerticalChange);
		Point point = new Point(e.HorizontalChange, e.VerticalChange);
		if (rotateTransform != null)
		{
			point = rotateTransform.Transform(point);
		}
		if (GetParentObject<Canvas>(designerItem) == null)
		{
			return;
		}
		if (designerItem.Tag.ToString() != "Line")
		{
			double num = Math.Round(point.X, MidpointRounding.AwayFromZero);
			double length = Canvas.GetLeft(designerItem) + num;
			double num2 = Math.Round(point.Y, MidpointRounding.AwayFromZero);
			double length2 = Canvas.GetTop(designerItem) + num2;
			Canvas.SetLeft(designerItem, length);
			Canvas.SetTop(designerItem, length2);
			return;
		}
		POINT lpPoint = default;
		if (GetCursorPos(out lpPoint))
		{
			Console.WriteLine(lpPoint.X + "," + lpPoint.Y);
		}
		double length3 = (double)lpPoint.X + deltaposx;
		double length4 = (double)lpPoint.Y + deltaposy;
		Canvas.SetLeft(designerItem, length3);
		Canvas.SetTop(designerItem, length4);
	}

	private void MoveThumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
	}

	public T GetParentObject<T>(DependencyObject obj, string name) where T : FrameworkElement
	{
		for (DependencyObject parent = VisualTreeHelper.GetParent(obj); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			if (parent is T && ((((T)parent).Name == name) | string.IsNullOrEmpty(name)))
			{
				return (T)parent;
			}
		}
		return null;
	}

	public T GetParentObject<T>(DependencyObject obj) where T : FrameworkElement
	{
		for (DependencyObject parent = VisualTreeHelper.GetParent(obj); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			if (parent is T)
			{
				return (T)parent;
			}
		}
		return null;
	}
}
