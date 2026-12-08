using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[Serializable]
public class ContrastAxis : DescribableValue<int>, IEquatable<ContrastAxis>, IComparable<ContrastAxis>, IComparable
{
	[JsonConverter(typeof(StringEnumConverter))]
	public AxisTypes AxisType { get; }

	public ContrastAxis(string name, int value, AxisTypes axisType)
		: base(name, value)
	{
		AxisType = axisType;
	}

	public ContrastAxis(int value, AxisTypes axisType)
		: this(MakeName(value, axisType), value - 1, axisType)
	{
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ContrastAxis);
	}

	public override int GetHashCode()
	{
		int hex = 1 << (int)(32 - AxisType);
		return Value | hex;
	}

	public bool Equals(ContrastAxis other)
	{
		if (other == null)
		{
			return false;
		}
		if (other.AxisType == AxisType)
		{
			return other.Value == Value;
		}
		return false;
	}

	public int CompareTo(ContrastAxis other)
	{
		return GetHashCode() - other.GetHashCode();
	}

	public int CompareTo(object obj)
	{
		if (!(obj is ContrastAxis entity))
		{
			throw new InvalidCastException(obj?.GetType().FullName);
		}
		return CompareTo(entity);
	}

	public static string MakeName(int value, AxisTypes axisType)
	{
		return $"{axisType.ToString()}轴{value}";
	}
}
