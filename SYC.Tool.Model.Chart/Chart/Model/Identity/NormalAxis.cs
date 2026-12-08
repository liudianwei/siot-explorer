using System;
using System.Drawing;
using Chart.Model.Attributes;
using Newtonsoft.Json;

namespace Chart.Model.Identity;

[Serializable]
public class NormalAxis : NormalPainter
{
	public static readonly ColorEntity DefaultAxisColor = System.Drawing.Color.FromArgb(255, 51, 51, 51);

	public static readonly ColorEntity DefaultSplitLineColor = new ColorEntity(153, 153, 153, byte.MaxValue);

	public static readonly string BlodFontWeight = "blod";

	private bool splitLineShow;

	private ColorEntity splitLineColor;

	private float splitLineWidth;

	private string splitLineFontWeight;

	private string fontFamily;

	private float offset;

	private bool splitLine;

	private string fontWeight;

	private float rotate;

	private bool boundaryGap;

	private ColorEntity axisColor;

	private ColorEntity fontColor;

	private bool isCustomSegmentation;

	private int customSegmentation;

	public int CustomSegmentation
	{
		get
		{
			return customSegmentation;
		}
		set
		{
			RaisePropertyChanged(ref customSegmentation, value, "CustomSegmentation");
		}
	}

	public bool IsCustomSegmentation
	{
		get
		{
			return isCustomSegmentation;
		}
		set
		{
			if (isCustomSegmentation != value)
			{
				RaisePropertyChanged(ref isCustomSegmentation, value, "IsCustomSegmentation");
			}
		}
	}

	public override ColorEntity Color
	{
		get
		{
			return base.Color;
		}
		set
		{
			base.Color = value;
			ColorEntity colorEntity = (AxisColor = value);
			FontColor = colorEntity;
		}
	}

	public ColorEntity FontColor
	{
		get
		{
			return fontColor ?? (fontColor = DefaultAxisColor);
		}
		set
		{
			RaisePropertyChanged(ref fontColor, value, "FontColor");
		}
	}

	public ColorEntity AxisColor
	{
		get
		{
			return axisColor ?? (axisColor = DefaultAxisColor);
		}
		set
		{
			RaisePropertyChanged(ref axisColor, value, "AxisColor");
		}
	}

	[JsonIgnore]
	[Redirect(new string[] { "boundaryGap" })]
	public bool BoundaryGap
	{
		get
		{
			return boundaryGap;
		}
		set
		{
			RaisePropertyChanged(ref boundaryGap, value, "BoundaryGap");
		}
	}

	[JsonIgnore]
	[Redirect(new string[] { "axisLabel", "rotate" })]
	public float Rotate
	{
		get
		{
			return rotate;
		}
		set
		{
			RaisePropertyChanged(ref rotate, value, "Rotate");
		}
	}

	[Redirect(new string[] { "axisLabel", "fontWeight" })]
	public string FontWeight
	{
		get
		{
			return fontWeight;
		}
		set
		{
			RaisePropertyChanged(ref fontWeight, value, "FontWeight");
		}
	}

	[Redirect(new string[] { "splitLine", "show" })]
	public bool SplitLine
	{
		get
		{
			return splitLine;
		}
		set
		{
			RaisePropertyChanged(ref splitLine, value, "SplitLine");
		}
	}

	[JsonIgnore]
	[Redirect(new string[] { "offset" })]
	public float Offset
	{
		get
		{
			return offset;
		}
		set
		{
			RaisePropertyChanged(ref offset, value, "Offset");
		}
	}

	[Redirect(new string[] { "axisLabel", "fontFamily" })]
	public virtual string FontFamily
	{
		get
		{
			return fontFamily;
		}
		set
		{
			RaisePropertyChanged(ref fontFamily, value, "FontFamily");
		}
	}

	[Redirect(new string[] { "axisLabel", "textStyle", "fontWeight" })]
	public virtual string SplitLineFontWeight
	{
		get
		{
			return splitLineFontWeight;
		}
		set
		{
			RaisePropertyChanged(ref splitLineFontWeight, value, "SplitLineFontWeight");
		}
	}

	[Redirect(new string[] { "splitLine", "lineStyle", "width" })]
	public virtual float SplitLineWidth
	{
		get
		{
			return splitLineWidth;
		}
		set
		{
			RaisePropertyChanged(ref splitLineWidth, value, "SplitLineWidth");
		}
	}

	[ColorDecorator]
	[Redirect(new string[] { "splitLine", "lineStyle", "color" })]
	public virtual ColorEntity SplitLineColor
	{
		get
		{
			return splitLineColor;
		}
		set
		{
			RaisePropertyChanged(ref splitLineColor, value, "SplitLineColor");
		}
	}

	[Redirect(new string[] { "splitLine", "show" })]
	public bool SplitLineShow
	{
		get
		{
			return splitLineShow;
		}
		set
		{
			RaisePropertyChanged(ref splitLineShow, value, "SplitLineShow");
		}
	}

	public NormalAxis()
	{
		SplitLineWidth = 1f;
		SplitLineColor = DefaultSplitLineColor;
		AxisColor = (FontColor = (Color = DefaultAxisColor));
		FontSize = 14;
		CustomSegmentation = 5;
		FontFamily = "Source Han Sans TC";
	}
}
