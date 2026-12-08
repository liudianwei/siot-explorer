using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SYC.LogToFile;
using SYCCustomControl;
using SYCDateAndTimePicker;
using SYCUserControl;
using WpfAnimatedGif;

namespace SYC.HMIControlProperty;

[ComVisible(true)]
public class ControlProperty
{
	public class MoveStoryboardInfo
	{
		public double X { get; set; }

		public double Y { get; set; }

		public string CoordinateType { get; set; }

		public double Time { get; set; }
	}

	private bool IsDevelopment;

	private Canvas CanvasView;

	private static Dictionary<string, Guid> ControlsMoveGuid = new Dictionary<string, Guid>();

	private Dictionary<string, bool> ControlsMoveState = new Dictionary<string, bool>();

	private Dictionary<string, Queue<MoveStoryboardInfo>> ControlsMoveQueue = new Dictionary<string, Queue<MoveStoryboardInfo>>();

	private Dictionary<string, DependencyObject> dicControls = new Dictionary<string, DependencyObject>();

	private Dictionary<string, DependencyObject> dicContainerControls = new Dictionary<string, DependencyObject>();

	private static Dictionary<string, Dictionary<string, DependencyProperty>> dicDependencyObjects = new Dictionary<string, Dictionary<string, DependencyProperty>>();

	private int ControlAmount;

	private List<string> ControlDependencyObjectList = new List<string>();

	public Guid CPGuid { get; set; } = Guid.Empty;

	public ControlProperty(Dictionary<string, DependencyObject> argControls)
	{
		if (argControls != null)
		{
			dicControls = argControls;
		}
		RefreshdicDependencyPropertys();
	}

	public ControlProperty(Dictionary<string, DependencyObject> argControls, bool argIsNeedCheckDependencyPropertyEnable = false)
	{
		if (argControls != null)
		{
			dicControls = argControls;
		}
		RefreshdicDependencyPropertys();
		if (argIsNeedCheckDependencyPropertyEnable)
		{
			RefreshControlDependencyObjectList();
		}
	}

	public ControlProperty(Dictionary<string, DependencyObject> argControls, Dictionary<string, DependencyObject> argContainerControls)
	{
		if (argControls != null)
		{
			dicControls = argControls;
		}
		if (dicContainerControls != null)
		{
			dicContainerControls = argContainerControls;
		}
		RefreshdicDependencyPropertys();
	}

	public ControlProperty(Canvas argCanvas, Dictionary<string, DependencyObject> argControls, Dictionary<string, DependencyObject> argContainerControls)
	{
		CanvasView = argCanvas;
		if (argControls != null)
		{
			dicControls = argControls;
		}
		if (dicContainerControls != null)
		{
			dicContainerControls = argContainerControls;
		}
		RefreshdicDependencyPropertys();
	}

	public ControlProperty(Dictionary<string, DependencyObject> argControls, Dictionary<string, DependencyObject> argContainerControls, bool argIsNeedCheckDependencyPropertyEnable = false, bool argIsDevelopment = false)
	{
		IsDevelopment = argIsDevelopment;
		if (argControls != null)
		{
			dicControls = argControls;
		}
		if (dicContainerControls != null)
		{
			dicContainerControls = argContainerControls;
		}
		RefreshdicDependencyPropertys();
		if (argIsNeedCheckDependencyPropertyEnable)
		{
			RefreshControlDependencyObjectList();
		}
	}

	public void AddControls(Dictionary<string, DependencyObject> argControls)
	{
		try
		{
			dicControls = dicControls.Union(argControls).ToDictionary((KeyValuePair<string, DependencyObject> l) => l.Key, (KeyValuePair<string, DependencyObject> l) => l.Value);
		}
		catch
		{
		}
	}

	public void AddContainerControls(Dictionary<string, DependencyObject> argContainerControls)
	{
		try
		{
			dicContainerControls = dicContainerControls.Union(argContainerControls).ToDictionary((KeyValuePair<string, DependencyObject> l) => l.Key, (KeyValuePair<string, DependencyObject> l) => l.Value);
		}
		catch
		{
		}
	}

	private void RefreshControlDependencyObjectList()
	{
		if (dicControls == null || dicDependencyObjects == null)
		{
			return;
		}
		ControlAmount = dicControls.Count();
		foreach (KeyValuePair<string, DependencyObject> dicControl in dicControls)
		{
			string type = dicControl.Value.GetType().Name;
			if (dicDependencyObjects.ContainsKey(type))
			{
				Dictionary<string, DependencyProperty> dic = dicDependencyObjects[type];
				ControlDependencyObjectList.AddRange(dic.Keys);
			}
		}
	}

