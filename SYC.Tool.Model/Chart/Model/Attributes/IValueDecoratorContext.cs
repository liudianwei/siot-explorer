using Chart.Model.Datas;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

public interface IValueDecoratorContext
{
	IChangedToken Token { get; }

	string WriteName { get; }

	JObject Source { get; }

	JObject Target { get; }

	bool DoNotWrite { get; set; }

	IDataView DataView { get; }
}
