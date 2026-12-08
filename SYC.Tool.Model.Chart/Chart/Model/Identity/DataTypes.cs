using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[JsonConverter(typeof(StringEnumConverter))]
public enum DataTypes
{
	Line,
	Bar,
	Pie,
	Scatter,
	EffectScatter,
	Radar,
	Tree,
	Treemap,
	Sunburst,
	Boxplot,
	Candlestick,
	Heatmap,
	Map,
	Parallel,
	Lines,
	Graph,
	Sankey,
	Funnel,
	Gauge,
	PictorialBar,
	ThemeRiver,
	Custom
}