	public bool CheckDependencyPropertyEnable(string argProperty)
	{
		if (ControlAmount > 0)
		{
			int count = ControlDependencyObjectList.Count((string l) => l == argProperty);
			if (ControlAmount == count)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasDependencyProperty(string argProperty)
	{
		if (ControlAmount > 0 && ControlDependencyObjectList.Count((string l) => l == argProperty) > 0)
		{
			return true;
		}
		return false;
	}

	private void RefreshdicDependencyPropertys()
	{
		if (dicDependencyObjects != null && dicDependencyObjects.Count == 0)
		{
			Dictionary<string, DependencyProperty> dic = new Dictionary<string, DependencyProperty>();
			dic["Name"] = FrameworkElement.NameProperty;
			dic["Width"] = FrameworkElement.WidthProperty;
			dic["Height"] = FrameworkElement.HeightProperty;
			dic["X1"] = Line.X1Property;
			dic["X2"] = Line.X2Property;
			dic["Y1"] = Line.Y1Property;
			dic["Y2"] = Line.Y2Property;
			dic["Left"] = Canvas.LeftProperty;
			dic["Top"] = Canvas.TopProperty;
			dic["StrokeThickness"] = Shape.StrokeThicknessProperty;
			dic["Stroke"] = Shape.StrokeProperty;
			dic["IsSolidLine"] = Shape.StrokeDashArrayProperty;
			dic["Opacity"] = UIElement.OpacityProperty;
			dic["Angle"] = UIElement.OpacityProperty;
			dicDependencyObjects["Line"] = dic;
			Dictionary<string, DependencyProperty> dic2 = new Dictionary<string, DependencyProperty>();
			dic2["Name"] = FrameworkElement.NameProperty;
			dic2["Width"] = FrameworkElement.WidthProperty;
			dic2["Height"] = FrameworkElement.HeightProperty;
			dic2["Fill"] = Shape.FillProperty;
			dic2["StrokeThickness"] = Shape.StrokeThicknessProperty;
			dic2["Stroke"] = Shape.StrokeProperty;
			dic2["IsSolidLine"] = Shape.StrokeDashArrayProperty;
			dic2["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["Rectangle"] = dic2;
			Dictionary<string, DependencyProperty> dic3 = new Dictionary<string, DependencyProperty>();
			dic3["Name"] = FrameworkElement.NameProperty;
			dic3["Width"] = FrameworkElement.WidthProperty;
			dic3["Height"] = FrameworkElement.HeightProperty;
			dic3["Fill"] = Shape.FillProperty;
			dic3["StrokeThickness"] = Shape.StrokeThicknessProperty;
			dic3["Stroke"] = Shape.StrokeProperty;
			dic3["IsSolidLine"] = Shape.StrokeDashArrayProperty;
			dic3["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["Ellipse"] = dic3;
			Dictionary<string, DependencyProperty> dic4 = new Dictionary<string, DependencyProperty>();
			dic4["Name"] = FrameworkElement.NameProperty;
			dic4["Width"] = FrameworkElement.WidthProperty;
			dic4["Height"] = FrameworkElement.HeightProperty;
			dic4["Fill"] = SolidRectangle.FillProperty;
			dic4["StrokeThickness"] = SolidRectangle.StrokeThicknessProperty;
			dic4["Stroke"] = SolidRectangle.StrokeProperty;
			dic4["IsSolidLine"] = SolidRectangle.StrokeDashArrayProperty;
			dic4["Opacity"] = UIElement.OpacityProperty;
			dic4["InnerShadow"] = SolidRectangle.InnerShadowProperty;
			dic4["InnerShadowThickness"] = SolidRectangle.InnerShadowThicknessProperty;
			dic4["OuterShadow"] = SolidRectangle.OuterShadowProperty;
			dicDependencyObjects["SolidRectangle"] = dic4;
			Dictionary<string, DependencyProperty> dic5 = new Dictionary<string, DependencyProperty>();
			dic5["Name"] = FrameworkElement.NameProperty;
			dic5["Width"] = FrameworkElement.WidthProperty;
			dic5["Height"] = FrameworkElement.HeightProperty;
			dic5["Fill"] = SolidEllipse.FillProperty;
			dic5["StrokeThickness"] = SolidEllipse.StrokeThicknessProperty;
			dic5["Stroke"] = SolidEllipse.StrokeProperty;
			dic5["IsSolidLine"] = SolidEllipse.StrokeDashArrayProperty;
			dic5["Opacity"] = UIElement.OpacityProperty;
			dic5["InnerShadow"] = SolidEllipse.InnerShadowProperty;
			dic5["InnerShadowThickness"] = SolidEllipse.InnerShadowThicknessProperty;
			dic5["OuterShadow"] = SolidEllipse.OuterShadowProperty;
			dicDependencyObjects["SolidEllipse"] = dic5;
			Dictionary<string, DependencyProperty> dic6 = new Dictionary<string, DependencyProperty>();
			dic6["Name"] = FrameworkElement.NameProperty;
			dic6["Width"] = FrameworkElement.WidthProperty;
			dic6["Height"] = FrameworkElement.HeightProperty;
			dic6["Source"] = Image.SourceProperty;
			dic6["Tag"] = FrameworkElement.TagProperty;
			dic6["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["StaticImage"] = dic6;
			Dictionary<string, DependencyProperty> dic7 = new Dictionary<string, DependencyProperty>();
			dic7["Name"] = FrameworkElement.NameProperty;
			dic7["Width"] = FrameworkElement.WidthProperty;
			dic7["Height"] = FrameworkElement.HeightProperty;
			dic7["Text"] = StaticTextBlock.TextProperty;
			dic7["FontFamily"] = Control.FontFamilyProperty;
			dic7["IsBlod"] = Control.FontWeightProperty;
			dic7["TextDecorations"] = StaticTextBlock.TextDecorationsProperty;
			dic7["FontSize"] = Control.FontSizeProperty;
			dic7["Foreground"] = Control.ForegroundProperty;
			dic7["Background"] = Control.BackgroundProperty;
			if (!IsDevelopment)
			{
				dic7["Fill"] = Control.BackgroundProperty;
			}
			dic7["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["StaticTextBlock"] = dic7;
			Dictionary<string, DependencyProperty> dic8 = new Dictionary<string, DependencyProperty>();
			dic8["Name"] = FrameworkElement.NameProperty;
			dic8["Width"] = FrameworkElement.WidthProperty;
			dic8["Height"] = FrameworkElement.HeightProperty;
			if (!IsDevelopment)
			{
				dic8["Text"] = TextBox.TextProperty;
			}
			dic8["FontFamily"] = Control.FontFamilyProperty;
			dic8["IsBlod"] = Control.FontWeightProperty;
			dic8["TextDecorations"] = TextBox.TextDecorationsProperty;
			dic8["FontSize"] = Control.FontSizeProperty;
			dic8["Foreground"] = Control.ForegroundProperty;
			dic8["Background"] = Control.BackgroundProperty;
			if (!IsDevelopment)
			{
				dic8["Fill"] = Control.BackgroundProperty;
			}
			dic8["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["StaticText"] = dic8;
			Dictionary<string, DependencyProperty> dic9 = new Dictionary<string, DependencyProperty>();
			dic9["Name"] = FrameworkElement.NameProperty;
			dic9["Width"] = FrameworkElement.WidthProperty;
			dic9["Height"] = FrameworkElement.HeightProperty;
			dic9["CornerRadius"] = CornerButton.CornerRadiusProperty;
			dic9["Text"] = ContentControl.ContentProperty;
			dic9["FontFamily"] = Control.FontFamilyProperty;
			dic9["IsBlod"] = Control.FontWeightProperty;
			dic9["FontSize"] = Control.FontSizeProperty;
			dic9["Foreground"] = Control.ForegroundProperty;
			dic9["Background"] = Control.BackgroundProperty;
			dic9["BorderThickness"] = Control.BorderThicknessProperty;
			dic9["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic9["StrokeThickness"] = Control.BorderThicknessProperty;
				dic9["Stroke"] = Control.BorderBrushProperty;
				dic9["Fill"] = Control.BackgroundProperty;
			}
			dic9["Opacity"] = UIElement.OpacityProperty;
			dic9["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic9["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic9["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["CornerButton"] = dic9;
			Dictionary<string, DependencyProperty> dic10 = new Dictionary<string, DependencyProperty>();
			dic10["Name"] = FrameworkElement.NameProperty;
			dic10["Width"] = FrameworkElement.WidthProperty;
			dic10["Height"] = FrameworkElement.HeightProperty;
			dic10["CornerRadius"] = PressButton.CornerRadiusProperty;
			dic10["Text"] = ContentControl.ContentProperty;
			dic10["FontFamily"] = Control.FontFamilyProperty;
			dic10["IsBlod"] = Control.FontWeightProperty;
			dic10["FontSize"] = Control.FontSizeProperty;
			dic10["Foreground"] = Control.ForegroundProperty;
			dic10["Background"] = Control.BackgroundProperty;
			dic10["BorderThickness"] = Control.BorderThicknessProperty;
			dic10["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic10["StrokeThickness"] = Control.BorderThicknessProperty;
				dic10["Stroke"] = Control.BorderBrushProperty;
				dic10["Fill"] = Control.BackgroundProperty;
			}
			dic10["Opacity"] = UIElement.OpacityProperty;
			dic10["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic10["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic10["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["PressButton"] = dic10;
			Dictionary<string, DependencyProperty> dic11 = new Dictionary<string, DependencyProperty>();
			dic11["Name"] = FrameworkElement.NameProperty;
			dic11["Width"] = FrameworkElement.WidthProperty;
			dic11["Height"] = FrameworkElement.HeightProperty;
			dic11["FontFamily"] = Control.FontFamilyProperty;
			dic11["FontSize"] = Control.FontSizeProperty;
			dic11["IsBlod"] = Control.FontWeightProperty;
			if (!IsDevelopment)
			{
				dic11["Fill"] = BaseSwitch.OnBackgroundProperty;
			}
			dic11["Opacity"] = UIElement.OpacityProperty;
			dic11["InnerShadow"] = BaseSwitch.InnerShadowProperty;
			dic11["InnerShadowThickness"] = BaseSwitch.InnerShadowThicknessProperty;
			dic11["OuterShadow"] = BaseSwitch.OuterShadowProperty;
			dicDependencyObjects["SwitchButton"] = dic11;
			Dictionary<string, DependencyProperty> dic12 = new Dictionary<string, DependencyProperty>();
			dic12["Name"] = FrameworkElement.NameProperty;
			dic12["Width"] = FrameworkElement.WidthProperty;
			dic12["Height"] = FrameworkElement.HeightProperty;
			dic12["FontFamily"] = Control.FontFamilyProperty;
			dic12["FontSize"] = Control.FontSizeProperty;
			dic12["IsBlod"] = Control.FontWeightProperty;
			if (!IsDevelopment)
			{
				dic12["Fill"] = BaseSwitch.OnBackgroundProperty;
			}
			dic12["Opacity"] = UIElement.OpacityProperty;
			dic12["InnerShadow"] = BaseSwitch.InnerShadowProperty;
			dic12["InnerShadowThickness"] = BaseSwitch.InnerShadowThicknessProperty;
			dic12["OuterShadow"] = BaseSwitch.OuterShadowProperty;
			dicDependencyObjects["SwitchInSlide"] = dic12;
			Dictionary<string, DependencyProperty> dic13 = new Dictionary<string, DependencyProperty>();
			dic13["Name"] = FrameworkElement.NameProperty;
			dic13["Width"] = FrameworkElement.WidthProperty;
			dic13["Height"] = FrameworkElement.HeightProperty;
			dic13["Name"] = FrameworkElement.NameProperty;
			dic13["Width"] = FrameworkElement.WidthProperty;
			dic13["Height"] = FrameworkElement.HeightProperty;
			dic13["FontFamily"] = Control.FontFamilyProperty;
			dic13["FontSize"] = Control.FontSizeProperty;
			dic13["IsBlod"] = Control.FontWeightProperty;
			if (!IsDevelopment)
			{
				dic13["Fill"] = BaseSwitch.OnBackgroundProperty;
			}
			dic13["Opacity"] = UIElement.OpacityProperty;
			dic13["InnerShadow"] = BaseSwitch.InnerShadowProperty;
			dic13["InnerShadowThickness"] = BaseSwitch.InnerShadowThicknessProperty;
			dic13["OuterShadow"] = BaseSwitch.OuterShadowProperty;
			dicDependencyObjects["SwitchOutSlide"] = dic13;
			Dictionary<string, DependencyProperty> dic14 = new Dictionary<string, DependencyProperty>();
			dic14["Name"] = FrameworkElement.NameProperty;
			dic14["Width"] = FrameworkElement.WidthProperty;
			dic14["Height"] = FrameworkElement.HeightProperty;
			dic14["FontFamily"] = Control.FontFamilyProperty;
			dic14["FontSize"] = Control.FontSizeProperty;
			dic14["IsBlod"] = Control.FontWeightProperty;
			if (!IsDevelopment)
			{
				dic14["Fill"] = BaseSwitch.OnBackgroundProperty;
			}
			dic14["Opacity"] = UIElement.OpacityProperty;
			dic14["InnerShadow"] = BaseSwitch.InnerShadowProperty;
			dic14["InnerShadowThickness"] = BaseSwitch.InnerShadowThicknessProperty;
			dic14["OuterShadow"] = BaseSwitch.OuterShadowProperty;
			dicDependencyObjects["SwitchText"] = dic14;
			Dictionary<string, DependencyProperty> dic15 = new Dictionary<string, DependencyProperty>();
			dic15["Name"] = FrameworkElement.NameProperty;
			dic15["Width"] = FrameworkElement.WidthProperty;
			dic15["Height"] = FrameworkElement.HeightProperty;
			dic15["CornerRadius"] = TabModuleButton.CornerRadiusProperty;
			dic15["Text"] = ContentControl.ContentProperty;
			dic15["FontFamily"] = Control.FontFamilyProperty;
			dic15["IsBlod"] = Control.FontWeightProperty;
			dic15["FontSize"] = Control.FontSizeProperty;
			dic15["Foreground"] = Control.ForegroundProperty;
			dic15["Background"] = Control.BackgroundProperty;
			dic15["BorderThickness"] = Control.BorderThicknessProperty;
			dic15["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic15["StrokeThickness"] = Control.BorderThicknessProperty;
				dic15["Stroke"] = Control.BorderBrushProperty;
				dic15["Fill"] = Control.BackgroundProperty;
			}
			dic15["Opacity"] = UIElement.OpacityProperty;
			dic15["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic15["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic15["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["TabModuleButton"] = dic15;
			Dictionary<string, DependencyProperty> dic16 = new Dictionary<string, DependencyProperty>();
			dic16["Name"] = FrameworkElement.NameProperty;
			dic16["Width"] = FrameworkElement.WidthProperty;
			dic16["Height"] = FrameworkElement.HeightProperty;
			dic16["CornerRadius"] = PopupButton.CornerRadiusProperty;
			dic16["Text"] = ContentControl.ContentProperty;
			dic16["FontFamily"] = Control.FontFamilyProperty;
			dic16["IsBlod"] = Control.FontWeightProperty;
			dic16["FontSize"] = Control.FontSizeProperty;
			dic16["Foreground"] = Control.ForegroundProperty;
			dic16["Background"] = Control.BackgroundProperty;
			dic16["BorderThickness"] = Control.BorderThicknessProperty;
			dic16["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic16["StrokeThickness"] = Control.BorderThicknessProperty;
				dic16["Stroke"] = Control.BorderBrushProperty;
				dic16["Fill"] = Control.BackgroundProperty;
			}
			dic16["Opacity"] = UIElement.OpacityProperty;
			dic16["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic16["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic16["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["PopupButton"] = dic16;
			Dictionary<string, DependencyProperty> dic17 = new Dictionary<string, DependencyProperty>();
			dic17["Name"] = FrameworkElement.NameProperty;
			dic17["Width"] = FrameworkElement.WidthProperty;
			dic17["Height"] = FrameworkElement.HeightProperty;
			dic17["FontFamily"] = Control.FontFamilyProperty;
			dic17["IsBlod"] = Control.FontWeightProperty;
			dic17["TextDecorations"] = TextBox.TextDecorationsProperty;
			dic17["FontSize"] = Control.FontSizeProperty;
			dic17["Foreground"] = Control.ForegroundProperty;
			dic17["Background"] = Control.BackgroundProperty;
			dic17["Opacity"] = UIElement.OpacityProperty;
			if (!IsDevelopment)
			{
				dic17["StrokeThickness"] = Control.BorderThicknessProperty;
				dic17["Stroke"] = Control.BorderBrushProperty;
				dic17["Fill"] = Control.BackgroundProperty;
			}
			dicDependencyObjects["TextBox"] = dic17;
			Dictionary<string, DependencyProperty> dic18 = new Dictionary<string, DependencyProperty>();
			dic18["Name"] = FrameworkElement.NameProperty;
			dic18["Width"] = FrameworkElement.WidthProperty;
			dic18["Height"] = FrameworkElement.HeightProperty;
			dic18["FontFamily"] = Control.FontFamilyProperty;
			dic18["IsBlod"] = Control.FontWeightProperty;
			dic18["TextDecorations"] = TextBox.TextDecorationsProperty;
			dic18["FontSize"] = Control.FontSizeProperty;
			dic18["Foreground"] = Control.ForegroundProperty;
			dic18["Background"] = Control.BackgroundProperty;
			dic18["BorderThickness"] = Control.BorderThicknessProperty;
			dic18["BorderBrush"] = Control.BorderBrushProperty;
			dic18["Opacity"] = UIElement.OpacityProperty;
			dic18["InnerShadow"] = DataTextBox.InnerShadowProperty;
			dic18["InnerShadowThickness"] = DataTextBox.InnerShadowThicknessProperty;
			dic18["OuterShadow"] = DataTextBox.OuterShadowProperty;
			if (!IsDevelopment)
			{
				dic18["StrokeThickness"] = Control.BorderThicknessProperty;
				dic18["Stroke"] = Control.BorderBrushProperty;
				dic18["Fill"] = Control.BackgroundProperty;
			}
			dicDependencyObjects["DataTextBox"] = dic18;
			Dictionary<string, DependencyProperty> dic19 = new Dictionary<string, DependencyProperty>();
			dic19["Name"] = FrameworkElement.NameProperty;
			dic19["Width"] = FrameworkElement.WidthProperty;
			dic19["Height"] = FrameworkElement.HeightProperty;
			dic19["FontFamily"] = Control.FontFamilyProperty;
			dic19["IsBlod"] = Control.FontWeightProperty;
			dic19["TextDecorations"] = DataTextBlock.TextDecorationsProperty;
			dic19["FontSize"] = Control.FontSizeProperty;
			dic19["Foreground"] = Control.ForegroundProperty;
			dic19["Background"] = Control.BackgroundProperty;
			dic19["BorderThickness"] = Control.BorderThicknessProperty;
			dic19["BorderBrush"] = Control.BorderBrushProperty;
			dic19["Opacity"] = UIElement.OpacityProperty;
			if (!IsDevelopment)
			{
				dic19["StrokeThickness"] = Control.BorderThicknessProperty;
				dic19["Stroke"] = Control.BorderBrushProperty;
				dic19["Fill"] = Control.BackgroundProperty;
			}
			dic19["InnerShadow"] = DataTextBlock.InnerShadowProperty;
			dic19["InnerShadowThickness"] = DataTextBlock.InnerShadowThicknessProperty;
			dic19["OuterShadow"] = DataTextBlock.OuterShadowProperty;
			dicDependencyObjects["DataTextBlock"] = dic19;
			Dictionary<string, DependencyProperty> dic20 = new Dictionary<string, DependencyProperty>();
			dic20["Name"] = FrameworkElement.NameProperty;
			dic20["Width"] = FrameworkElement.WidthProperty;
			dic20["Height"] = FrameworkElement.HeightProperty;
			dic20["FontFamily"] = Control.FontFamilyProperty;
			dic20["IsBlod"] = Control.FontWeightProperty;
			dic20["TextDecorations"] = TextBox.TextDecorationsProperty;
			dic20["FontSize"] = Control.FontSizeProperty;
			dic20["Foreground"] = Control.ForegroundProperty;
			dic20["Background"] = Control.BackgroundProperty;
			dic20["BorderThickness"] = Control.BorderThicknessProperty;
			dic20["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic20["StrokeThickness"] = Control.BorderThicknessProperty;
				dic20["Stroke"] = Control.BorderBrushProperty;
				dic20["Fill"] = Control.BackgroundProperty;
			}
			dic20["Opacity"] = UIElement.OpacityProperty;
			dic20["InnerShadow"] = RWTextBox.InnerShadowProperty;
			dic20["InnerShadowThickness"] = RWTextBox.InnerShadowThicknessProperty;
			dic20["OuterShadow"] = RWTextBox.OuterShadowProperty;
			dicDependencyObjects["RWTextBox"] = dic20;
			Dictionary<string, DependencyProperty> dic21 = new Dictionary<string, DependencyProperty>();
			dic21["Name"] = FrameworkElement.NameProperty;
			dic21["Width"] = FrameworkElement.WidthProperty;
			dic21["Height"] = FrameworkElement.HeightProperty;
			dic21["Opacity"] = UIElement.OpacityProperty;
			dic21["InnerShadow"] = EllipseLamp.InnerShadowProperty;
			dic21["InnerShadowThickness"] = EllipseLamp.InnerShadowThicknessProperty;
			dic21["OuterShadow"] = EllipseLamp.OuterShadowProperty;
			dicDependencyObjects["EllipseLamp"] = dic21;
			Dictionary<string, DependencyProperty> dic22 = new Dictionary<string, DependencyProperty>();
			dic22["Name"] = FrameworkElement.NameProperty;
			dic22["Width"] = FrameworkElement.WidthProperty;
			dic22["Height"] = FrameworkElement.HeightProperty;
			dic22["CornerRadius"] = CommonLamp.CornerRadiusProperty;
			dic22["Opacity"] = UIElement.OpacityProperty;
			dic22["InnerShadow"] = CommonLamp.InnerShadowProperty;
			dic22["InnerShadowThickness"] = CommonLamp.InnerShadowThicknessProperty;
			dic22["OuterShadow"] = CommonLamp.OuterShadowProperty;
			dicDependencyObjects["CommonLamp"] = dic22;
			Dictionary<string, DependencyProperty> dic23 = new Dictionary<string, DependencyProperty>();
			dic23["Name"] = FrameworkElement.NameProperty;
			dic23["Width"] = FrameworkElement.WidthProperty;
			dic23["Height"] = FrameworkElement.HeightProperty;
			dic23["FontFamily"] = Control.FontFamilyProperty;
			dic23["IsBlod"] = Control.FontWeightProperty;
			dic23["TextDecorations"] = DynamicText.TextDecorationsProperty;
			dic23["FontSize"] = Control.FontSizeProperty;
			if (!IsDevelopment)
			{
				dic23["Foreground"] = Control.ForegroundProperty;
				dic23["Background"] = Control.BackgroundProperty;
				dic23["Fill"] = Control.BackgroundProperty;
			}
			dic23["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["DynamicText"] = dic23;
			Dictionary<string, DependencyProperty> dic24 = new Dictionary<string, DependencyProperty>();
			dic24["Name"] = FrameworkElement.NameProperty;
			dic24["Width"] = FrameworkElement.WidthProperty;
			dic24["Height"] = FrameworkElement.HeightProperty;
			dic24["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["Image"] = dic24;
			Dictionary<string, DependencyProperty> dic25 = new Dictionary<string, DependencyProperty>();
			dic25["Name"] = FrameworkElement.NameProperty;
			dic25["Width"] = FrameworkElement.WidthProperty;
			dic25["Height"] = FrameworkElement.HeightProperty;
			dic25["SelectedValue"] = Selector.SelectedValueProperty;
			dic25["Opacity"] = UIElement.OpacityProperty;
			dic25["FontFamily"] = Control.FontFamilyProperty;
			dic25["IsBlod"] = Control.FontWeightProperty;
			dic25["TextDecorations"] = StaticTextBlock.TextDecorationsProperty;
			dic25["FontSize"] = Control.FontSizeProperty;
			dic25["Foreground"] = Control.ForegroundProperty;
			dic25["Background"] = Control.BackgroundProperty;
			dic25["BorderThickness"] = Control.BorderThicknessProperty;
			dic25["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic25["StrokeThickness"] = Control.BorderThicknessProperty;
				dic25["Stroke"] = Control.BorderBrushProperty;
				dic25["Fill"] = Control.BackgroundProperty;
			}
			dic25["InnerShadow"] = ShadowComboxBox.InnerShadowProperty;
			dic25["InnerShadowThickness"] = ShadowComboxBox.InnerShadowThicknessProperty;
			dic25["OuterShadow"] = ShadowComboxBox.OuterShadowProperty;
			dicDependencyObjects["ShadowComboxBox"] = dic25;
			Dictionary<string, DependencyProperty> dic26 = new Dictionary<string, DependencyProperty>();
			dic26["Name"] = FrameworkElement.NameProperty;
			dic26["Width"] = FrameworkElement.WidthProperty;
			dic26["Height"] = FrameworkElement.HeightProperty;
			dic26["DateTime"] = SYCDateAndTimePicker.SYCDateTimePicker.SelectedItemProperty;
			dic26["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["SYCDateTimePicker"] = dic26;
			Dictionary<string, DependencyProperty> dic27 = new Dictionary<string, DependencyProperty>();
			dic27["Name"] = FrameworkElement.NameProperty;
			dic27["Width"] = FrameworkElement.WidthProperty;
			dic27["Height"] = FrameworkElement.HeightProperty;
			dic27["DateTime"] = AssociateDateTimePicker.SelectedDateTimeProperty;
			dic27["Opacity"] = UIElement.OpacityProperty;
			dic27["FontFamily"] = Control.FontFamilyProperty;
			dic27["IsBlod"] = Control.FontWeightProperty;
			dic27["TextDecorations"] = AssociateDateTimePicker.TextDecorationsProperty;
			dic27["FontSize"] = Control.FontSizeProperty;
			dic27["Foreground"] = Control.ForegroundProperty;
			dic27["Background"] = Control.BackgroundProperty;
			dic27["BorderThickness"] = Control.BorderThicknessProperty;
			dic27["BorderBrush"] = Control.BorderBrushProperty;
			if (!IsDevelopment)
			{
				dic27["StrokeThickness"] = Control.BorderThicknessProperty;
				dic27["Stroke"] = Control.BorderBrushProperty;
				dic27["Fill"] = Control.BackgroundProperty;
			}
			dic27["InnerShadow"] = AssociateDateTimePicker.InnerShadowProperty;
			dic27["InnerShadowThickness"] = AssociateDateTimePicker.InnerShadowThicknessProperty;
			dic27["OuterShadow"] = AssociateDateTimePicker.OuterShadowProperty;
			dicDependencyObjects["AssociateDateTimePicker"] = dic27;
			Dictionary<string, DependencyProperty> dic28 = new Dictionary<string, DependencyProperty>();
			dic28["Name"] = FrameworkElement.NameProperty;
			dic28["Width"] = FrameworkElement.WidthProperty;
			dic28["Height"] = FrameworkElement.HeightProperty;
			dic28["CornerRadius"] = OutputButton.CornerRadiusProperty;
			dic28["Text"] = ContentControl.ContentProperty;
			dic28["FontFamily"] = Control.FontFamilyProperty;
			dic28["IsBlod"] = Control.FontWeightProperty;
			dic28["FontSize"] = Control.FontSizeProperty;
			dic28["Foreground"] = Control.ForegroundProperty;
			dic28["Background"] = Control.BackgroundProperty;
			if (!IsDevelopment)
			{
				dic28["Fill"] = Control.BackgroundProperty;
				dic28["StrokeThickness"] = Control.BorderThicknessProperty;
				dic28["Stroke"] = Control.BorderBrushProperty;
			}
			dic28["BorderThickness"] = Control.BorderThicknessProperty;
			dic28["BorderBrush"] = Control.BorderBrushProperty;
			dic28["Opacity"] = UIElement.OpacityProperty;
			dic28["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic28["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic28["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["OutputButton"] = dic28;
			Dictionary<string, DependencyProperty> dic29 = new Dictionary<string, DependencyProperty>();
			dic29["Name"] = FrameworkElement.NameProperty;
			dic29["Width"] = FrameworkElement.WidthProperty;
			dic29["Height"] = FrameworkElement.HeightProperty;
			dic29["CornerRadius"] = QueryButton.CornerRadiusProperty;
			dic29["Text"] = ContentControl.ContentProperty;
			dic29["FontFamily"] = Control.FontFamilyProperty;
			dic29["IsBlod"] = Control.FontWeightProperty;
			dic29["FontSize"] = Control.FontSizeProperty;
			dic29["Foreground"] = Control.ForegroundProperty;
			dic29["Background"] = Control.BackgroundProperty;
			if (!IsDevelopment)
			{
				dic29["Fill"] = Control.BackgroundProperty;
				dic29["StrokeThickness"] = Control.BorderThicknessProperty;
				dic29["Stroke"] = Control.BorderBrushProperty;
			}
			dic29["BorderThickness"] = Control.BorderThicknessProperty;
			dic29["BorderBrush"] = Control.BorderBrushProperty;
			dic29["Opacity"] = UIElement.OpacityProperty;
			dic29["InnerShadow"] = BaseButton.InnerShadowProperty;
			dic29["InnerShadowThickness"] = BaseButton.InnerShadowThicknessProperty;
			dic29["OuterShadow"] = BaseButton.OuterShadowProperty;
			dicDependencyObjects["QueryButton"] = dic29;
			Dictionary<string, DependencyProperty> dic30 = new Dictionary<string, DependencyProperty>();
			dic30["Name"] = FrameworkElement.NameProperty;
			dic30["Width"] = FrameworkElement.WidthProperty;
			dic30["Height"] = FrameworkElement.HeightProperty;
			dic30["CornerRadius"] = PrintingButton.CornerRadiusProperty;
			dic30["Text"] = ContentControl.ContentProperty;
			dic30["FontFamily"] = Control.FontFamilyProperty;
			dic30["IsBlod"] = Control.FontWeightProperty;
			dic30["FontSize"] = Control.FontSizeProperty;
			if (!IsDevelopment)
			{
				dic30["Foreground"] = Control.ForegroundProperty;
				dic30["Background"] = Control.BackgroundProperty;
				dic30["Fill"] = Control.BackgroundProperty;
			}
			dic30["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["PrintingButton"] = dic30;
			Dictionary<string, DependencyProperty> dic31 = new Dictionary<string, DependencyProperty>();
			dic31["Name"] = FrameworkElement.NameProperty;
			dic31["Width"] = FrameworkElement.WidthProperty;
			dic31["Height"] = FrameworkElement.HeightProperty;
			dic31["HitText"] = TextImport.HitTextProperty;
			dic31["InputText"] = TextBox.TextProperty;
			dic31["FontFamily"] = Control.FontFamilyProperty;
			dic31["IsBlod"] = Control.FontWeightProperty;
			dic31["TextDecorations"] = TextBox.TextDecorationsProperty;
			dic31["FontSize"] = Control.FontSizeProperty;
			dic31["Foreground"] = Control.ForegroundProperty;
			dic31["Background"] = Control.BackgroundProperty;
			dic31["BorderThickness"] = Control.BorderThicknessProperty;
			dic31["BorderBrush"] = Control.BorderBrushProperty;
			dic31["Opacity"] = UIElement.OpacityProperty;
			if (!IsDevelopment)
			{
				dic31["StrokeThickness"] = Control.BorderThicknessProperty;
				dic31["Stroke"] = Control.BorderBrushProperty;
				dic31["Fill"] = Control.BackgroundProperty;
			}
			dic31["InnerShadow"] = TextImport.InnerShadowProperty;
			dic31["InnerShadowThickness"] = TextImport.InnerShadowThicknessProperty;
			dic31["OuterShadow"] = TextImport.OuterShadowProperty;
			dicDependencyObjects["TextImport"] = dic31;
			Dictionary<string, DependencyProperty> dic32 = new Dictionary<string, DependencyProperty>();
			dic32["Name"] = FrameworkElement.NameProperty;
			dic32["Width"] = FrameworkElement.WidthProperty;
			dic32["Height"] = FrameworkElement.HeightProperty;
			dic32["Media"] = Image.SourceProperty;
			dic32["Source"] = MediaUserControl.MediaSourceProperty;
			dic32["Tag"] = FrameworkElement.TagProperty;
			dic32["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["MediaUserControl"] = dic32;
			dicDependencyObjects["SYCMediaPlayer"] = dic32;
			Func<Dictionary<string, DependencyProperty>> propMaker = () => new Dictionary<string, DependencyProperty>
			{
				["Name"] = FrameworkElement.NameProperty,
				["Width"] = FrameworkElement.WidthProperty,
				["Height"] = FrameworkElement.HeightProperty,
				["Fill"] = ProductFlowWraper.FillProperty,
				["StrokeThickness"] = ProductFlowWraper.StrokeThicknessProperty,
				["Stroke"] = ProductFlowWraper.StrokeProperty,
				["Opacity"] = UIElement.OpacityProperty,
				["IsSolidLine"] = ProductFlowWraper.StrokeDashArrayProperty,
				["InnerShadow"] = ProductFlowWraper.InnerShadowProperty,
				["InnerShadowThickness"] = ProductFlowWraper.InnerShadowThicknessProperty,
				["OuterShadow"] = ProductFlowWraper.OuterShadowProperty
			};
			dicDependencyObjects["ProductFlowWraper"] = propMaker();
			dicDependencyObjects["MovableProductFlowWraper"] = propMaker();
			Dictionary<string, DependencyProperty> dic33 = new Dictionary<string, DependencyProperty>();
			dic33["Name"] = FrameworkElement.NameProperty;
			dic33["Width"] = FrameworkElement.WidthProperty;
			dic33["Height"] = FrameworkElement.HeightProperty;
			dic33["HitText"] = TextImport.HitTextProperty;
			dic33["InputText"] = TextBox.TextProperty;
			dic33["FontFamily"] = Control.FontFamilyProperty;
			dic33["IsBlod"] = Control.FontWeightProperty;
			dic33["TextDecorations"] = AssociateNumerical.TextDecorationsProperty;
			dic33["FontSize"] = Control.FontSizeProperty;
			dic33["Foreground"] = Control.ForegroundProperty;
			dic33["Background"] = Control.BackgroundProperty;
			dic33["BorderThickness"] = AssociateNumerical.GlobalBorderThicknessProperty;
			dic33["BorderBrush"] = AssociateNumerical.GlobalBorderBrushProperty;
			dic33["Opacity"] = UIElement.OpacityProperty;
			if (!IsDevelopment)
			{
				dic33["StrokeThickness"] = AssociateNumerical.GlobalBorderThicknessProperty;
				dic33["Stroke"] = AssociateNumerical.GlobalBorderBrushProperty;
				dic33["Fill"] = Control.BackgroundProperty;
			}
			dic33["InnerShadow"] = AssociateNumerical.InnerShadowProperty;
			dic33["InnerShadowThickness"] = AssociateNumerical.InnerShadowThicknessProperty;
			dic33["OuterShadow"] = AssociateNumerical.OuterShadowProperty;
			dicDependencyObjects["AssociateNumerical"] = dic33;
			Dictionary<string, DependencyProperty> dic34 = new Dictionary<string, DependencyProperty>();
			dic34["Name"] = FrameworkElement.NameProperty;
			dic34["Width"] = FrameworkElement.WidthProperty;
			dic34["Height"] = FrameworkElement.HeightProperty;
			dic34["FontFamily"] = Control.FontFamilyProperty;
			dic34["IsBlod"] = Control.FontWeightProperty;
			dic34["TextDecorations"] = AlarmUserControl.TextDecorationsProperty;
			dic34["CornerRadius"] = AlarmUserControl.WraperCornerRadiusProperty;
			dic34["FontSize"] = Control.FontSizeProperty;
			dic34["Foreground"] = Control.ForegroundProperty;
			dic34["Background"] = AlarmUserControl.WraperBackgroundProperty;
			dic34["ItemBackground"] = AlarmUserControl.ItemBackgroundProperty;
			dic34["BorderThickness"] = AlarmUserControl.WraperBorderThicknessProperty;
			dic34["BorderBrush"] = AlarmUserControl.WraperBorderBrushProperty;
			if (!IsDevelopment)
			{
				dic34["StrokeThickness"] = AlarmUserControl.WraperBorderThicknessProperty;
				dic34["Stroke"] = AlarmUserControl.WraperBorderBrushProperty;
				dic34["Fill"] = AlarmUserControl.WraperBackgroundProperty;
			}
			dic34["HeaderFontFamily"] = AlarmUserControl.HeaderFontFamilyProperty;
			dic34["HeaderFontSize"] = AlarmUserControl.HeaderFontSizeProperty;
			dic34["HeaderIsBlod"] = AlarmUserControl.HeaderFontWeightProperty;
			dic34["HeaderForeground"] = AlarmUserControl.HeaderForegroundProperty;
			dic34["HeaderTextDecorations"] = AlarmUserControl.HeaderTextDecorationsProperty;
			dic34["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["AlarmUserControl"] = dic34;
			Dictionary<string, DependencyProperty> dic35 = new Dictionary<string, DependencyProperty>();
			dic35["Name"] = FrameworkElement.NameProperty;
			dic35["Width"] = FrameworkElement.WidthProperty;
			dic35["Height"] = FrameworkElement.HeightProperty;
			dic35["Fill"] = FlowPipe.FillProperty;
			if (IsDevelopment)
			{
				dic35["FlowPipeStyle"] = FlowPipe.FillProperty;
				dic35["FlowPipeRotateSwap"] = UIElement.RenderTransformProperty;
			}
			dic35["LineStroke"] = FlowPipe.LineStrokeProperty;
			dic35["Opacity"] = UIElement.OpacityProperty;
			dic35["InnerShadow"] = FlowPipe.InnerShadowProperty;
			dic35["InnerShadowThickness"] = FlowPipe.InnerShadowThicknessProperty;
			dic35["OuterShadow"] = FlowPipe.OuterShadowProperty;
			dicDependencyObjects["FlowPipe"] = dic35;
			Dictionary<string, DependencyProperty> dic36 = new Dictionary<string, DependencyProperty>();
			dic36["Name"] = FrameworkElement.NameProperty;
			dic36["Width"] = FrameworkElement.WidthProperty;
			dic36["Height"] = FrameworkElement.HeightProperty;
			dic36["Fill"] = Tank.FillProperty;
			if (!IsDevelopment)
			{
				dic36["LiquidFill"] = Tank.LiquidFillProperty;
			}
			dic36["CornerRadius"] = Tank.CornerRadiusProperty;
			dic36["TankWall"] = Tank.TankWallProperty;
			dic36["TankWallFill"] = Tank.TankWallFillProperty;
			dic36["CornerRadius"] = Tank.CornerRadiusProperty;
			dic36["Opacity"] = UIElement.OpacityProperty;
			dicDependencyObjects["Tank"] = dic36;
			Dictionary<string, DependencyProperty> dic37 = new Dictionary<string, DependencyProperty>();
			dic37["Name"] = FrameworkElement.NameProperty;
			dic37["Width"] = FrameworkElement.WidthProperty;
			dic37["Height"] = FrameworkElement.HeightProperty;
			dic37["FontFamily"] = Control.FontFamilyProperty;
			dic37["IsBlod"] = Control.FontWeightProperty;
			dic37["TextDecorations"] = MatrixGrid.TextDecorationsProperty;
			dic37["FontSize"] = Control.FontSizeProperty;
			dic37["Foreground"] = Control.ForegroundProperty;
			dic37["Background"] = MatrixGrid.CellFillProperty;
			dic37["BorderThickness"] = Control.BorderThicknessProperty;
			dic37["BorderBrush"] = Control.BorderBrushProperty;
			dic37["AdjustmentValue"] = MatrixGrid.AdjustmentValueProperty;
			dic37["SpaceRowHeight"] = MatrixGrid.SpaceRowHeightProperty;
			dic37["SpaceColumnWidth"] = MatrixGrid.SpaceColumnWidthProperty;
			dic37["IsEnabled"] = UIElement.IsEnabledProperty;
			if (!IsDevelopment)
			{
				dic37["Fill"] = MatrixGrid.CellFillProperty;
				dic37["StrokeThickness"] = Control.BorderThicknessProperty;
				dic37["Stroke"] = Control.BorderBrushProperty;
			}
			dic37["Opacity"] = UIElement.OpacityProperty;
			dic37["InnerShadow"] = MatrixGrid.InnerShadowProperty;
			dic37["InnerShadowThickness"] = MatrixGrid.InnerShadowThicknessProperty;
			dic37["OuterShadow"] = MatrixGrid.OuterShadowProperty;
			dicDependencyObjects["MatrixGrid"] = dic37;
			Dictionary<string, DependencyProperty> dic38 = new Dictionary<string, DependencyProperty>();
			dic38["Name"] = FrameworkElement.NameProperty;
			dic38["Width"] = FrameworkElement.WidthProperty;
			dic38["Height"] = FrameworkElement.HeightProperty;
			dic38["FontFamily"] = Control.FontFamilyProperty;
			dic38["IsBlod"] = Control.FontWeightProperty;
			dic38["TextDecorations"] = MatrixGrid.TextDecorationsProperty;
			dic38["FontSize"] = Control.FontSizeProperty;
			dic38["Foreground"] = Control.ForegroundProperty;
			dic38["Background"] = MatrixGrid.CellFillProperty;
			dic38["BorderThickness"] = Control.BorderThicknessProperty;
			dic38["BorderBrush"] = Control.BorderBrushProperty;
			dic38["AdjustmentValue"] = MatrixGrid.AdjustmentValueProperty;
			dic38["SpaceRowHeight"] = MatrixGrid.SpaceRowHeightProperty;
			dic38["SpaceColumnWidth"] = MatrixGrid.SpaceColumnWidthProperty;
			dic38["IsEnabled"] = UIElement.IsEnabledProperty;
			if (!IsDevelopment)
			{
				dic38["Fill"] = MatrixGrid.CellFillProperty;
				dic38["StrokeThickness"] = Control.BorderThicknessProperty;
				dic38["Stroke"] = Control.BorderBrushProperty;
			}
			dic38["Opacity"] = UIElement.OpacityProperty;
			dic38["InnerShadow"] = MatrixGrid.InnerShadowProperty;
			dic38["InnerShadowThickness"] = MatrixGrid.InnerShadowThicknessProperty;
			dic38["OuterShadow"] = MatrixGrid.OuterShadowProperty;
			dicDependencyObjects["MatrixGridSet"] = dic38;
		}
	}

	private bool DataConvert(string argControlType, string argProperty, string argValue, ref object result)
	{
		result = null;
		if (argValue != null)
		{
			try
			{
				switch (argProperty)
				{
				case "Fill":
				case "Stroke":
				case "Foreground":
				case "HeaderForeground":
				case "ItemBackground":
				case "OnForeground":
				case "OffForeground":
				case "Background":
				case "LineStroke":
				case "LiquidFill":
					result = new SolidColorBrush((Color)ColorConverter.ConvertFromString(argValue));
					break;
				case "Width":
				case "Height":
				case "Top":
				case "Left":
				case "Opacity":
				case "FontSize":
				case "HeaderFontSize":
					result = Convert.ToDouble(argValue);
					break;
				case "StrokeThickness":
				case "BorderThickness":
					switch (argControlType)
					{
					case "Line":
					case "Rectangle":
					case "Ellipse":
					case "SolidRectangle":
					case "SolidEllipse":
					case "ProductFlowWraper":
					case "MovableProductFlowWraper":
						result = Convert.ToDouble(argValue);
						break;
					default:
					{
						double tmp2 = Convert.ToDouble(argValue);
						result = new Thickness(tmp2);
						break;
					}
					}
					break;
				case "IsSolidLine":
					if (argValue.ToLower() == "true" || argValue == "1")
					{
						result = new DoubleCollection();
						break;
					}
					if (argValue.ToLower() == "false" || argValue == "0")
					{
						result = new DoubleCollection(new List<double> { 1.0, 4.0 });
						break;
					}
					return false;
				case "Source":
					if (!System.IO.Path.IsPathRooted(argValue))
					{
						argValue = System.IO.Path.Combine(ConfigurationManager.AppSettings["ProjectPath"], argValue);
					}
					result = new Uri(argValue);
					break;
				case "Tag":
					result = argValue;
					break;
				case "Text":
					result = argValue;
					break;
				case "FontFamily":
				case "HeaderFontFamily":
					if (argValue.Contains("思源"))
					{
						result = new FontFamily(new Uri("pack://application:,,,/"), argValue);
					}
					else
					{
						result = new FontFamily(argValue);
					}
					break;
				case "IsBlod":
				case "HeaderIsBlod":
					if (argValue.ToLower() == "true" || argValue == "1")
					{
						result = FontWeights.Bold;
						break;
					}
					if (argValue.ToLower() == "false" || argValue == "0")
					{
						result = FontWeights.Normal;
						break;
					}
					return false;
				case "TextDecorations":
				case "HeaderTextDecorations":
					if (argValue.ToLower() == "true" || argValue == "1")
					{
						result = TextDecorations.Underline;
					}
					else
					{
						result = null;
					}
					break;
				case "CornerRadius":
				{
					double tmp = Convert.ToDouble(argValue);
					result = new CornerRadius(tmp);
					break;
				}
				case "HitText":
					result = argValue;
					break;
				case "IsEnabled":
					if (argValue.ToLower() == "true" || argValue == "1")
					{
						result = true;
					}
					else
					{
						result = false;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				SYCLog.Error($"Convert方法出错，转换属性：{argProperty}        转换值：{argValue}" + ex.ToString());
				return false;
			}
		}
		return true;
	}

	public void SetProperty(string argName, string argProperty, string argValue)
	{
		if (string.IsNullOrEmpty(argName) || string.IsNullOrEmpty(argProperty))
		{
			SYCLog.InfoFormatted("操作无效，<{0}>控件或<{1}>属性值为空！", argName, argProperty);
			return;
		}
		try
		{
			bool result = false;
			if (dicControls != null && dicControls.ContainsKey(argName))
			{
				DependencyObject obj = dicControls[argName];
				if (obj != null)
				{
					string type = obj.GetType().Name;
					if (dicDependencyObjects != null && dicDependencyObjects.ContainsKey(type))
					{
						Dictionary<string, DependencyProperty> dic = dicDependencyObjects[type];
						if (dic.ContainsKey(argProperty))
						{
							DependencyProperty pro = dic[argProperty];
							object value = null;
							if (DataConvert(type, argProperty, argValue, ref value))
							{
								if (argProperty == "IsBlod")
								{
									FontFamily fontfamily = null;
									if (obj is Control)
									{
										fontfamily = (obj as Control).FontFamily;
									}
									if (fontfamily != null && fontfamily.Source.Contains("思源黑体"))
									{
										if (argValue.ToLower() == "true" || argValue == "1")
										{
											string path = "Resources/#思源黑体 CN Bold";
											if (!IsDevelopment)
											{
												path = "ResourceDictionary/#思源黑体 CN Bold";
											}
											FontFamily ff = new FontFamily(new Uri("pack://application:,,,/"), path);
											SetValue(obj, Control.FontFamilyProperty, ff);
										}
										else if (argValue.ToLower() == "false" || argValue == "0")
										{
											string path2 = "Resources/#思源黑体 CN Normal";
											if (!IsDevelopment)
											{
												path2 = "ResourceDictionary/#思源黑体 CN Normal";
											}
											FontFamily ff2 = new FontFamily(new Uri("pack://application:,,,/"), path2);
											SetValue(obj, Control.FontFamilyProperty, ff2);
										}
									}
								}
								else if (argProperty == "HeaderIsBlod")
								{
									FontFamily fontfamily2 = null;
									if (obj is AlarmUserControl)
									{
										fontfamily2 = (obj as AlarmUserControl).HeaderFontFamily;
									}
									if (fontfamily2 != null && fontfamily2.Source.Contains("思源黑体"))
									{
										if (argValue.ToLower() == "true" || argValue == "1")
										{
											string path3 = "Resources/#思源黑体 CN Bold";
											if (!IsDevelopment)
											{
												path3 = "ResourceDictionary/#思源黑体 CN Bold";
											}
											FontFamily ff3 = new FontFamily(new Uri("pack://application:,,,/"), path3);
											SetValue(obj, AlarmUserControl.HeaderFontFamilyProperty, ff3);
										}
										else if (argValue.ToLower() == "false" || argValue == "0")
										{
											string path4 = "Resources/#思源黑体 CN Normal";
											if (!IsDevelopment)
											{
												path4 = "ResourceDictionary/#思源黑体 CN Normal";
											}
											FontFamily ff4 = new FontFamily(new Uri("pack://application:,,,/"), path4);
											SetValue(obj, AlarmUserControl.HeaderFontFamilyProperty, ff4);
										}
									}
								}
								result = SetValue(obj, pro, value);
								if (result && SYCLog.IsLogAll)
								{
									SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>成功", argName, argProperty, argValue);
									return;
								}
							}
						}
					}
				}
			}
			if (!result)
			{
				SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>失败", argName, argProperty, argValue);
			}
		}
		catch (Exception ex)
		{
			SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>失败:{3}", argName, argProperty, argValue, ex);
		}
	}

	public void SetProperty(string argName, string argProperty, object argValue)
	{
		if (string.IsNullOrEmpty(argName) || string.IsNullOrEmpty(argProperty))
		{
			SYCLog.InfoFormatted("操作无效，<{0}>控件或<{1}>属性值为空！", argName, argProperty);
		}
		else
		{
			if (dicControls == null || !dicControls.ContainsKey(argName))
			{
				return;
			}
			DependencyObject obj = dicControls[argName];
			if (obj == null)
			{
				return;
			}
			if (obj is Control)
			{
				_ = (obj as Control).FontFamily;
			}
			string type = obj.GetType().Name;
			if (dicDependencyObjects == null || !dicDependencyObjects.ContainsKey(type))
			{
				return;
			}
			Dictionary<string, DependencyProperty> dic = dicDependencyObjects[type];
			if (!dic.ContainsKey(argProperty))
			{
				return;
			}
			try
			{
				DependencyProperty pro = dic[argProperty];
				obj.SetValue(pro, argValue);
				if (SYCLog.IsLogAll)
				{
					SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>成功", argName, argProperty, argValue);
				}
			}
			catch
			{
				SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>失败", argName, argProperty, argValue);
			}
		}
	}

	public void SetContainerProperty(string argName, string argProperty, string argValue)
	{
		if (string.IsNullOrEmpty(argName) || string.IsNullOrEmpty(argProperty))
		{
			SYCLog.InfoFormatted("操作无效，<{0}>容器控件或<{1}>属性值为空！", argName, argProperty);
			return;
		}
		bool result = false;
		if (dicContainerControls != null && dicContainerControls.ContainsKey(argName))
		{
			DependencyObject objContainer = dicContainerControls[argName];
			object value = null;
			switch (argProperty)
			{
			case "Width":
				if (DataConvert("ContentControl", argProperty, argValue, ref value))
				{
					result = SetValue(objContainer, FrameworkElement.WidthProperty, value);
				}
				break;
			case "Height":
				if (DataConvert("ContentControl", argProperty, argValue, ref value))
				{
					result = SetValue(objContainer, FrameworkElement.HeightProperty, value);
				}
				break;
			case "Left":
				if (DataConvert("ContentControl", argProperty, argValue, ref value))
				{
					objContainer.SetValue(Canvas.LeftProperty, value);
					result = true;
				}
				break;
			case "Top":
				if (DataConvert("ContentControl", argProperty, argValue, ref value))
				{
					objContainer.SetValue(Canvas.TopProperty, value);
					result = true;
				}
				break;
			}
		}
		if (!result)
		{
			SYCLog.InfoFormatted("<{0}>控件设置<{1}>属性值<{2}>失败", argName, argProperty, argValue);
		}
	}

	private bool SetValue(DependencyObject argObj, DependencyProperty argDp, object argValue)
	{
		try
		{
			if (argObj != null && argDp != null)
			{
				if (argDp == Image.SourceProperty)
				{
					BitmapImage bi = new BitmapImage((Uri)argValue);
					ImageBehavior.SetAnimatedSource((Image)argObj, bi);
				}
				else
				{
					if (!argDp.Name.StartsWith("Header") && argValue != null && argValue.ToString().Contains("思源黑体"))
					{
						string type = argObj.GetType().Name;
						argDp = dicDependencyObjects[type]["FontFamily"];
					}
					argObj.SetValue(argDp, argValue);
				}
				return true;
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("SetValue Error:" + ex.ToString());
		}
		return false;
	}

	public object GetProperty(string argName, string argProperty)
	{
		if (string.IsNullOrEmpty(argName) || string.IsNullOrEmpty(argProperty))
		{
			SYCLog.InfoFormatted("操作无效，<{0}>控件或<{1}>属性值为空！", argName, argProperty);
			return null;
		}
		try
		{
			if (dicControls != null && dicControls.ContainsKey(argName))
			{
				DependencyObject obj = dicControls[argName];
				if (obj != null)
				{
					string type = obj.GetType().Name;
					if (dicDependencyObjects != null && dicDependencyObjects.ContainsKey(type))
					{
						Dictionary<string, DependencyProperty> dic = dicDependencyObjects[type];
						if (dic.ContainsKey(argProperty))
						{
							DependencyProperty pro = dic[argProperty];
							object result = GetValue(obj, pro);
							if (SYCLog.IsLogAll)
							{
								SYCLog.InfoFormatted("<{0}>控件获取<{1}>属性值成功", argName, argProperty);
							}
							return result;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.InfoFormatted("<{0}>控件获取<{1}>属性值失败：{2}", argName, argProperty, ex);
		}
		return null;
	}

	private object GetValue(DependencyObject argObj, DependencyProperty argDp)
	{
		object result = null;
		if (argObj != null && argDp != null)
		{
			result = argObj.GetValue(argDp);
		}
		return result;
	}

	public void SetMove(string argName, double argX, double argY, int argCoordinateType, double argTime)
	{
		if (argCoordinateType == 1)
		{
			Move(argName, argX, argY, "相对坐标", argTime);
		}
		else
		{
			Move(argName, argX, argY, "绝对坐标", argTime);
		}
	}

	private void Move(string argName, double argX, double argY, string argCoordinateType, double argTime)
	{
		lock (this)
		{
			if (ControlsMoveGuid.ContainsKey(argName))
			{
				if (ControlsMoveGuid[argName] != CPGuid)
				{
					SYCLog.InfoFormatted("操作无效，上一次事件移动动画未结束！");
					return;
				}
			}
			else
			{
				ControlsMoveGuid[argName] = CPGuid;
			}
			if (!ControlsMoveQueue.ContainsKey(argName))
			{
				ControlsMoveQueue[argName] = new Queue<MoveStoryboardInfo>();
			}
			ControlsMoveQueue[argName].Enqueue(new MoveStoryboardInfo
			{
				X = argX,
				Y = argY,
				CoordinateType = argCoordinateType,
				Time = argTime
			});
			Task.Factory.StartNew(() =>
			{
				Move(argName);
			});
		}
	}

	private void ClearMove(string argName)
	{
		lock (this)
		{
			if (ControlsMoveGuid.ContainsKey(argName))
			{
				ControlsMoveGuid.Remove(argName);
			}
			if (ControlsMoveState.ContainsKey(argName))
			{
				ControlsMoveState.Remove(argName);
			}
			if (ControlsMoveQueue.ContainsKey(argName))
			{
				ControlsMoveQueue.Remove(argName);
			}
		}
	}

	private void Move(string argName)
	{
		MoveStoryboardInfo ms = null;
		lock (this)
		{
			if (ControlsMoveState.ContainsKey(argName) && ControlsMoveState[argName])
			{
				return;
			}
			Queue<MoveStoryboardInfo> queue = new Queue<MoveStoryboardInfo>();
			if (ControlsMoveQueue.ContainsKey(argName))
			{
				queue = ControlsMoveQueue[argName];
			}
			if (queue.Count > 0)
			{
				ms = queue.Dequeue();
				ControlsMoveState[argName] = true;
			}
		}
		if (ms == null)
		{
			ClearMove(argName);
			return;
		}
		if (CanvasView == null)
		{
			SYCLog.InfoFormatted("操作无效，CanvasView画布不存在！");
			return;
		}
		try
		{
			CanvasView.Dispatcher.Invoke(() =>
			{
				MoveStoryboard(argName, CanvasView, ms.CoordinateType, ms.X, ms.Y, ms.Time);
			});
		}
		catch (Exception ex)
		{
			SYCLog.Error("Move Error:" + ex.ToString());
		}
	}

	private void MoveStoryboard(string argName, Canvas argCanvas, string argCoordinateType, double argX, double argY, double argSpace)
	{
		Control control = null;
		if (dicContainerControls != null && dicContainerControls.ContainsKey(argName))
		{
			DependencyObject obj = dicContainerControls[argName];
			if (obj != null)
			{
				control = obj as Control;
			}
		}
		if (control == null)
		{
			SYCLog.InfoFormatted("操作无效，<{0}>控件不存在！", argName);
			ClearMove(argName);
			return;
		}
		if (argCoordinateType == "相对坐标")
		{
			double x = Canvas.GetLeft(control);
			argX += x;
			double y = Canvas.GetTop(control);
			argY += y;
		}
		if (argX < 0.0)
		{
			argX = 0.0;
		}
		else if (argX > argCanvas.ActualWidth - control.ActualWidth)
		{
			argX = argCanvas.ActualWidth - control.ActualWidth;
		}
		if (argY < 0.0)
		{
			argY = 0.0;
		}
		else if (argY > argCanvas.ActualHeight - control.ActualHeight)
		{
			argY = argCanvas.ActualHeight - control.ActualHeight;
		}
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = new DoubleAnimation(Canvas.GetLeft(control), argX, new Duration(TimeSpan.FromMilliseconds(argSpace)));
		Storyboard.SetTarget(doubleAnimation, control);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(Canvas.Left)"));
		storyboard.Children.Add(doubleAnimation);
		doubleAnimation = new DoubleAnimation(Canvas.GetTop(control), argY, new Duration(TimeSpan.FromMilliseconds(argSpace)));
		Storyboard.SetTarget(doubleAnimation, control);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(Canvas.Top)"));
		storyboard.Children.Add(doubleAnimation);
		storyboard.Completed += (object s, EventArgs e) =>
		{
			try
			{
				if (CanvasView == null || (CanvasView != null && !CanvasView.IsLoaded))
				{
					ClearMove(argName);
				}
				else
				{
					ControlsMoveState[argName] = false;
					Task.Factory.StartNew(() =>
					{
						Move(argName);
					});
				}
			}
			catch (Exception)
			{
			}
		};
		storyboard.Begin();
	}

	private void MoveStoryboard(Canvas argCanvas, Control argControl, double argX, double argY, double argSpace)
	{
		if (argX < 0.0)
		{
			argX = 0.0;
		}
		else if (argX > argCanvas.ActualWidth - argControl.ActualWidth)
		{
			argX = argCanvas.ActualWidth - argControl.ActualWidth;
		}
		if (argY < 0.0)
		{
			argY = 0.0;
		}
		else if (argY > argCanvas.ActualHeight - argControl.ActualHeight)
		{
			argY = argCanvas.ActualHeight - argControl.ActualHeight;
		}
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = new DoubleAnimation(Canvas.GetLeft(argControl), argX, new Duration(TimeSpan.FromMilliseconds(argSpace)));
		Storyboard.SetTarget(doubleAnimation, argControl);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(Canvas.Left)"));
		storyboard.Children.Add(doubleAnimation);
		doubleAnimation = new DoubleAnimation(Canvas.GetTop(argControl), argY, new Duration(TimeSpan.FromMilliseconds(argSpace)));
		Storyboard.SetTarget(doubleAnimation, argControl);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(Canvas.Top)"));
		storyboard.Children.Add(doubleAnimation);
		storyboard.Completed += (object s, EventArgs e) =>
		{
			try
			{
				if (CanvasView != null && CanvasView != null)
				{
					_ = CanvasView.IsLoaded;
				}
				Console.WriteLine("11");
			}
			catch (Exception)
			{
			}
		};
		storyboard.Begin();
	}
}
