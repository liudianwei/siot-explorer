using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class GradientStopSchemeCollection : SortMonitorCollection<GradientStopScheme, int>
{
	public GradientStopSchemeCollection()
	{
	}

	public GradientStopSchemeCollection(IEnumerable<GradientStopScheme> gradientStopSchemes)
	{
		foreach (GradientStopScheme item in gradientStopSchemes)
		{
			Add(item);
		}
	}

	public GradientStopSchemeCollection(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
