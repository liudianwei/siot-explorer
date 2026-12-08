using Chart.Line.Data;
using Chart.Model.Datas;

namespace Chart.Line;

public class LineProcessingContext : ProcessingContext
{
	public LineChartElement Data { get; }

	public LineProcessingContext(LineChartElement data)
	{
		Data = data;
	}
}
