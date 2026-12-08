using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class ColorThemeSchemeMap : ThemeSchemeMap<ColorSchemeCollection>
{
	public ColorThemeSchemeMap()
	{
	}

	public ColorThemeSchemeMap(int capacity)
		: base(capacity)
	{
	}

	public ColorThemeSchemeMap(IEqualityComparer<ThemeTypes> comparer)
		: base(comparer)
	{
	}

	public ColorThemeSchemeMap(IDictionary<ThemeTypes, ColorSchemeCollection> dictionary)
		: base(dictionary)
	{
	}

	public ColorThemeSchemeMap(int capacity, IEqualityComparer<ThemeTypes> comparer)
		: base(capacity, comparer)
	{
	}

	public ColorThemeSchemeMap(IDictionary<ThemeTypes, ColorSchemeCollection> dictionary, IEqualityComparer<ThemeTypes> comparer)
		: base(dictionary, comparer)
	{
	}

	protected ColorThemeSchemeMap(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
