using Newtonsoft.Json;

namespace Chart.Pip.Entity;

public class Serie
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("columns")]
	public string[] Columns { get; set; }

	[JsonProperty("values")]
	public string[][] Values { get; set; }
}
