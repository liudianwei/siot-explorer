using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Chart.Model.Identity;

[Serializable]
public abstract class GradientBrushEntity : NotifyableObject, ICountable<int>
{
	public List<GradientStopEntity> GradientStops { get; }

	[JsonIgnore]
	public int No { get; set; }

	public GradientBrushEntity()
	{
		GradientStops = new List<GradientStopEntity>();
	}

	public GradientBrushEntity(IEnumerable<GradientStopEntity> entities)
	{
		GradientStops = new List<GradientStopEntity>(entities);
	}

	public GradientBrushEntity(params GradientStopEntity[] entities)
	{
		GradientStops = new List<GradientStopEntity>(entities);
	}
}
