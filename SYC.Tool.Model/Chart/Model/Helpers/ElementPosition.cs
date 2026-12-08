using Newtonsoft.Json;

namespace Chart.Model.Helpers;

public class ElementPosition
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("x")]
	public double X { get; set; }

	[JsonProperty("y")]
	public double Y { get; set; }

	[JsonProperty("width")]
	public double Width { get; set; }

	[JsonProperty("height")]
	public double Height { get; set; }
}
