using System;
using System.Windows;
using System.Windows.Media;
using Chart.Model;
using Chart.Model.Identity;
using Newtonsoft.Json;

namespace Chart.Dashboard.Data;

[Serializable]
public class DashboardRange : NotifyableObject
{
	public static readonly Color defaultNormalColor = Color.FromArgb(byte.MaxValue, 29, 153, byte.MaxValue);

	public static readonly Color defaultExcessColor = Color.FromArgb(byte.MaxValue, 49, 49, 49);

	public static readonly Color defaultWarnColor = Color.FromArgb(byte.MaxValue, 49, 49, 49);

	public static readonly Color defaultScaleLightColor = Color.FromArgb(byte.MaxValue, 106, 106, 106);

	public static readonly Color defaultScaleDarkColor = Color.FromArgb(byte.MaxValue, 227, 145, 76);

	private float min;

	private float max;

	private int normalScale;

	private int warnScale;

	private int excessScale;

	private int splitSegments;

	private int scale;

	private ColorEntity normalColor;

	private ColorEntity warnColor;

	private ColorEntity excessColor;

	private ColorEntity scaleColor;

	private LinearBrushEntity normalLinearColor;

	private Point normalLinearStartPoint;

	private Point normalLinearEndPoint;

	private double normalLinearAngle;

	[JsonIgnore]
	public double NormalLinearAngle
	{
		get
		{
			return normalLinearAngle;
		}
		set
		{
			RaisePropertyChanged(ref normalLinearAngle, value, "NormalLinearAngle");
		}
	}

	public Point NormalLinearEndPoint
	{
		get
		{
			return normalLinearEndPoint;
		}
		set
		{
			RaisePropertyChanged(ref normalLinearEndPoint, value, "NormalLinearEndPoint");
		}
	}

	public Point NormalLinearStartPoint
	{
		get
		{
			return normalLinearStartPoint;
		}
		set
		{
			RaisePropertyChanged(ref normalLinearStartPoint, value, "NormalLinearStartPoint");
		}
	}

	public LinearBrushEntity NormalLinearColor
	{
		get
		{
			return normalLinearColor;
		}
		set
		{
			RaisePropertyChanged(ref normalLinearColor, value, "NormalLinearColor");
		}
	}

	public ColorEntity ExcessColor
	{
		get
		{
			return excessColor;
		}
		set
		{
			RaisePropertyChanged(ref excessColor, value, "ExcessColor");
		}
	}

	public ColorEntity WarnColor
	{
		get
		{
			return warnColor;
		}
		set
		{
			RaisePropertyChanged(ref warnColor, value, "WarnColor");
		}
	}

	public ColorEntity ScaleColor
	{
		get
		{
			return scaleColor;
		}
		set
		{
			RaisePropertyChanged(ref scaleColor, value, "ScaleColor");
		}
	}

	public ColorEntity NormalColor
	{
		get
		{
			return normalColor;
		}
		set
		{
			RaisePropertyChanged(ref normalColor, value, "NormalColor");
		}
	}

	public int Scale
	{
		get
		{
			return scale;
		}
		set
		{
			RaisePropertyChanged(ref scale, value, "Scale");
		}
	}

	public int SplitSegments
	{
		get
		{
			return splitSegments;
		}
		set
		{
			RaisePropertyChanged(ref splitSegments, value, "SplitSegments");
		}
	}

	public int WarnScale
	{
		get
		{
			return warnScale;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value + NormalScale > 100)
			{
				value = 100 - NormalScale;
				ExcessScale = 0;
			}
			else
			{
				ExcessScale = 100 - value - NormalScale;
			}
			RaisePropertyChanged(ref warnScale, value, "WarnScale");
		}
	}

	public int ExcessScale
	{
		get
		{
			return excessScale;
		}
		set
		{
			RaisePropertyChanged(ref excessScale, value, "ExcessScale");
		}
	}

	public int NormalScale
	{
		get
		{
			return normalScale;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value + WarnScale > 100)
			{
				value = 100 - WarnScale;
				ExcessScale = 0;
			}
			else
			{
				ExcessScale = 100 - value - NormalScale;
			}
			RaisePropertyChanged(ref normalScale, value, "NormalScale");
		}
	}

	public float Max
	{
		get
		{
			return max;
		}
		set
		{
			RaisePropertyChanged(ref max, value, "Max");
		}
	}

	public float Min
	{
		get
		{
			return min;
		}
		set
		{
			RaisePropertyChanged(ref min, value, "Min");
		}
	}

	public DashboardRange()
	{
		NormalScale = 100;
		ExcessScale = 0;
		WarnScale = 0;
		NormalColor = defaultNormalColor;
		ExcessColor = defaultExcessColor;
		WarnColor = defaultWarnColor;
		ScaleColor = defaultScaleLightColor;
		NormalLinearColor = new LinearBrushEntity
		{
			GradientStops = 
			{
				new GradientStopEntity(Colors.Blue, 1.0)
			}
		};
		NormalLinearStartPoint = new Point(0.5, 0.0);
		NormalLinearEndPoint = new Point(1.0, 0.5);
	}
}
