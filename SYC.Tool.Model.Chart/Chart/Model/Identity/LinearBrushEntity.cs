using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace Chart.Model.Identity;

[Serializable]
public class LinearBrushEntity : GradientBrushEntity
{
	public LinearBrushEntity()
	{
	}

	public LinearBrushEntity(IEnumerable<GradientStopEntity> entities)
		: base(entities)
	{
	}

	public LinearBrushEntity(params GradientStopEntity[] entities)
		: base(entities)
	{
	}

	public static LinearBrushEntity CreateFromBrush(LinearGradientBrush brush)
	{
		LinearBrushEntity entity = new LinearBrushEntity();
		if (brush.GradientStops != null)
		{
			foreach (GradientStop item in brush.GradientStops)
			{
				entity.GradientStops.Add(new GradientStopEntity(item.Color, item.Offset));
			}
		}
		return entity;
	}
}
