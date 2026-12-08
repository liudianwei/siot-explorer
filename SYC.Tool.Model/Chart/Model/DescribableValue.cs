using System;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Chart.Model;

[Serializable]
[DebuggerDisplay("Name:{Name} Value:{Value}")]
public class DescribableValue<TValue> : IEquatable<DescribableValue<TValue>>
{
	[JsonIgnore]
	public virtual string Name { get; }

	public TValue Value { get; }

	public DescribableValue(string name, TValue value)
	{
		Name = name;
		Value = value;
	}

	public static implicit operator TValue(DescribableValue<TValue> value)
	{
		return value.Value;
	}

	public override int GetHashCode()
	{
		TValue value = Value;
		if (value == null)
		{
			return -1;
		}
		return value.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as DescribableValue<TValue>);
	}

	public bool Equals(DescribableValue<TValue> other)
	{
		if (other == null)
		{
			return false;
		}
		return other.GetHashCode() == GetHashCode();
	}
}
