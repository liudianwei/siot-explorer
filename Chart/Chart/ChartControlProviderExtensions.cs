using Chart.Model;
using HMIChart;

namespace Chart;

public static class ChartControlProviderExtensions
{
	public static StringValue GetInputText(this IControlProvider provider, string name)
	{
		return provider[name]?.GetValue((BindTextImportData d) => d.TIText) ?? StringValue.Empty;
	}

	public static StringValue GetDateTime(this IControlProvider provider, string name)
	{
		return provider[name]?.GetValue((BindDateTimePickerData d) => d.DTText) ?? StringValue.Empty;
	}
}
