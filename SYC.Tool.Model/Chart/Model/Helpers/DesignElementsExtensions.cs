using System.Collections.Generic;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Helpers;

public static class DesignElementsExtensions
{
	public static IEnumerable<ElementPosition> GetPositions(this IEnumerable<DesignElement> elements)
	{
		return ElementPositionHelper.GetPositions(elements);
	}

	public static JArray GetPositionsAsJArray(this IEnumerable<DesignElement> elements)
	{
		return ElementPositionHelper.GetPositionsAsJArray(elements);
	}
}
