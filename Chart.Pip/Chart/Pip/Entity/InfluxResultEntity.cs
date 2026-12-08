using Newtonsoft.Json;

namespace Chart.Pip.Entity;

public class InfluxResultEntity
{
	[JsonProperty("statement_id")]
	public int StatementId { get; set; }

	[JsonProperty("series")]
	public Serie[] Series { get; set; }
}
