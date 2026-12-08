using System;
using System.Collections.Generic;
using System.Drawing;
using Chart.Model.Attributes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[Serializable]
public class ChartTitle : NormalPainter
{
	public static readonly TitlePosition[] SelectableTitlePositions;

	public static readonly ColorEntity DefaultColor;

	public static readonly float[] DefaultPadding;

	private string title;

	private bool show;

	private TitlePosition position;

	[JsonIgnore]
	[NotDeep]
	[CollectionDecorator]
	[ThrowupInnerChanged]
	[Redirect(new string[] { "padding" })]
	public FloatCollection Padding { get; }

	[NotDeep]
	[Redirect(new string[] { "textStyle", "color" })]
	[ColorDecorator]
	[ThrowupInnerChanged]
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

	[Redirect(new string[] { "x" })]
	[TitlePositionDecorator]
	[JsonConverter(typeof(StringEnumConverter))]
	public virtual TitlePosition Position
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

	[Redirect(new string[] { "show" })]
	public virtual bool Show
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

	[Redirect(new string[] { "text" })]
	public virtual string Title
	{
		get
		{
			return title;
		}
		set
		{
			RaisePropertyChanged(ref title, value, "Title");
		}
	}

	static ChartTitle()
	{
		DefaultColor = System.Drawing.Color.FromArgb(255, 51, 51, 51);
		DefaultPadding = new float[2] { 12f, 10f };
		Array values = Enum.GetValues(typeof(TitlePosition));
		List<TitlePosition> positions = new List<TitlePosition>();
		foreach (object item in values)
		{
			positions.Add((TitlePosition)item);
		}
		SelectableTitlePositions = positions.ToArray();
	}

	public ChartTitle()
	{
		Color = DefaultColor;
		FontSize = 16;
		Padding = new FloatCollection();
		float[] defaultPadding = DefaultPadding;
		foreach (float item in defaultPadding)
		{
			Padding.Add(item);
		}
		Show = true;
		Position = TitlePosition.Center;
	}
}
