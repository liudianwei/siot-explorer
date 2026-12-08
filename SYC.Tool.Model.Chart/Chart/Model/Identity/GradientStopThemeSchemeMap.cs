using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class GradientStopThemeSchemeMap : ThemeSchemeMap<GradientStopSchemeCollection>
{
	public GradientStopThemeSchemeMap()
	{
	}

	public GradientStopThemeSchemeMap(int capacity)
		: base(capacity)
	{
	}

	public GradientStopThemeSchemeMap(IEqualityComparer<ThemeTypes> comparer)
		: base(comparer)
	{
	}

	public GradientStopThemeSchemeMap(IDictionary<ThemeTypes, GradientStopSchemeCollection> dictionary)
		: base(dictionary)
	{
	}

	public GradientStopThemeSchemeMap(int capacity, IEqualityComparer<ThemeTypes> comparer)
		: base(capacity, comparer)
	{
	}

	public GradientStopThemeSchemeMap(IDictionary<ThemeTypes, GradientStopSchemeCollection> dictionary, IEqualityComparer<ThemeTypes> comparer)
		: base(dictionary, comparer)
	{
	}

	protected GradientStopThemeSchemeMap(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
