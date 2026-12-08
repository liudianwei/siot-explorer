using System;
using System.Diagnostics;
using Chart.Model;
using Newtonsoft.Json;

namespace ProductFlow.Settings;

[Serializable]
[DebuggerDisplay("Value: {Value} Maximum: {Maximum} Minimum: {Minimum}")]
public class RangeValue<TValue> : NotifyableObject, IComparable where TValue : IComparable
{
	private TValue minimum;

	private TValue maximum;

	private TValue value;

	public TValue Value
	{
		get
		{
			return value;
		}
		set
		{
			if (value != null)
			{
				if (Minimum != null && Minimum.CompareTo(value) > 0)
				{
					value = Minimum;
				}
				if (Maximum != null && Maximum.CompareTo(value) < 0)
				{
					value = Maximum;
				}
			}
			TValue old = this.value;
			RaisePropertyChanged(ref this.value, value, "Value");
			ValueChanged?.Invoke(this, old, value);
		}
	}

	[JsonIgnore]
	public TValue Maximum
	{
		get
		{
			return maximum;
		}
		set
		{
			RaisePropertyChanged(ref maximum, value, "Maximum");
			if (Maximum != null && Maximum.CompareTo(value) < 0)
			{
				Value = Maximum;
			}
		}
	}

	[JsonIgnore]
	public TValue Minimum
	{
		get
		{
			return minimum;
		}
		set
		{
			RaisePropertyChanged(ref minimum, value, "Minimum");
			if (Minimum != null && Minimum.CompareTo(value) > 0)
			{
				Value = Minimum;
			}
		}
	}

	[field: NonSerialized]
	public event RangeValueChangedHandle<TValue> ValueChanged;

	public int CompareTo(object obj)
	{
		return Value.CompareTo(obj);
	}

	public override bool Equals(object obj)
	{
		if (this == obj)
		{
			return true;
		}
		if (obj == null)
		{
			return false;
		}
		if (obj is RangeValue<TValue>)
		{
			return ((RangeValue<TValue>)obj).Value.Equals(Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		TValue val = Value;
		if (val == null)
		{
			return 0;
		}
		return val.GetHashCode();
	}

	public static bool operator ==(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		return left?.Equals(right) ?? ((object)right == null);
	}

	public static bool operator !=(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		return !(left == right);
	}

	public static bool operator <(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		if ((object)left != null)
		{
			return left.CompareTo(right) < 0;
		}
		return (object)right != null;
	}

	public static bool operator <=(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		if ((object)left != null)
		{
			return left.CompareTo(right) <= 0;
		}
		return true;
	}

	public static bool operator >(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		if ((object)left != null)
		{
			return left.CompareTo(right) > 0;
		}
		return false;
	}

	public static bool operator >=(RangeValue<TValue> left, RangeValue<TValue> right)
	{
		if ((object)left != null)
		{
			return left.CompareTo(right) >= 0;
		}
		return (object)right == null;
	}
}
