using Chart.Model.Datas;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

public class ValueDecoratorContext : IValueDecoratorContext
{
	public IChangedToken Token { get; set; }

	public JObject Source { get; set; }

	public string WriteName { get; set; }

	public JObject Target { get; set; }

	public bool DoNotWrite { get; set; }

	public IDataView DataView { get; set; }
}
