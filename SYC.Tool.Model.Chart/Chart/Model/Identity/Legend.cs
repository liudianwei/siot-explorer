using System;
using System.Drawing;
using Chart.Model.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[Serializable]
public class Legend : NormalPainter
{
	public static readonly ColorEntity DefaultColor = System.Drawing.Color.FromArgb(255, 51, 51, 51);

	public static readonly string PlainType = "plain";

	public static readonly string ScrollType = "scroll";

	private LegendPositions position;

	private bool show;

	private string fontFamily;

	private float fontWeight;

	private int itemWidth;

	private int itemHeight;

	private bool[] showArray;

	private string type;

	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			RaisePropertyChanged(ref type, value, "Type");
		}
	}

	public bool[] ShowArray
	{
		get
		{
			return showArray;
		}
		set
		{
			RaisePropertyChanged(ref showArray, value, "ShowArray");
		}
	}

	[Redirect(new string[] { "itemHeight" })]
	public int ItemHeight
	{
		get
		{
			return itemHeight;
		}
		set
		{
			RaisePropertyChanged(ref itemHeight, value, "ItemHeight");
		}
	}

	[Redirect(new string[] { "itemWidth" })]
	public int ItemWidth
	{
		get
		{
			return itemWidth;
		}
		set
		{
			RaisePropertyChanged(ref itemWidth, value, "ItemWidth");
		}
	}

	[Redirect(new string[] { "textStyle", "fontWeight" })]
	public float FontWeight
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

	[Redirect(new string[] { "textStyle", "fontFamily" })]
	public string FontFamily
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

	[Redirect(new string[] { "show" })]
	public bool Show
	{
		get
		{
			return show;
		}
		set
		{
			RaisePropertyChanged(ref show, value, "Show");
		}
	}

	[LegendPositionDecorator]
	[JsonConverter(typeof(StringEnumConverter))]
	public LegendPositions Position
	{
		get
		{
			return position;
		}
		set
		{
			RaisePropertyChanged(ref position, value, "Position");
		}
	}

	[Redirect(true, new string[] { "legend", "textStyle", "color" })]
	[ColorDecorator]
	public override ColorEntity Color
	{
		get
		{
			return base.Color;
		}
		set
		{
			base.Color = value;
		}
	}

	[Redirect(new string[] { "textStyle", "fontSize" })]
	public override int FontSize
	{
		get
		{
			return base.FontSize;
		}
		set
		{
			base.FontSize = value;
		}
	}

	public Legend()
	{
		Show = true;
		Color = DefaultColor;
		FontSize = 12;
		FontFamily = "Source Han Sans CN";
		FontWeight = 400f;
		Position = LegendPositions.RightCenter;
		ItemHeight = (ItemWidth = 14);
		Type = PlainType;
	}
}
