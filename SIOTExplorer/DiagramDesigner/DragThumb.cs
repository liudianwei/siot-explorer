using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using SCMSExplorer.Development;

namespace DiagramDesigner;

public class DragThumb : Thumb
{
	public struct POINT(int x, int y)
	{
		public int X = x;

		public int Y = y;
	}

	private RotateTransform rotateTransform;

	private double angle;

	private Adorner adorner;

	private Point transformOrigin;

	private ContentControl designerItem;

	private Canvas canvas;

	public int dragflag;

	public double leftposx;

	public double leftposy;

	public double oldposx;

	public double oldposy;

	public double newposx;

	public double newposy;

	public double startangle;

	public double constcenterx;

	public double constcentery;

	public double testangle;

	public double testwidth = 100.0;

	public double testcenterx;

	public double testcentery;

	public double oldwidth;

	public Line SelectAllRectangleLeftLine;

	public double actualposx;

	public double actualposy;

	public double deltaposx;

	public double deltaposy;

	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out POINT lpPoint);

	public DragThumb()
	{
		DragStarted += ResizeThumb_DragStarted;
		DragDelta += ResizeThumb_DragDelta;
		DragCompleted += ResizeThumb_DragCompleted;
	}

	private void ResizeThumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		POINT lpPoint = default;
		if (GetCursorPos(out lpPoint))
		{
			Console.WriteLine(lpPoint.X + "," + lpPoint.Y);
			oldposx = lpPoint.X;
			oldposy = lpPoint.Y;
		}
		dragflag = 0;
		if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle)
		{
			return;
		}
		designerItem = DataContext as ContentControl;
		if (designerItem == null)
		{
			return;
		}
		if (!(designerItem.RenderTransform is RotateTransform rotateTransform))
		{
			startangle = 0.0;
		}
		else
		{
			startangle = rotateTransform.Angle;
		}
		switch (HorizontalAlignment)
		{
		case HorizontalAlignment.Left:
			if (double.IsNaN(Canvas.GetRight(designerItem)))
			{
				Canvas.SetBottom(designerItem, Canvas.GetTop(designerItem) + designerItem.Height);
				Canvas.SetRight(designerItem, Canvas.GetLeft(designerItem) + designerItem.Width);
				Console.WriteLine("设置属性");
			}
			SelectAllRectangleLeftLine = new Line
			{
				Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC143C")),
				StrokeThickness = 1.0,
				X1 = Canvas.GetLeft(designerItem),
				X2 = Canvas.GetLeft(designerItem) + designerItem.Width * Math.Cos(startangle / 180.0 * Math.PI),
				Y1 = Canvas.GetTop(designerItem),
				Y2 = Canvas.GetTop(designerItem) + designerItem.Width * Math.Sin(startangle / 180.0 * Math.PI)
			};
			DesignerViewModel.AddLineAction(SelectAllRectangleLeftLine);
			Panel.SetZIndex(SelectAllRectangleLeftLine, 999);
			actualposx = Canvas.GetLeft(designerItem);
			actualposy = Canvas.GetTop(designerItem);
			deltaposx = actualposx - (double)lpPoint.X;
			deltaposy = actualposy - (double)lpPoint.Y;
			break;
		case HorizontalAlignment.Right:
			SelectAllRectangleLeftLine = new Line
			{
				Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC143C")),
				StrokeThickness = 1.0,
				X1 = Canvas.GetLeft(designerItem),
				X2 = Canvas.GetLeft(designerItem) + designerItem.Width * Math.Cos(startangle / 180.0 * Math.PI),
				Y1 = Canvas.GetTop(designerItem) + designerItem.Height / 2.0,
				Y2 = Canvas.GetTop(designerItem) + designerItem.Width * Math.Sin(startangle / 180.0 * Math.PI)
			};
			DesignerViewModel.AddLineAction(SelectAllRectangleLeftLine);
			Panel.SetZIndex(SelectAllRectangleLeftLine, 999);
			actualposx = Canvas.GetLeft(designerItem) + designerItem.Width * Math.Cos(startangle / 180.0 * Math.PI);
			actualposy = Canvas.GetTop(designerItem) + designerItem.Width * Math.Sin(startangle / 180.0 * Math.PI);
			deltaposx = actualposx - (double)lpPoint.X;
			deltaposy = actualposy - (double)lpPoint.Y;
			break;
		}
	}

	private void ResizeThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		POINT lpPoint = default;
		if (GetCursorPos(out lpPoint))
		{
			Console.WriteLine(lpPoint.X + "," + lpPoint.Y);
			newposx = lpPoint.X;
			newposy = lpPoint.Y;
		}
		if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle)
		{
			return;
		}
		if (designerItem != null)
		{
			switch (HorizontalAlignment)
			{
			case HorizontalAlignment.Left:
				if (GetCursorPos(out lpPoint))
				{
					SelectAllRectangleLeftLine.X1 = (double)lpPoint.X + deltaposx;
					SelectAllRectangleLeftLine.Y1 = (double)lpPoint.Y + deltaposy;
				}
				break;
			case HorizontalAlignment.Right:
				if (GetCursorPos(out lpPoint))
				{
					SelectAllRectangleLeftLine.X2 = (double)lpPoint.X + deltaposx;
					SelectAllRectangleLeftLine.Y2 = (double)lpPoint.Y + deltaposy;
				}
				break;
			}
		}
		e.Handled = true;
	}

	private void ResizeThumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		dragflag = 1;
		switch (HorizontalAlignment)
		{
		case HorizontalAlignment.Left:
		{
			double num3 = SelectAllRectangleLeftLine.Y2 - SelectAllRectangleLeftLine.Y1;
			double x2 = SelectAllRectangleLeftLine.X2 - SelectAllRectangleLeftLine.X1;
			double num4 = Math.Atan2(num3, x2) / Math.PI * 180.0;
			double width2 = Math.Pow(Math.Pow(num3, 2.0) + Math.Pow(x2, 2.0), 0.5);
			designerItem.Width = width2;
			if (num4 > 90.0 || num4 < -90.0)
			{
				Canvas.SetTop(designerItem, SelectAllRectangleLeftLine.Y2);
				Canvas.SetLeft(designerItem, SelectAllRectangleLeftLine.X2);
				RotateTransform rotateTransform3 = new RotateTransform();
				rotateTransform3.Angle = num4 + 180.0;
				rotateTransform3.CenterX = (0.0 - designerItem.Width) / 2.0;
				rotateTransform3.CenterY = 0.0;
				designerItem.RenderTransform = rotateTransform3;
				if (designerItem.Content is Grid)
				{
					UIElement uIElement3 = (designerItem.Content as Grid).Children[0];
					if (uIElement3 is Line)
					{
						(uIElement3 as Line).X2 = designerItem.Width;
					}
				}
				DesignerViewModel.DeleteLineAction(SelectAllRectangleLeftLine);
				break;
			}
			Canvas.SetTop(designerItem, SelectAllRectangleLeftLine.Y1);
			Canvas.SetLeft(designerItem, SelectAllRectangleLeftLine.X1);
			RotateTransform rotateTransform4 = new RotateTransform();
			rotateTransform4.Angle = num4;
			rotateTransform4.CenterX = (0.0 - designerItem.Width) / 2.0;
			rotateTransform4.CenterY = 0.0;
			designerItem.RenderTransform = rotateTransform4;
			if (designerItem.Content is Grid)
			{
				UIElement uIElement4 = (designerItem.Content as Grid).Children[0];
				if (uIElement4 is Line)
				{
					(uIElement4 as Line).X2 = designerItem.Width;
				}
			}
			DesignerViewModel.DeleteLineAction(SelectAllRectangleLeftLine);
			break;
		}
		case HorizontalAlignment.Right:
		{
			double num = SelectAllRectangleLeftLine.Y2 - SelectAllRectangleLeftLine.Y1;
			double x = SelectAllRectangleLeftLine.X2 - SelectAllRectangleLeftLine.X1;
			double num2 = Math.Atan2(num, x) / Math.PI * 180.0;
			double width = Math.Pow(Math.Pow(num, 2.0) + Math.Pow(x, 2.0), 0.5);
			designerItem.Width = width;
			if (num2 > 90.0 || num2 < -90.0)
			{
				Canvas.SetTop(designerItem, SelectAllRectangleLeftLine.Y2);
				Canvas.SetLeft(designerItem, SelectAllRectangleLeftLine.X2);
				RotateTransform rotateTransform = new RotateTransform();
				rotateTransform.Angle = num2 + 180.0;
				rotateTransform.CenterX = (0.0 - designerItem.Width) / 2.0;
				rotateTransform.CenterY = 0.0;
				designerItem.RenderTransform = rotateTransform;
				if (designerItem.Content is Grid)
				{
					UIElement uIElement = (designerItem.Content as Grid).Children[0];
					if (uIElement is Line)
					{
						(uIElement as Line).X2 = designerItem.Width;
					}
				}
				DesignerViewModel.DeleteLineAction(SelectAllRectangleLeftLine);
				break;
			}
			RotateTransform rotateTransform2 = new RotateTransform();
			rotateTransform2.Angle = num2;
			rotateTransform2.CenterX = (0.0 - designerItem.Width) / 2.0;
			rotateTransform2.CenterY = 0.0;
			designerItem.RenderTransform = rotateTransform2;
			if (designerItem.Content is Grid)
			{
				UIElement uIElement2 = (designerItem.Content as Grid).Children[0];
				if (uIElement2 is Line)
				{
					(uIElement2 as Line).X2 = designerItem.Width;
				}
			}
			DesignerViewModel.DeleteLineAction(SelectAllRectangleLeftLine);
			break;
		}
		}
		if ((DevelopmentViewModel.CurrentDesignerViewModel == null || !DevelopmentViewModel.CurrentDesignerViewModel.HasSelectAllRectangle) && adorner != null)
		{
			AdornerLayer.GetAdornerLayer(canvas)?.Remove(adorner);
			adorner = null;
		}
	}
}
