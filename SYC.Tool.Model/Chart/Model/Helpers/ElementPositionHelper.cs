using System;
using System.Collections.Generic;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Helpers;

public static class ElementPositionHelper
{
	public static IEnumerable<ElementPosition> GetPositions(IEnumerable<DesignElement> elements)
	{
		if (elements == null)
		{
			throw new ArgumentNullException("elements");
		}
		foreach (DesignElement item in elements)
		{
			yield return new ElementPosition
			{
				Name = item.ElementName,
				X = item.Left,
				Y = item.Top,
				Height = item.Height,
				Width = item.Width
			};
		}
	}

	public static JArray GetPositionsAsJArray(IEnumerable<DesignElement> elements)
	{
		IEnumerable<ElementPosition> positions = GetPositions(elements);
		JArray jarr = new JArray();
		foreach (ElementPosition item in positions)
		{
			JObject obj = JObject.FromObject(item);
			jarr.Add(obj);
		}
		return jarr;
	}
}
