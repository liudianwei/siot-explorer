using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class ThemeSchemeMap<T> : Dictionary<ThemeTypes, T>
{
	public ThemeSchemeMap()
	{
	}

	public ThemeSchemeMap(int capacity)
		: base(capacity)
	{
	}

	public ThemeSchemeMap(IEqualityComparer<ThemeTypes> comparer)
		: base(comparer)
	{
	}

	public ThemeSchemeMap(IDictionary<ThemeTypes, T> dictionary)
		: base(dictionary)
	{
	}

	public ThemeSchemeMap(int capacity, IEqualityComparer<ThemeTypes> comparer)
		: base(capacity, comparer)
	{
	}

	public ThemeSchemeMap(IDictionary<ThemeTypes, T> dictionary, IEqualityComparer<ThemeTypes> comparer)
		: base(dictionary, comparer)
	{
	}

	protected ThemeSchemeMap(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
