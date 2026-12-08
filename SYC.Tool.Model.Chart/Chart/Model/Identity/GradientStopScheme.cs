using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Identity;

[Serializable]
public class GradientStopScheme : IEnumerable<GradientBrushEntity>, IEnumerable, ICountable<int>
{
	public int No { get; set; }

	public IReadOnlyList<GradientBrushEntity> GradientStopses { get; }

	public GradientStopScheme(IEnumerable<GradientBrushEntity> gradientStops)
	{
		GradientStopses = gradientStops.ToArray();
	}

	public GradientStopScheme(params GradientBrushEntity[] gradientStops)
	{
		GradientStopses = gradientStops;
	}

	public IEnumerator<GradientBrushEntity> GetEnumerator()
	{
		return GradientStopses.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public GradientBrushEntity RoundGet(int index)
	{
		return GradientStopses[index % GradientStopses.Count];
	}
}
