using Chart.Model.Datas;
using Chart.Pie.Data;

namespace Chart.Pie;

public class PieProcessingContext : ProcessingContext
{
	public PieChartElement Data { get; }

	public PieProcessingContext(PieChartElement data)
	{
		Data = data;
	}
}
