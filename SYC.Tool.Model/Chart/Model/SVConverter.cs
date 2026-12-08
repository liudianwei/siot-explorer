using System;
using Newtonsoft.Json;

namespace Chart.Model;

public class SVConverter : JsonConverter<StringValue>
{
	public override StringValue ReadJson(JsonReader reader, Type objectType, StringValue existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	public override void WriteJson(JsonWriter writer, StringValue value, JsonSerializer serializer)
	{
		writer.WriteValue(value.Origin);
	}
}
