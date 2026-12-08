using System.Drawing;

namespace Chart.Model;

public class AnglePoints
{
	public PointF Start { get; }

	public PointF End { get; }

	public AnglePoints(PointF start, PointF end)
	{
		Start = start;
		End = end;
	}
}
