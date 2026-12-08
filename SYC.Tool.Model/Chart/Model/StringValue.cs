using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model;

[Serializable]
[JsonConverter(typeof(SVConverter))]
[DebuggerDisplay("String:{Origin}")]
public class StringValue : IEquatable<StringValue>
{
	public static readonly string DefaultFormatter = "yyyy-MM-dd HH:mm:ss";

	public static readonly StringValue Empty = new StringValue((string)null);

	private bool isLoadDecimal;

	private bool isLoadOrigin;

	private bool isLoadDateTime;

	private string origin;

	[NonSerialized]
	private decimal? @decimal;

	[NonSerialized]
	private DateTime? dateTime;

	[JsonIgnore]
	public string TimeFormatter { get; }

	[JsonIgnore]
	[JsonConverter(typeof(StringEnumConverter))]
	public OriginValueTypes OriginValueType { get; }

	public string Origin
	{
		get
		{
			if (!isLoadOrigin)
			{
				isLoadOrigin = true;
				switch (OriginValueType)
				{
				case OriginValueTypes.Long:
				case OriginValueTypes.ULong:
				case OriginValueTypes.Decimal:
					origin = DecimalValue?.ToString() ?? string.Empty;
					break;
				case OriginValueTypes.DateTime:
					origin = (DateTimeValue.HasValue ? DateTimeValue.Value.ToString(TimeFormatter) : string.Empty);
					break;
				}
			}
			return origin;
		}
	}

	[JsonIgnore]
	public decimal? DecimalValue
	{
		get
		{
			if (!isLoadDecimal)
			{
				isLoadDecimal = true;
				if (OriginValueType == OriginValueTypes.String)
				{
					@decimal = CasDecimal();
				}
			}
			return @decimal;
		}
	}

	[JsonIgnore]
	public DateTime? DateTimeValue
	{
		get
		{
			if (!isLoadDateTime)
			{
				isLoadDateTime = true;
				if (OriginValueType == OriginValueTypes.String)
				{
					dateTime = CasDateTime();
				}
			}
			return dateTime;
		}
	}

	public StringValue(DateTime? origin)
		: this(origin, DefaultFormatter)
	{
	}

	public StringValue(DateTime? origin, string timeFormatter)
	{
		isLoadDecimal = false;
		isLoadOrigin = false;
		isLoadDateTime = true;
		dateTime = origin;
		TimeFormatter = timeFormatter;
		OriginValueType = OriginValueTypes.DateTime;
	}

	public StringValue(long? origin)
	{
		isLoadDecimal = true;
		isLoadOrigin = false;
		isLoadDateTime = false;
		@decimal = origin;
		TimeFormatter = null;
		OriginValueType = OriginValueTypes.Long;
	}

	public StringValue(ulong? origin)
	{
		isLoadDecimal = true;
		isLoadOrigin = false;
		isLoadDateTime = false;
		@decimal = origin;
		TimeFormatter = null;
		OriginValueType = OriginValueTypes.ULong;
	}

	public StringValue(decimal? origin)
	{
		@decimal = origin;
		isLoadDecimal = true;
		isLoadOrigin = false;
		isLoadDateTime = false;
		TimeFormatter = null;
		OriginValueType = OriginValueTypes.Decimal;
	}

	public StringValue(object origin, string dateTimeFormatter, OriginValueTypes type)
	{
		this.origin = origin?.ToString();
		isLoadDecimal = false;
		isLoadOrigin = true;
		isLoadDateTime = false;
		TimeFormatter = dateTimeFormatter;
		OriginValueType = type;
	}

	public StringValue(object origin, OriginValueTypes type)
		: this(origin, null, type)
	{
	}

