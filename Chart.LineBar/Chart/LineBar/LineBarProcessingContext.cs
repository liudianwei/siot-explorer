using Chart.LineBar.Data;
using Chart.Model.Datas;

namespace Chart.LineBar;

public class LineBarProcessingContext : ProcessingContext
{
	public LineBarChartElement Data { get; }

	public LineBarProcessingContext(LineBarChartElement data)
	{
		Data = data;
	}
}
