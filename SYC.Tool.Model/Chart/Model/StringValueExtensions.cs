using System;
using Chart.Model.Helpers;
using Newtonsoft.Json.Linq;

namespace Chart.Model;

public static class StringValueExtensions
{
	public static T AsEnum<T>(this StringValue value) where T : struct
	{
		if (Enum.TryParse<T>(value.Origin, out var res))
		{
			return res;
		}
		ThrowHelper.ThrowInvalidCase(value.Origin, typeof(T));
		return default;
	}

	public static JObject AsJObject(this StringValue value)
	{
		return JObject.Parse(value.Origin);
	}

	public static bool AsBool(this StringValue value)
	{
		if (bool.TryParse(value.Origin, out var res))
		{
			return res;
		}
		ThrowHelper.ThrowInvalidCase(value.Origin, typeof(bool));
		return false;
	}
}
