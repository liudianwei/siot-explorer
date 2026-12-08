using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class ColorSchemeCollection : SortMonitorCollection<ColorScheme, int>
{
	public ColorSchemeCollection()
	{
	}

	public ColorSchemeCollection(IEnumerable<ColorScheme> colorScheme)
	{
		foreach (ColorScheme item in colorScheme)
		{
			Add(item);
		}
	}

	protected ColorSchemeCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