	public StringValue(string origin)
	{
		this.origin = origin;
		isLoadDecimal = false;
		isLoadOrigin = true;
		isLoadDateTime = false;
		TimeFormatter = null;
		OriginValueType = OriginValueTypes.String;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private DateTime? CasDateTime()
	{
		if (string.IsNullOrEmpty(origin) || @decimal.HasValue)
		{
			return null;
		}
		if (DateTime.TryParse(origin, out var dt))
		{
			return dt;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private decimal? CasDecimal()
	{
		if (string.IsNullOrEmpty(origin) || dateTime.HasValue)
		{
			return null;
		}
		if (string.Equals(bool.FalseString, origin, StringComparison.OrdinalIgnoreCase))
		{
			origin = "0";
			return 0m;
		}
		if (string.Equals(bool.TrueString, origin, StringComparison.OrdinalIgnoreCase))
		{
			origin = "1";
			return 1;
		}
		decimal val = 0m;
		if (decimal.TryParse(origin, out val))
		{
			return val;
		}
		return null;
	}

	public static implicit operator float(StringValue value)
	{
		if (value.DecimalValue.HasValue)
		{
			return (float)value.DecimalValue.Value;
		}
		return 0f;
	}

	public static implicit operator double(StringValue value)
	{
		if (value.DecimalValue.HasValue)
		{
			return (double)value.DecimalValue.Value;
		}
		return 0.0;
	}

	public static implicit operator decimal(StringValue value)
	{
		if (value.DecimalValue.HasValue)
		{
			return value.DecimalValue.Value;
		}
		return 0m;
	}

	public static implicit operator DateTime(StringValue value)
	{
		if (!value.DateTimeValue.HasValue)
		{
			return DateTime.MinValue;
		}
		return value.DateTimeValue.Value;
	}

	public static implicit operator float?(StringValue value)
	{
		return (float?)value.DecimalValue;
	}

	public static implicit operator double?(StringValue value)
	{
		return (double?)value.DecimalValue;
	}

	public static implicit operator decimal?(StringValue value)
	{
		return value.DecimalValue;
	}

	public static implicit operator DateTime?(StringValue value)
	{
		return value.DateTimeValue;
	}

	public static implicit operator StringValue(byte value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(short value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(int value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(long value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(ushort value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(uint value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(ulong value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(ushort? value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(uint? value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(ulong? value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(byte? value)
	{
		return new StringValue((long?)value);
	}

	public static implicit operator StringValue(short? value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(int? value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(long? value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(decimal? value)
	{
		return new StringValue(value);
	}

	public static implicit operator StringValue(string value)
	{
		return new StringValue(value);
	}

	public override int GetHashCode()
	{
		switch (OriginValueType)
		{
		case OriginValueTypes.String:
			return Origin?.GetHashCode() ?? (-1);
		case OriginValueTypes.Long:
		case OriginValueTypes.ULong:
		case OriginValueTypes.Decimal:
			return DecimalValue?.GetHashCode() ?? (-1);
		case OriginValueTypes.DateTime:
			return Origin?.GetHashCode() ?? (-1);
		default:
			throw new NotSupportedException(OriginValueType.ToString());
		}
	}

	public override bool Equals(object obj)
	{
		if (obj is StringValue)
		{
			return Equals((StringValue)obj);
		}
		return false;
	}

	public bool Equals(StringValue other)
	{
		if (other == null)
		{
			return false;
		}
		switch (other.OriginValueType)
		{
		case OriginValueTypes.String:
			return Origin == other.Origin;
		case OriginValueTypes.Long:
		case OriginValueTypes.ULong:
		case OriginValueTypes.Decimal:
			return DecimalValue == other.DecimalValue;
		case OriginValueTypes.DateTime:
		{
			DateTime? dateTimeValue = DateTimeValue;
			DateTime? dateTimeValue2 = other.DateTimeValue;
			if (dateTimeValue.HasValue != dateTimeValue2.HasValue)
			{
				return false;
			}
			if (!dateTimeValue.HasValue)
			{
				return true;
			}
			return dateTimeValue.GetValueOrDefault() == dateTimeValue2.GetValueOrDefault();
		}
		default:
			return false;
		}
	}

	public override string ToString()
	{
		switch (OriginValueType)
		{
		case OriginValueTypes.String:
		case OriginValueTypes.Long:
		case OriginValueTypes.ULong:
		case OriginValueTypes.Decimal:
			return Origin;
		case OriginValueTypes.DateTime:
			if (DateTimeValue.HasValue)
			{
				return DateTimeValue.Value.ToString(TimeFormatter);
			}
			return null;
		default:
			return null;
		}
	}
}
