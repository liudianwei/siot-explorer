using System;
using System.Drawing;
using System.Windows.Media;
using Chart.Model.Helpers;
using Newtonsoft.Json;

namespace Chart.Model.Identity;

[Serializable]
public class ColorEntity : IEquatable<ColorEntity>, IComparable<ColorEntity>, IComparable
{
	[JsonIgnore]
	public byte R { get; private set; }

	[JsonIgnore]
	public byte G { get; private set; }

	[JsonIgnore]
	public byte B { get; private set; }

	[JsonIgnore]
	public byte A { get; private set; }

	[JsonIgnore]
	public System.Windows.Media.Color MediaColor
	{
		get
		{
			return System.Windows.Media.Color.FromArgb(A, R, G, B);
		}
		set
		{
			R = value.R;
			G = value.G;
			B = value.B;
			A = value.A;
		}
	}

	[JsonIgnore]
	public System.Drawing.Color DrawColor
	{
		get
		{
			return System.Drawing.Color.FromArgb(A, R, G, B);
		}
		set
		{
			R = value.R;
			G = value.G;
			B = value.B;
			A = value.A;
		}
	}

	public string HtmlColor => ColorHelper.ColorToString(this, ColorHelper.HtmlColorPattern);

	[JsonIgnore]
	public string HtmlWithoutAColor => ColorHelper.ColorToString(this, ColorHelper.HtmlColorPatternWithoutA);

	public ColorEntity()
	{
	}

	public ColorEntity(byte r, byte g, byte b)
		: this(r, g, b, byte.MaxValue)
	{
	}

	public ColorEntity(byte r, byte g, byte b, byte a)
	{
		R = r;
		G = g;
		B = b;
		A = a;
	}

	public static implicit operator System.Windows.Media.Color(ColorEntity entity)
	{
		return entity?.MediaColor ?? default(System.Windows.Media.Color);
	}

	public static implicit operator System.Drawing.Color(ColorEntity entity)
	{
		return entity?.DrawColor ?? default(System.Drawing.Color);
	}

	public static implicit operator ColorEntity(System.Windows.Media.Color entity)
	{
		return new ColorEntity
		{
			MediaColor = entity
		};
	}

	public static implicit operator ColorEntity(System.Drawing.Color entity)
	{
		return new ColorEntity
		{
			DrawColor = entity
		};
	}

	public override int GetHashCode()
	{
		return (R << 24) | (G << 16) | (B << 8) | A;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ColorEntity);
	}

	public bool Equals(ColorEntity other)
	{
		if (other == null)
		{
			return false;
		}
		return other.GetHashCode() == GetHashCode();
	}

	public int CompareTo(ColorEntity other)
	{
		return GetHashCode() - other.GetHashCode();
	}

	public int CompareTo(object obj)
	{
		if (!(obj is ColorEntity entity))
		{
			throw new InvalidCastException("无法从类型" + obj?.GetType().FullName + "转换到ColorEntity");
		}
		return GetHashCode() - entity.GetHashCode();
	}

	public static ColorEntity FromHexRGB(int rgb)
	{
		byte b = (byte)(rgb & 0xFF);
		byte g = (byte)((rgb & 0xFF00) >> 8);
		return new ColorEntity((byte)((rgb & 0xFF0000) >> 16), g, b);
	}

	public static ColorEntity FromHexRGBA(long rgba)
	{
		byte b = (byte)((rgba & 0xFF00) >> 8);
		byte g = (byte)((rgba & 0xFF0000) >> 16);
		byte r = (byte)((rgba & 0xFF000000u) >> 24);
		byte a = (byte)(rgba & 0xFF);
		return new ColorEntity(r, g, b, a);
	}
}
