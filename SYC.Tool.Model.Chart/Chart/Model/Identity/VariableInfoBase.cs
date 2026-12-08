using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Chart.Model.Attributes;
using Newtonsoft.Json;

namespace Chart.Model.Identity;

[Serializable]
public abstract class VariableInfoBase<TId> : VariableInfoBase
{
	private TId id;

	[NotMonitor]
	[JsonIgnore]
	public virtual TId Id
	{
		get
		{
			return id;
		}
		set
		{
			RaisePropertyChanged(ref id, value, "Id");
		}
	}
}
[Serializable]
public abstract class VariableInfoBase : NotifyableObject, ICountable<int>, IColorable
{
	public static string DefaultVariableName = "配置变量";

	private string dimensionName;

	private string variableName = DefaultVariableName;

	private string descript;

	private ColorEntity color = System.Drawing.Color.Black;

	private int no;

	private string unit;

	private uint valueDigit;

	private bool? show;

	private BrushTypes brushType;

	private LinearBrushEntity linearBrush;

	[NonSerialized]
	private BrushBox provideBrush;

	private System.Windows.Point startPoint;

	private System.Windows.Point endPoint;

	private double angle;

	[JsonIgnore]
	public double Angle
	{
		get
		{
			return angle;
		}
		set
		{
			RaisePropertyChanged(ref angle, value, "Angle");
		}
	}

	public System.Windows.Point EndPoint
	{
		get
		{
			return endPoint;
		}
		set
		{
			RaisePropertyChanged(ref endPoint, value, "EndPoint");
		}
	}

	public System.Windows.Point StartPoint
	{
		get
		{
			return startPoint;
		}
		set
		{
			RaisePropertyChanged(ref startPoint, value, "StartPoint");
		}
	}

	[JsonIgnore]
	public BrushBox ProvideBrush
	{
		get
		{
			return provideBrush;
		}
		set
		{
			RaisePropertyChanged(ref provideBrush, value, "ProvideBrush");
		}
	}

	[ThrowupInnerChanged]
	public LinearBrushEntity LinearBrush
	{
		get
		{
			if (linearBrush == null)
			{
				linearBrush = new LinearBrushEntity();
				UpdateBrush();
			}
			return linearBrush;
		}
	}

	[ThrowupInnerChanged]
	public BrushTypes BrushTypes
	{
		get
		{
			return brushType;
		}
		set
		{
			RaisePropertyChanged(ref brushType, value, "BrushTypes");
			UpdateBrush();
		}
	}

	[ThrowupInnerChanged]
	public bool? Show
	{
		get
		{
			if (show.HasValue)
			{
				return show;
			}
			return true;
		}
		set
		{
			RaisePropertyChanged(ref show, value, "Show");
		}
	}

	[ThrowupInnerChanged]
	[JsonIgnore]
	public uint ValueDigit
	{
		get
		{
			return valueDigit;
		}
		set
		{
			RaisePropertyChanged(ref valueDigit, value, "ValueDigit");
		}
	}

	[ThrowupInnerChanged]
	public string Unit
	{
		get
		{
			return unit;
		}
		set
		{
			RaisePropertyChanged(ref unit, value, "Unit");
		}
	}

	[NotMonitor]
	[JsonIgnore]
	public virtual int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	[ColorDecorator]
	public virtual ColorEntity Color
	{
		get
		{
			return color;
		}
		set
		{
			RaisePropertyChanged(ref color, value, "Color");
			UpdateBrush();
		}
	}

	[ThrowupInnerChanged]
	[JsonIgnore]
	public virtual string Descript
	{
		get
		{
			return descript;
		}
		set
		{
			RaisePropertyChanged(ref descript, value, "Descript");
		}
	}

	[ThrowupInnerChanged]
	public virtual string VariableName
	{
		get
		{
			return variableName;
		}
		set
		{
			RaisePropertyChanged(ref variableName, value, "VariableName");
		}
	}

	[ThrowupInnerChanged]
	public virtual string DimensionName
	{
		get
		{
			return dimensionName;
		}
		set
		{
			RaisePropertyChanged(ref dimensionName, value, "DimensionName");
		}
	}

	public VariableInfoBase()
	{
		DimensionName = string.Empty;
		VariableName = DefaultVariableName;
		Show = true;
		StartPoint = new System.Windows.Point(0.5, 0.0);
		EndPoint = new System.Windows.Point(0.5, 1.0);
		Color = Colors.Black;
		UpdateBrush();
	}

	private void OnGradientStopsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (brushType == BrushTypes.Liner)
		{
			UpdateBrush();
		}
	}

	public void UpdateBrush()
	{
		ProvideBrush = CreateBrush();
	}

	public void SetFromBrush(System.Windows.Media.Brush brush)
	{
		if (brush is SolidColorBrush)
		{
			SolidColorBrush solidBrush = (SolidColorBrush)brush;
			BrushTypes = BrushTypes.Solid;
			Color = solidBrush.Color;
		}
		else
		{
			if (!(brush is LinearGradientBrush))
			{
				throw new NotSupportedException("Brush " + brush?.GetType().FullName + " is not support!");
			}
			LinearGradientBrush linearBrush = (LinearGradientBrush)brush;
			BrushTypes = BrushTypes.Liner;
			double ang = ((RotateTransform)linearBrush.RelativeTransform).Angle;
			AnglePoints poinst = AngleMathHelper.GetUnitIntersectPoints(ang);
			Angle = ang;
			StartPoint = new System.Windows.Point(poinst.Start.X, poinst.Start.Y);
			EndPoint = new System.Windows.Point(poinst.End.X, poinst.End.Y);
			LinearBrush.GradientStops.Clear();
			if (linearBrush.GradientStops != null)
			{
				foreach (GradientStop item in linearBrush.GradientStops)
				{
					LinearBrush.GradientStops.Add(new GradientStopEntity(item.Color, item.Offset));
				}
			}
		}
		UpdateBrush();
	}

	public BrushBox CreateBrush()
	{
		if (BrushTypes == BrushTypes.Solid)
		{
			return new BrushBox(new SolidColorBrush(Color));
		}
		if (BrushTypes == BrushTypes.Liner)
		{
			return new BrushBox(new LinearGradientBrush
			{
				StartPoint = StartPoint,
				EndPoint = EndPoint,
				MappingMode = BrushMappingMode.RelativeToBoundingBox,
				RelativeTransform = new RotateTransform(Angle),
				GradientStops = new GradientStopCollection(LinearBrush.GradientStops.Select((GradientStopEntity x) => new GradientStop(x.Color, x.Offset)))
			});
		}
		return null;
	}
}
