using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Datas.Filters;

[JsonConverter(typeof(StringEnumConverter))]
public enum NumericalComparerTypes : long
{
	Equal = 1L,
	NotEqual = 2L,
	MoreThen = 4L,
	LessThen = 8L,
	MoreOrEqualThen = 5L,
	LessOrEqualThen = 9L,
	Section = 16L,
	Empty = 32L,
	NotEmpty = 64L
}
